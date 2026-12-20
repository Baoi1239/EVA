using System;
using UnityEngine;

[Serializable]
public struct EVAMirroringRegionMask
{
    public bool torso, head, leftArm, rightArm, leftLeg, rightLeg;
    public static EVAMirroringRegionMask AllTrue => new EVAMirroringRegionMask
    {
        torso = true, head = true, leftArm = true, rightArm = true, leftLeg = true, rightLeg = true
    };

    internal bool Contains(int index)
    {
        if (index < 11) return head;
        // A shoulder or hip is shared by the trunk and its corresponding limb.
        if (index == 11) return torso || leftArm;
        if (index == 12) return torso || rightArm;
        if (index == 23) return torso || leftLeg;
        if (index == 24) return torso || rightLeg;
        if (index < 23) return index % 2 == 1 ? leftArm : rightArm;
        return index % 2 == 1 ? leftLeg : rightLeg;
    }
}

/// <summary>Published tracking data. Consumers must treat the shared frame as read-only.</summary>
public sealed class EVAMirroringSnapshot
{
    public EVAPoseFrame Frame { get; }
    public EVAMirroringRegionMask ValidRegions { get; }
    public int Generation { get; }
    public float ReceivedRealtime { get; }
    /// <summary>Milliseconds from Python camera read to send, when available.</summary>
    public float PipelineLatencyMs { get; }

    public EVAMirroringSnapshot(EVAPoseFrame frame, EVAMirroringRegionMask validRegions,
        int generation, float receivedRealtime, float pipelineLatencyMs)
    {
        Frame = frame;
        ValidRegions = validRegions;
        Generation = generation;
        ReceivedRealtime = receivedRealtime;
        PipelineLatencyMs = pipelineLatencyMs;
    }

    public bool HasFreshPose(float now, float holdSeconds = .15f) =>
        Frame != null && now >= ReceivedRealtime && now - ReceivedRealtime <= holdSeconds;

    public bool TryGetPoint(int index, bool mirrorHorizontal, float minimumConfidence, out Vector3 point)
    {
        point = Vector3.zero;
        var landmarks = Frame?.landmarks;
        if (landmarks == null || index < 0 || index >= landmarks.Length || !ValidRegions.Contains(index))
            return false;
        var p = landmarks[index];
        if (p == null || p.visibility < minimumConfidence || p.presence < minimumConfidence) return false;
        point = new Vector3(mirrorHorizontal ? p.x : -p.x, -p.y, -p.z);
        return true;
    }
}
