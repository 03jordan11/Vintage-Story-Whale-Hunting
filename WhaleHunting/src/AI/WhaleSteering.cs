using System;
using System.Collections.Generic;

namespace WhaleHunting.AI;

public readonly record struct PointXZ(double X, double Z)
{
    public static PointXZ operator -(PointXZ a, PointXZ b) => new(a.X - b.X, a.Z - b.Z);
    public double Length => Math.Sqrt(X * X + Z * Z);
    public double Bearing => Math.Atan2(X, Z);
    public PointXZ Ahead(double yaw, double distance) =>
        new(X + Math.Sin(yaw) * distance, Z + Math.Cos(yaw) * distance);
}

public sealed class WhaleSteering
{
    private const double Rad = Math.PI / 180;
    private readonly Queue<(double Time, PointXZ Position)> history = new();
    private double clock, delay, courseLeft, targetDepth, turnLimit, courseSpeed, courseYaw;
    private double turnVelocity, heading, desiredSpeed, desiredVertical, turnTime, turnCooldown;
    private double glideLength, radius, visitorSpeed, courseAge;
    private int side, avoidanceSide;
    private bool observing, gliding;
    private PointXZ destination;

    public ObservationStyle Style { get; private set; }
    public double Yaw { get; private set; }
    public double Speed { get; private set; }
    public double VerticalSpeed { get; private set; }
    public double Pitch { get; private set; }
    public string Clip { get; private set; } = "swim";

    public static double Angle(double radians) => Math.Atan2(Math.Sin(radians), Math.Cos(radians));
    private static double Ease(double value, double target, double step) =>
        value + Math.Clamp(target - value, -step, step);

    public void Plan(double dt, PointXZ position, double yaw, double depth, PointXZ? visitor,
        SwimSettings s, Random random, Func<double, bool> clear, bool canRise, bool canDive)
    {
        clock += dt;
        courseLeft -= dt;
        courseAge += dt;
        if (visitor is { } point)
        {
            if (history.Count == 0) delay = s.ReactionSeconds.Pick(random);
            history.Enqueue((clock, point));
            while (history.Count > 1 && history.Peek().Time < clock - s.ReactionSeconds.Max - 2)
                history.Dequeue();
        }
        else history.Clear();

        // Finish the current motion while the first sighting registers.
        bool ready = history.Count > 0 && (observing || history.Peek().Time <= clock - delay);
        if (courseLeft <= 0 || ready != observing)
        {
            observing = ready;
            courseAge = 0;
            var profile = observing ? s.Observe : s.Cruise;
            courseLeft = profile.CourseSeconds.Pick(random);
            targetDepth = profile.Depth.Pick(random);
            turnLimit = s.TurnRate.Pick(random) * Rad;
            courseSpeed = profile.Speed.Pick(random);
            glideLength = 0;
            if (observing)
            {
                ChoosePass(position, yaw, s, random);
                delay = s.ReactionSeconds.Pick(random);
            }
            else
            {
                double arc = random.NextDouble() < s.BroadTurnChance ? s.CruiseTurn : s.CruiseTurn * 0.25;
                courseYaw = yaw + (random.NextDouble() * 2 - 1) * arc * Rad;
                if (random.NextDouble() < s.GlideChance) glideLength = s.GlideSeconds.Pick(random);
            }
        }

        gliding = !observing && courseLeft <= glideLength;
        desiredSpeed = gliding ? courseSpeed * s.GlideSpeedFactor : courseSpeed;
        heading = courseYaw;
        if (observing) SteerPass(position, s);
        Avoid(yaw, clear);

        var limits = observing ? s.Observe : s.Cruise;
        double goal = Math.Clamp(targetDepth, limits.Depth.Min, limits.Depth.Max);
        desiredVertical = Math.Clamp(depth - goal, -limits.Descent, limits.Ascent);
        if (!canRise || depth <= limits.Depth.Min)
        {
            VerticalSpeed = Math.Min(0, VerticalSpeed);
            desiredVertical = Math.Min(0, desiredVertical);
        }
        if (!canDive || depth >= limits.Depth.Max)
        {
            VerticalSpeed = Math.Max(0, VerticalSpeed);
            desiredVertical = Math.Max(0, desiredVertical);
        }
    }

