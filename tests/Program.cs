using System;
using System.Collections.Generic;
using WhaleHunting.AI;

var settings = new ObservationSettings(1, 90, 330, 60, 80, 16, 8);
var players = new Dictionary<string, double>();
var random = new Random(42);
var machine = new WhaleStateMachine();
void Check(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

void Tick(int seconds = 1, bool water = true) => machine.Update(seconds, settings, players, water, random);
players["visitor"] = 61;
Tick();
Check(machine.CurrentState == WhaleState.Cruise, "Outside detection");
players["visitor"] = 60;
Tick(water: false);
Check(machine.TargetUid == null, "Unsafe entry");
Tick();
Check(machine.TargetUid == "visitor", "Detection boundary");
players["visitor"] = 79;
players["other"] = 1;
Tick(89);
Check(machine.TargetUid == "visitor", "Hold original visitor");
players.Remove("other");
Tick(241);
Check(machine.CurrentState == WhaleState.Cruise && machine.TargetUid == null, "Time limit");
players["visitor"] = 2;
Tick();
Check(machine.TargetUid == null, "No repeat");
players.Clear();
Tick();
players["visitor"] = 1;
Tick();
Check(machine.TargetUid == "visitor", "Re-entry");
Tick(water: false);
Check(machine.CurrentState == WhaleState.Cruise, "Unsafe exit");
players.Clear();
Tick();
players["new"] = 4;
Tick();
players.Clear();
Tick();
Check(machine.CurrentState == WhaleState.Cruise, "Lost player");
settings = settings with { Curiosity = 0 };
players["new"] = 3;
Tick();
settings = settings with { Curiosity = 1 };
Tick();
Check(machine.TargetUid == null, "No reroll after failed curiosity");

bool Space(int depth, int shoreX = 100, int shoreZ = 0) =>
    settings.HasSpace((x,y,z) => x == shoreX && z == shoreZ ? WaterSample.Solid :
        y < depth ? WaterSample.Water : WaterSample.Air);
Check(Space(0) && Space(16) && !Space(17), "Depth limits");
Check(!Space(2,8) && Space(2,9) && !Space(2,5,5) && Space(2,6,6), "Shore radius");
Check(!settings.HasSpace((_,_,_) => WaterSample.Unloaded), "Missing chunks");
Console.WriteLine("Observation checks passed.");

var swim = new SwimSettings(
    new(new(2.4, 2.4), new(3, 30), 1.2, 1.5, 20, new(15, 20)),
    new(new(3, 3), new(2, 14), 0.9, 1.2, 15, new(8, 8)),
    new(0, 0, 1, 0, 0), new(3, 3), new(15, 15), new(12, 12),
    5, 0.65, 0.95, 0.35, 6, 11, 1.5, 0.65, 12, 35, 0, 0, 1, new(4, 4), 0.65, 0.25, 30);

WhaleSteering Run(SwimSettings config, Func<double, PointXZ?> path, int ticks,
    Action<double, PointXZ, double, WhaleSteering>? inspect = null)
{
    var pilot = new WhaleSteering();
    var pos = new PointXZ(0, 0);
    var rng = new Random(714);
    double depth = 6, turn = 0;
    const double dt = 0.05;
    for (int i = 0; i < ticks; i++)
    {
        double time = i * dt;
        if (i % 5 == 0)
            pilot.Plan(i == 0 ? 0 : 0.25, pos, pilot.Yaw, depth, path(time), config, rng, _ => true, true, true);
        double old = pilot.Yaw;
        pilot.Advance(dt, old, config);
        double rate = WhaleSteering.Angle(pilot.Yaw - old) * 180 / Math.PI / dt;
        Check(Math.Abs(rate) <= config.TurnRate.Max + 1e-6, "Turn speed");
        Check(Math.Abs(rate - turn) <= config.TurnAcceleration * dt + 1e-6, "Turn acceleration");
        turn = rate;
        pos = pos.Ahead(pilot.Yaw, pilot.Speed * dt);
        depth -= pilot.VerticalSpeed * dt;
        inspect?.Invoke(time, pos, depth, pilot);
    }
    return pilot;
}

double minDepth = 30, maxDepth = 0;
bool glide = false;
var cruising = Run(swim, _ => null, 2400, (_, _, depth, pilot) =>
{
    minDepth = Math.Min(depth, minDepth);
    maxDepth = Math.Max(depth, maxDepth);
    glide |= pilot.Clip == "idle" && pilot.Speed > 1;
    Check(Math.Abs(pilot.Pitch) <= 20 * Math.PI / 180 + 1e-6, "Cruise pitch");
    Check(depth >= 2.6 && depth <= 30.4, "Cruise depth");
});
Check(maxDepth - minDepth > 5 && glide, "Vary cruise depth and coast");
cruising.Plan(0.25, default, cruising.Yaw, 6, null, swim, random, _ => false, false, false);
Check(cruising.Speed == 0 && cruising.VerticalSpeed == 0, "Immediate obstacle stop");

PointXZ? Straight(double time) => new PointXZ(15, 2 * time);
PointXZ? Changed(double time) => time < 9 ? Straight(time) : new PointXZ(15 + (time - 9) * 2, 18);
var straight = Run(swim, Straight, 240);
var changed = Run(swim, Changed, 240);
Check(Math.Abs(changed.Yaw - straight.Yaw) < 1e-6, "Ignore turn made inside reaction delay");
Check(Math.Abs(Run(swim, Changed, 440).Yaw - straight.Yaw) > 0.3, "Eventually follow changed course");
Run(swim, Straight, 800, (time, pos, depth, pilot) =>
{
    if (time > 30) Check(Math.Abs(pos.X) < 1 && Math.Abs(pos.Z - 2 * time) < 5, $"Parallel travel at {time}: {pos}");
    if (time > 10) Check(depth >= 1.6 && depth <= 14.4, "Observation depth");
});

foreach (var (weights, expected) in new (StyleWeights, ObservationStyle)[] {
    (new(1,0,0,0,0), ObservationStyle.Investigate), (new(0,1,0,0,0), ObservationStyle.Circle),
    (new(0,0,0,1,0), ObservationStyle.Approach), (new(0,0,0,0,1), ObservationStyle.Watch) })
{
    var pilot = Run(swim with { Weights = weights }, _ => new PointXZ(30, 0), 190,
        (time, _, _, p) => { if (time < 3) Check(p.Yaw == 0, "Initial reaction delay"); });
    Check(pilot.Style == expected && pilot.Speed > 0, $"Moving {expected}");
}
Console.WriteLine("Movement checks passed.");
