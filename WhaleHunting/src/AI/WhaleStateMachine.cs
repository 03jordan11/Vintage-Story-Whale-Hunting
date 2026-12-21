using System;
using System.Collections.Generic;

namespace WhaleHunting.AI;

public class WhaleStateMachine
{
    // An encounter ends when the player leaves the outer range or becomes invalid.
    private readonly HashSet<string> encountered = new();
    private double remainingSeconds;

    public WhaleState CurrentState { get; private set; } = WhaleState.Cruise;
    public string? TargetUid { get; private set; }

    public void ChangeState(WhaleState next)
    {
        if (next != WhaleState.Observe)
        {
            TargetUid = null;
            remainingSeconds = 0;
        }
        CurrentState = next;
    }

    // The caller supplies living players within the outer range, keyed by player UID.
    public void Update(double elapsedSeconds, ObservationSettings settings,
        Dictionary<string, double> distances, bool suitableWater, Random random)
    {
        encountered.RemoveWhere(uid => !distances.ContainsKey(uid));

        switch (CurrentState)
        {
            case WhaleState.Cruise:
                if (suitableWater)
                    TryObserve(settings, distances, random);
                break;

            case WhaleState.Observe:
                remainingSeconds -= elapsedSeconds;
                if (!suitableWater || remainingSeconds <= 0 ||
                    TargetUid == null || !distances.ContainsKey(TargetUid))
                    ChangeState(WhaleState.Cruise);
                break;

            case WhaleState.Surface:
                // TODO: Surface behavior
                break;
            case WhaleState.Rest:
                // TODO: Rest behavior
                break;
            case WhaleState.Sleep:
                // TODO: Sleep behavior
                break;
            case WhaleState.Forage:
                // TODO: Forage behavior
                break;
            case WhaleState.Flee:
                // TODO: Flee behavior
                break;
            case WhaleState.Defend:
                // TODO: Defend behavior
                break;
            case WhaleState.Dying:
                // TODO: Dying behavior
                break;
            case WhaleState.DeadFloat:
                // TODO: DeadFloat behavior
                break;
        }
    }

    private void TryObserve(ObservationSettings settings, Dictionary<string, double> distances, Random random)
    {
        string? nearest = null;
        double closest = double.PositiveInfinity;
        foreach (var (uid, distance) in distances)
        {
            if (distance > settings.DetectionRange || encountered.Contains(uid)) continue;
            encountered.Add(uid);
            if (random.NextDouble() < settings.Curiosity && distance < closest)
            {
                nearest = uid;
                closest = distance;
            }
        }

        if (nearest == null) return;
        TargetUid = nearest;
        remainingSeconds = random.Next(settings.MinSeconds, settings.MaxSeconds + 1);
        ChangeState(WhaleState.Observe);
    }
}
