using System.Collections.Generic;

public sealed class VibrationSpacer
{
    private const float TimeSlack = 1e-4f;

    private readonly Queue<HapticType> pending = new Queue<HapticType>();
    private bool hasPlayed;
    private float lastPlayed;

    public int Pending => pending.Count;

    public void Request(HapticType type)
    {
        pending.Enqueue(type);
    }

    public bool TryNext(float now, float interval, out HapticType type)
    {
        type = HapticType.Default;
        if (pending.Count == 0)
            return false;

        if (hasPlayed && now - lastPlayed < interval - TimeSlack)
            return false;

        type = pending.Dequeue();
        lastPlayed = now;
        hasPlayed = true;
        return true;
    }

    public void Clear()
    {
        pending.Clear();
        hasPlayed = false;
    }
}