    private void ChoosePass(PointXZ position, double yaw, SwimSettings s, Random random)
    {
        // Freeze the remembered track for the entire pass, including the side we chose.
        var first = history.Peek();
        var last = first;
        foreach (var sample in history)
        {
            // On first contact use the first two samples to establish travel direction.
            if (sample.Time > clock - delay && last.Time > first.Time) break;
            last = sample;
        }
        var travel = last.Position - first.Position;
        visitorSpeed = travel.Length / Math.Max(0.1, last.Time - first.Time);
        var offset = last.Position - position;
        double bearing = offset.Length < 0.1 ? yaw : offset.Bearing;
        Style = s.Weights.Pick(random);
        radius = s.Radius.Pick(random);
        side = random.Next(2) == 0 ? -1 : 1;
        courseYaw = bearing;
        destination = last.Position;
        switch (Style)
        {
            case ObservationStyle.Investigate:
                destination = destination.Ahead(random.NextDouble() * Math.Tau, radius);
                break;
            case ObservationStyle.Follow when visitorSpeed > 0.1:
                courseYaw = travel.Bearing;
                // Stay on the nearer flank instead of crossing the player's path.
                side = Math.Sin(bearing - courseYaw) > 0 ? -1 : 1;
                destination = destination.Ahead(courseYaw + side * Math.PI / 2, radius)
                    .Ahead(courseYaw, visitorSpeed * (clock - last.Time));
                break;
            case ObservationStyle.Approach:
                courseYaw = bearing + side * s.PassAngle * Rad;
                destination = destination.Ahead(courseYaw + side * Math.PI / 2, radius);
                break;
            case ObservationStyle.Watch:
                courseYaw = bearing + side * Math.PI / 2;
                break;
        }
    }

    private void SteerPass(PointXZ position, SwimSettings s)
    {
        var delta = destination - position;
        switch (Style)
        {
            case ObservationStyle.Watch:
                desiredSpeed = s.DriftSpeed;
                break;
            case ObservationStyle.Follow when visitorSpeed > 0.1:
                double ahead = delta.X * Math.Sin(courseYaw) + delta.Z * Math.Cos(courseYaw) + visitorSpeed * courseAge;
                double lateral = delta.X * Math.Cos(courseYaw) - delta.Z * Math.Sin(courseYaw);
                heading = courseYaw + Math.Atan2(lateral, s.FollowLead);
                desiredSpeed = Math.Clamp(visitorSpeed + ahead / s.FollowLead, s.DriftSpeed, courseSpeed);
                break;
            case ObservationStyle.Follow: // A stationary visitor has no parallel course.
            case ObservationStyle.Circle:
                heading = delta.Bearing + side * Math.Atan2(radius * 0.5, delta.Length - radius);
                break;
            default:
                // Carry through the waypoint instead of reversing to chase it.
                if (courseAge == 0 || (delta.Length > Math.Max(2, Speed * 1.5) &&
                    Math.Cos(delta.Bearing - courseYaw) > 0)) courseYaw = delta.Bearing;
                heading = courseYaw;
                break;
        }
    }

    private void Avoid(double yaw, Func<double, bool> clear)
    {
        if (!clear(yaw)) Speed = desiredSpeed = 0;
        if (clear(heading)) { avoidanceSide = 0; return; }
        if (avoidanceSide == 0) avoidanceSide = Angle(heading - yaw) >= 0 ? 1 : -1;
        for (int i = 1; i <= 6; i++)
        {
            double offset = avoidanceSide * i * Math.PI / 6;
            if (clear(heading + offset)) { heading += offset; return; }
            if (clear(heading - offset)) { heading -= offset; return; }
        }
        Speed = desiredSpeed = 0;
    }

    public void Advance(double dt, double yaw, SwimSettings s)
    {
        double error = Angle(heading - yaw);
        turnVelocity = Ease(turnVelocity, Math.Clamp(error, -turnLimit, turnLimit), s.TurnAcceleration * Rad * dt);
        Yaw = Angle(yaw + turnVelocity * dt);
        double speed = desiredSpeed * Math.Max(0.25, Math.Cos(error));
        Speed = Ease(Speed, speed, (speed > Speed ? s.Acceleration : s.Braking) * dt);
        var profile = observing ? s.Observe : s.Cruise;
        double slope = Speed * Math.Tan(profile.MaxPitch * Rad);
        VerticalSpeed = Ease(VerticalSpeed, Math.Clamp(desiredVertical, -slope, slope), s.VerticalAcceleration * dt);
        double pitch = Math.Atan2(VerticalSpeed, Math.Max(0.1, Speed));
        Pitch = Ease(Pitch, Math.Clamp(pitch, -profile.MaxPitch * Rad, profile.MaxPitch * Rad), s.PitchRate * Rad * dt);

        turnTime -= dt;
        turnCooldown -= dt;
        if (turnTime > 0) return;
        if (turnCooldown <= 0 && Math.Abs(error) > s.BankThreshold * Rad)
        {
            Clip = error > 0 ? "turnleft" : "turnright";
            turnTime = 2.9;
            turnCooldown = 3.5;
        }
        else Clip = gliding || Speed < 0.1 ? "idle" : "swim";
    }
}
