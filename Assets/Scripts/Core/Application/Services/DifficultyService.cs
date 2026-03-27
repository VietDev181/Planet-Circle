using System;

public class DifficultyService
{
    public float GetSpawnInterval(int score)
    {
        float baseInterval = 2f;
        float decrease = score * 0.05f;
        return Math.Max(0.5f, baseInterval - decrease);
    }
}