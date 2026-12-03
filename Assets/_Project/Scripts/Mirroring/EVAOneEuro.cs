using UnityEngine;

// The smoothing slider scales the time constant. At scale 1 the cutoffs are in Hz.
internal static class EVAOneEuro
{
    internal static float Alpha(float dt, float cutoff)
    {
        float step = 2f * Mathf.PI * cutoff * dt;
        return step / (1f + step);
    }
}

internal sealed class EVAOneEuroVector3
{
    private readonly float minCutoff, beta, derivativeCutoff;
    private Vector3 previousRaw, filtered;
    private Vector3 velocity;
    private bool initialized;

    internal EVAOneEuroVector3(float minCutoff = 1.6f, float beta = 1.8f, float derivativeCutoff = 1f)
    {
        this.minCutoff = Mathf.Max(.05f, minCutoff);
        this.beta = Mathf.Max(0f, beta);
        this.derivativeCutoff = Mathf.Max(.05f, derivativeCutoff);
    }

    internal void Reset() => initialized = false;

    internal Vector3 Filter(Vector3 raw, float dt, float responsivenessScale = 1f)
    {
        if (!initialized || dt <= .0001f || dt > .5f || responsivenessScale <= .001f)
        {
            initialized = true;
            previousRaw = filtered = raw;
            velocity = Vector3.zero;
            return raw;
        }

        var measured = (raw - previousRaw) / dt;
        previousRaw = raw;
        velocity = Vector3.Lerp(velocity, measured, EVAOneEuro.Alpha(dt, derivativeCutoff));
        float cutoff = minCutoff / Mathf.Max(.15f, responsivenessScale)
            + beta * velocity.magnitude / Mathf.Max(.25f, responsivenessScale);
        filtered = Vector3.Lerp(filtered, raw, EVAOneEuro.Alpha(dt, cutoff));
        return filtered;
    }
}

internal sealed class EVAOneEuroQuaternion
{
    private readonly float minCutoff, beta, derivativeCutoff;
    private Quaternion previousRaw, filtered;
    private float velocity;
    private bool initialized;

    internal EVAOneEuroQuaternion(float minCutoff = 1.8f, float beta = .035f, float derivativeCutoff = 1f)
    {
        this.minCutoff = Mathf.Max(.05f, minCutoff);
        this.beta = Mathf.Max(0f, beta);
        this.derivativeCutoff = Mathf.Max(.05f, derivativeCutoff);
    }

    internal void Reset() => initialized = false;

    internal Quaternion Filter(Quaternion raw, float dt, float responsivenessScale = 1f)
    {
        raw = Quaternion.Normalize(raw);
        if (!initialized || dt <= .0001f || dt > .5f || responsivenessScale <= .001f)
        {
            initialized = true;
            previousRaw = filtered = raw;
            velocity = 0f;
            return raw;
        }

        var measured = Quaternion.Angle(previousRaw, raw) / dt;
        previousRaw = raw;
        velocity = Mathf.Lerp(velocity, measured, EVAOneEuro.Alpha(dt, derivativeCutoff));
        float cutoff = minCutoff / Mathf.Max(.15f, responsivenessScale)
            + beta * velocity / Mathf.Max(.25f, responsivenessScale);
        filtered = Quaternion.Slerp(filtered, raw, EVAOneEuro.Alpha(dt, cutoff));
        return filtered;
    }
}
