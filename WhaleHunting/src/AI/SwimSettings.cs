using System;

namespace WhaleHunting.AI;

// Distances in blocks, times in seconds, angles in degrees.
public readonly record struct SpanRange(double Min, double Max)
{
    public double Pick(Random rng) => Min + (Max - Min) * rng.NextDouble();
}

public sealed record SwimProfile(SpanRange Speed, SpanRange Depth, double Ascent,
    double Descent, double MaxPitch, SpanRange CourseSeconds);

public enum ObservationStyle { Investigate, Circle, Follow, Approach, Watch }

public sealed record StyleWeights(double Investigate, double Circle, double Follow, double Approach, double Watch)
{
    public ObservationStyle Pick(Random rng)
    {
        double roll = rng.NextDouble() * (Investigate + Circle + Follow + Approach + Watch);
        if ((roll -= Investigate) < 0) return ObservationStyle.Investigate;
        if ((roll -= Circle) < 0) return ObservationStyle.Circle;
        if ((roll -= Follow) < 0) return ObservationStyle.Follow;
        if ((roll -= Approach) < 0) return ObservationStyle.Approach;
        return ObservationStyle.Watch;
    }
}

public sealed record SwimSettings(
    SwimProfile Cruise, SwimProfile Observe, StyleWeights Weights,
    SpanRange ReactionSeconds, SpanRange Radius, SpanRange TurnRate,
    double TurnAcceleration, double Acceleration, double Braking, double VerticalAcceleration,
    double PitchRate, double LookAhead, double HalfWidth, double DriftSpeed,
    double FollowLead, double PassAngle, double CruiseTurn, double BroadTurnChance,
    double GlideChance, SpanRange GlideSeconds, double GlideSpeedFactor,
    double NavigationInterval, double BankThreshold);
