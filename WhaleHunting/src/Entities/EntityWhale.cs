using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;
using WhaleHunting.AI;

namespace WhaleHunting.Entities;

public abstract class EntityWhale : EntityAgent
{
    public abstract ObservationSettings Observation { get; }
    public abstract SwimSettings SwimmingSettings { get; }
    public WhaleStateMachine StateMachine { get; } = new();

    private readonly Dictionary<string, double> distances = new();
    private float elapsed;
    private readonly WhaleSteering steering = new();
    private double navigationElapsed;
    private string? currentClip;
    private EntityBehaviorControlledPhysics? physics;

    public override void OnGameTick(float dt)
    {
        base.OnGameTick(dt);
        if (Api.Side != EnumAppSide.Server) return;
        physics ??= GetBehavior<EntityBehaviorControlledPhysics>();
        if (physics == null) return;

        if (!Alive || StateMachine.CurrentState is not (WhaleState.Cruise or WhaleState.Observe))
        {
            if (currentClip != null)
            {
                AnimManager.StopAnimation(currentClip);
                currentClip = null;
                Pos.Roll = 0;
                Pos.Motion.Set(0, 0, 0);
                physics.EnableModulesApplication = true;
            }
            return;
        }

        if (currentClip == null)
        {
            // Retain the engine's terrain collision and position integration.
            physics.EnableModulesApplication = false;
        }

        elapsed += dt;
        if (elapsed >= Observation.CheckIntervalSeconds) UpdatePerception();
        navigationElapsed += dt;
        if (navigationElapsed >= SwimmingSettings.NavigationInterval || currentClip == null)
        {
            PlanMovement();
            navigationElapsed = 0;
        }
        steering.Advance(dt, Pos.Yaw, SwimmingSettings);
        Pos.Yaw = (float)steering.Yaw;
        // The shape faces local -X. The renderer applies Roll around local Z.
        Pos.Roll = (float)-steering.Pitch;
        // Controlled physics multiplies motion by 60 * dt.
        Pos.Motion.Set(Math.Sin(steering.Yaw) * steering.Speed / 60, steering.VerticalSpeed / 60,
            Math.Cos(steering.Yaw) * steering.Speed / 60);

        if (currentClip == steering.Clip) return;
        if (currentClip != null) AnimManager.StopAnimation(currentClip);
        currentClip = steering.Clip;
        AnimManager.StartAnimation(currentClip);
    }

    private void PlanMovement()
    {
        var blocks = World.BlockAccessor;
        var sample = Pos.AsBlockPos;
        bool Water(double x, double y, double z)
        {
            sample.X = (int)Math.Floor(x);
            sample.Y = (int)Math.Floor(y);
            sample.Z = (int)Math.Floor(z);
            return blocks.GetChunkAtBlockPos(sample) != null &&
                blocks.GetBlock(sample, BlockLayersAccess.Fluid).LiquidCode is "water" or "saltwater";
        }

        PointXZ? visitor = null;
        if (StateMachine.TargetUid is { } uid && World.PlayerByUid(uid)?.Entity is { Alive: true } player
            && player.Pos.Dimension == Pos.Dimension)
            visitor = new(player.Pos.X, player.Pos.Z);

        var settings = SwimmingSettings;
        int above = 0;
        double scan = Math.Max(settings.Cruise.Depth.Max, settings.Observe.Depth.Max) + 1;
        while (above <= scan && Water(Pos.X, Pos.Y + above, Pos.Z)) above++;
        bool afloat = above > 0 || Water(Pos.X, Pos.Y - 1, Pos.Z);
        double depth = Math.Floor(Pos.Y) + above - Pos.Y;

        bool Clear(double yaw)
        {
            if (!afloat) return false;
            double dx = Math.Sin(yaw), dz = Math.Cos(yaw);
            double y = above == 0 ? Pos.Y - 1 : Pos.Y;
            for (int step = 1; step <= 5; step++)
            {
                double distance = step * SwimmingSettings.LookAhead / 5;
                double x = Pos.X + dx * distance, z = Pos.Z + dz * distance;
                if (!Water(x, y, z) || !Water(x, y - 1, z) ||
                    !Water(x + dz * settings.HalfWidth, y, z - dx * settings.HalfWidth) ||
                    !Water(x - dz * settings.HalfWidth, y, z + dx * settings.HalfWidth)) return false;
            }
            return true;
        }

        steering.Plan(navigationElapsed, new(Pos.X, Pos.Z), Pos.Yaw, depth, visitor, settings,
            World.Rand, Clear, afloat && Water(Pos.X, Pos.Y + 2, Pos.Z),
            afloat && Water(Pos.X, Pos.Y - 2, Pos.Z));
    }

    private void UpdatePerception()
    {

        distances.Clear();
        int range = Observation.LostRange;
        foreach (var player in World.GetPlayersAround(Pos.XYZ, range, range))
        {
            if (player is not IServerPlayer { ConnectionState: EnumClientState.Playing } ||
                player.Entity is not { Alive: true } visitor ||
                visitor.Pos.Dimension != Pos.Dimension ||
                player.WorldData.CurrentGameMode == EnumGameMode.Spectator) continue;

            double distance = Pos.DistanceTo(visitor.Pos);
            if (distance <= range) distances[player.PlayerUID] = distance;
        }

        var before = StateMachine.CurrentState;
        bool suitable = distances.Count > 0 && HasObservationSpace();
        StateMachine.Update(elapsed, Observation, distances, suitable, World.Rand);
        elapsed = 0;

        if (before != StateMachine.CurrentState)
            Api.Logger.Debug("[whalehunting] Whale {0}: {1} -> {2}", EntityId, before, StateMachine.CurrentState);
    }

    private bool HasObservationSpace()
    {
        var blocks = World.BlockAccessor;
        var origin = Pos.AsBlockPos;
        var sample = origin.Copy();

        return Observation.HasSpace((dx, dy, dz) =>
        {
            sample.X = origin.X + dx;
            sample.Y = origin.Y + dy;
            sample.Z = origin.Z + dz;
            if (blocks.GetChunkAtBlockPos(sample) == null) return WaterSample.Unloaded;
            if (blocks.GetBlock(sample, BlockLayersAccess.Fluid).LiquidCode is "water" or "saltwater")
                return WaterSample.Water;
            return blocks.GetBlock(sample, BlockLayersAccess.Solid).SideSolid[BlockFacing.UP.Index]
                ? WaterSample.Solid : WaterSample.Air;
        });
    }
}
