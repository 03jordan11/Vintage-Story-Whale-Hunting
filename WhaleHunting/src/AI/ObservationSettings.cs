using System;

namespace WhaleHunting.AI;

public enum WaterSample { Water, Solid, Air, Unloaded }

// Distances are in blocks. Curiosity is a probability from 0 to 1 per encounter.
public sealed record ObservationSettings(
    double Curiosity,
    int MinSeconds,
    int MaxSeconds,
    int DetectionRange,
    int LostRange,
    int MaxDepth,
    int ShoreClearance,
    float CheckIntervalSeconds = 1f)
{
    // Offsets are relative to the whale's block. Allow the origin just above water.
    public bool HasSpace(Func<int, int, int, WaterSample> sample)
    {
        int y = sample(0, 0, 0) == WaterSample.Air ? -1 : 0;
        if (sample(0, y, 0) != WaterSample.Water) return false;
        while (sample(0, y, 0) == WaterSample.Water)
        {
            if (++y > MaxDepth) return false;
        }
        if (sample(0, y, 0) != WaterSample.Air) return false;

        // Check a disk at the waterline so a deep seabed doesn't count as shore.
        for (int x = -ShoreClearance; x <= ShoreClearance; x++)
        for (int z = -ShoreClearance; z <= ShoreClearance; z++)
        {
            if (x * x + z * z > ShoreClearance * ShoreClearance) continue;
            if (sample(x, y - 1, z) is WaterSample.Solid or WaterSample.Unloaded) return false;
        }
        return true;
    }
}
