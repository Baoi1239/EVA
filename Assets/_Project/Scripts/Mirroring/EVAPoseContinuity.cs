using UnityEngine;

/// <summary>
/// Maintains temporal continuity per body region so a single noisy knee or wrist
/// never freezes the torso, head, or opposite limb.
/// </summary>
internal sealed class EVAPoseContinuity
{
    private const float HoldSeconds = 0.15f;
    // Let the renderer fade before declaring a break in a slow capture stream.
    private const int MaxSampleGapMs = 250;

    internal EVAPoseFrame Accepted { get; private set; }
    internal int Generation { get; private set; }

    private float acceptedAt;
    private EVAPoseFrame candidate;
    private long candidateStart;
    private float candidateAt;
    private int candidateCount;

    private readonly EVAPoseFrame[] lastGood = new EVAPoseFrame[4];

    internal bool Fresh(float now) => Accepted != null && now - acceptedAt <= HoldSeconds;

    internal void Miss()
    {
        candidate = null;
        candidateCount = 0;
    }

    internal void Clear()
    {
        Miss();
        Accepted = null;
        for (int i = 0; i < lastGood.Length; i++) lastGood[i] = null;
    }

    internal bool Offer(EVAPoseFrame frame, float now)
    {
        var regions = ResolvePythonRegions(frame);
        long stamp = frame.sourceTimestampMs;

        bool torsoContinuous = Accepted != null
            && now - acceptedAt <= MaxSampleGapMs * .001f
            && stamp > Accepted.sourceTimestampMs
            && stamp - Accepted.sourceTimestampMs <= MaxSampleGapMs
            && !TorsoJump(Accepted, frame);

        if (!torsoContinuous)
        {
            if (candidate == null
                || stamp <= candidate.sourceTimestampMs
                || stamp - candidate.sourceTimestampMs > MaxSampleGapMs
                || now - candidateAt > MaxSampleGapMs * .001f
                || TorsoJump(candidate, frame))
            {
                candidateStart = stamp;
                candidateCount = 0;
            }
            candidate = frame;
            candidateAt = now;
            candidateCount++;
            if (candidateCount < 3 || stamp - candidateStart < 100)
                return false;
            if (Accepted != null && now - acceptedAt < HoldSeconds + 0.3f)
                return false;

            Generation++;
            for (int i = 0; i < lastGood.Length; i++) lastGood[i] = null;
        }
        {
            // Screen each limb independently against its previous accepted endpoints.
            regions.leftArm = regions.leftArm && ValidateLimb(0, 11, 13, 15, frame, stamp, 0.32f);
            regions.rightArm = regions.rightArm && ValidateLimb(1, 12, 14, 16, frame, stamp, 0.32f);
            regions.leftLeg = regions.leftLeg && ValidateLimb(2, 23, 25, 27, frame, stamp, 0.28f);
            regions.rightLeg = regions.rightLeg && ValidateLimb(3, 24, 26, 28, frame, stamp, 0.28f);
        }

        candidate = null;
        candidateCount = 0;
        Accepted = frame;
        frame.EffectiveRegions = regions;
        acceptedAt = now;
        return true;
    }

    private bool ValidateLimb(
        int slot,
        int rootIdx,
        int midIdx,
        int tipIdx,
        EVAPoseFrame next,
        long stamp,
        float maxStepMeters)
    {
        var previous = lastGood[slot];
        if (previous != null && stamp - previous.sourceTimestampMs <= 120)
        {
            float limit = maxStepMeters * maxStepMeters;
            if (PointJumped(previous.landmarks[rootIdx], next.landmarks[rootIdx], limit)
                || PointJumped(previous.landmarks[midIdx], next.landmarks[midIdx], limit)
                || PointJumped(previous.landmarks[tipIdx], next.landmarks[tipIdx], limit))
                return false;
        }
        lastGood[slot] = next;
        return true;
    }

    private static EVAMirroringRegionMask ResolvePythonRegions(EVAPoseFrame frame)
    {
        if (frame.regions != null)
        {
            return new EVAMirroringRegionMask
            {
                torso = frame.regions.torso,
                head = frame.regions.head,
                leftArm = frame.regions.leftArm,
                rightArm = frame.regions.rightArm,
                leftLeg = frame.regions.leftLeg,
                rightLeg = frame.regions.rightLeg
            };
        }
        return EVAMirroringRegionMask.AllTrue;
    }

    private static bool TorsoJump(EVAPoseFrame from, EVAPoseFrame to)
    {
        int torsoJumps = 0;
        foreach (int i in torsoPoints)
        {
            if (PointJumped(from.landmarks[i], to.landmarks[i], 0.25f * 0.25f))
                torsoJumps++;
        }
        return torsoJumps >= 2;
    }

    private static bool PointJumped(EVAPoseLandmark a, EVAPoseLandmark b, float thresholdSq)
    {
        if (a == null || b == null) return false;
        if (Mathf.Min(a.visibility, b.visibility) < 0.5f || Mathf.Min(a.presence, b.presence) < 0.5f)
            return false;
        Vector3 delta = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        return delta.sqrMagnitude > thresholdSq;
    }

    private static readonly int[] torsoPoints = { 11, 12, 23, 24 };
}
