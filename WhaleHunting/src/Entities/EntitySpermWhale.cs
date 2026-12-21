using WhaleHunting.AI;

namespace WhaleHunting.Entities;

public class EntitySpermWhale : EntityWhale
{
    public override SwimSettings SwimmingSettings { get; } = new(
        Cruise: new(Speed: new(1.7, 2.8), Depth: new(3, 12), Ascent: 1.2, Descent: 1.5,
            MaxPitch: 20, CourseSeconds: new(15, 35)),
        Observe: new(Speed: new(2.2, 3.2), Depth: new(2, 6), Ascent: 0.9, Descent: 1.2,
            MaxPitch: 15, CourseSeconds: new(5, 12)),
        Weights: new(Investigate: 30, Circle: 25, Follow: 20, Approach: 15, Watch: 10),
        ReactionSeconds: new(2, 5), Radius: new(12, 30), TurnRate: new(10, 15),
        TurnAcceleration: 5, Acceleration: 0.65, Braking: 0.95, VerticalAcceleration: 0.35,
        PitchRate: 6, LookAhead: 11, HalfWidth: 1.5, DriftSpeed: 0.65,
        FollowLead: 12, PassAngle: 35, CruiseTurn: 75, BroadTurnChance: 0.25,
        GlideChance: 0.4, GlideSeconds: new(3, 7), GlideSpeedFactor: 0.65,
        NavigationInterval: 0.25, BankThreshold: 30);

    public override ObservationSettings Observation { get; } = new(
        Curiosity: 1.0,
        MinSeconds: 90,
        MaxSeconds: 330,
        DetectionRange: 60,
        LostRange: 80,
        MaxDepth: 16,
        ShoreClearance: 8);
}
