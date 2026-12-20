using UnityEngine;

/// <summary>
/// Drives palms and the three Rocketbox bones of each finger after upper-body IK.
/// Reads directly from EVAPoseReceiver.LatestSnapshot without coupling to EVAUpperBodyMirroring.
/// </summary>
[DefaultExecutionOrder(210), DisallowMultipleComponent]
public sealed class EVAHandMirroring : MonoBehaviour
{
    // Share axial rotation across the existing forearm and wrist skinning transitions.
    private const float ForearmTwistShare = .5f;
    private sealed class HandRig
    {
        public Transform palm, forearm;
        public Quaternion animatedForearm;
        public float forearmTwist;
        public readonly Transform[,] fingers = new Transform[5, 3];
        public readonly Quaternion[,] animatedFingers = new Quaternion[5, 3];
        public readonly Vector3[] filtered = new Vector3[21];
        public Quaternion animatedPalm, lastAccepted, candidate, source;
        public Quaternion relative = Quaternion.identity, offset = Quaternion.identity;
        public readonly bool[] fingerValid = new bool[5];
        public readonly float[] fingerWeight = new float[5];
        public bool hasSource, hasFilter, hasCandidate, tracked, applied;
        public float weight, missingSeconds;

        public readonly EVAOneEuroQuaternion palmFilter = new EVAOneEuroQuaternion(2.0f, 0.045f, 1.0f);
        public readonly EVAOneEuroVector3[] pointFilters = CreatePointFilters();

        private static EVAOneEuroVector3[] CreatePointFilters()
        {
            var filters = new EVAOneEuroVector3[21];
            for (int i = 0; i < 21; i++)
                filters[i] = new EVAOneEuroVector3(2.2f, 2.5f, 1.0f);
            return filters;
        }

        public void ResetFilters()
        {
            palmFilter.Reset();
            for (int i = 0; i < 21; i++)
                pointFilters[i].Reset();
        }
    }

    [SerializeField] private EVAPoseReceiver receiver;
    [SerializeField] private EVAAnimationController animations;
    [SerializeField] private bool mirrorHorizontal = true;
    [SerializeField, Range(0f, 1f)] private float strength = 0.7f;
    [SerializeField, Range(0f, .25f)] private float smoothingSeconds = .1f;

    private Animator rig;
    private HandRig left, right;
    private EVAMirroringSnapshot previousSnapshot;
    private long previousTimestamp;
    private int trackingGeneration;
    private Quaternion cameraToRigRotation = Quaternion.identity;

    public bool TracksLeftHand => left != null && left.tracked && left.weight > .01f;
    public bool TracksRightHand => right != null && right.tracked && right.weight > .01f;

    public void SetMirrorHorizontal(bool value) => mirrorHorizontal = value;
    public void SetStrength(float value) => strength = Mathf.Clamp01(value);
    public void SetSmoothingSeconds(float value) => smoothingSeconds = Mathf.Clamp(value, 0f, .25f);
    private bool calibrated;

    public void ClearCalibration()
    {
        RestoreAnimation();
        calibrated = false;
        previousSnapshot = null;
        previousTimestamp = 0;
        ResetTracking(left);
        ResetTracking(right);
    }

    public void SetCameraToRigRotation(Quaternion rotation) { cameraToRigRotation = rotation; calibrated = true; }

    private void Awake()
    {
        if (!receiver) receiver = GetComponent<EVAPoseReceiver>();
        if (!animations) animations = GetComponent<EVAAnimationController>();
    }

    private void Update() => RestoreAnimation();

    internal void RestoreAnimation()
    {
        Restore(left);
        Restore(right);
    }

    private void LateUpdate()
    {
        Animator active = animations ? animations.CurrentAnimator : null;
        if (active && (!active.isInitialized || !active.isActiveAndEnabled)) active = null;
        if (rig != active) Bind(active);
        if (!rig || !calibrated) return;

        EVAMirroringSnapshot snapshot = receiver && receiver.HasFreshPose ? receiver.LatestSnapshot : null;
        if (snapshot != null && trackingGeneration != snapshot.Generation)
        {
            trackingGeneration = snapshot.Generation;
            left.hasFilter = right.hasFilter = false;
            left.hasCandidate = right.hasCandidate = false;
            left.ResetFilters();
            right.ResetFilters();
            previousTimestamp = 0;
        }

        if (snapshot == null)
        {
            previousSnapshot = null;
            // Keep the first observation until the next sample or a new generation.
            left.tracked = right.tracked = false;
        }
        else if (snapshot != previousSnapshot)
        {
            long stamp = snapshot.Frame.sourceTimestampMs;
            float dt = previousTimestamp == 0 ? 1f / 30f
                : Mathf.Clamp((stamp - previousTimestamp) * .001f, .001f, .5f);
            previousTimestamp = stamp;
            previousSnapshot = snapshot;

            var regions = snapshot.ValidRegions;
            bool leftArmOk = mirrorHorizontal ? regions.rightArm : regions.leftArm;
            bool rightArmOk = mirrorHorizontal ? regions.leftArm : regions.rightArm;

            Observe(left, leftArmOk ? Find(snapshot.Frame, mirrorHorizontal ? "right" : "left") : null, dt);
            Observe(right, rightArmOk ? Find(snapshot.Frame, mirrorHorizontal ? "left" : "right") : null, dt);
        }

        Apply(left, Time.deltaTime);
        Apply(right, Time.deltaTime);
    }

    private void Observe(HandRig hand, EVAPoseHand data, float dt)
    {
        if (hand == null) return;
        if (data == null || !hand.palm || !HasCompleteFingers(hand))
        {
            hand.tracked = hand.hasCandidate = false;
            return;
        }

        Vector3 Point(int i)
        {
            var p = data.landmarks[i];
            return new Vector3(mirrorHorizontal ? p.x : -p.x, -p.y, -p.z);
        }

        Vector3 wrist = Point(0), index = Point(5), pinky = Point(17);
        Vector3 across = pinky - index;
        Vector3 forward = (index + pinky) * .5f - wrist;
        if (across.sqrMagnitude < .012f * .012f || forward.sqrMagnitude < .012f * .012f ||
            !BuildBasis(across, forward, out var measured))
        {
            hand.tracked = hand.hasCandidate = false;
            return;
        }

        // Confirm the first observation and large discontinuities before updating filters.
        // Rejecting an unconfirmed spike preserves the existing filter history instead of wiping it.
        float jump = Mathf.Max(45f, 600f * Mathf.Min(dt, .1f));
        if ((!hand.hasSource || Quaternion.Angle(hand.lastAccepted, measured) > jump) &&
            !(hand.hasCandidate && Quaternion.Angle(hand.candidate, measured) <= 25f))
        {
            if (hand.hasCandidate)
            {
                hand.hasCandidate = false;
                hand.tracked = false;
                return;
            }
            hand.candidate = measured;
            hand.hasCandidate = true;
            return;
        }

        hand.hasCandidate = false;
        hand.lastAccepted = measured;
        hand.tracked = true;

        float responsiveness = hand.hasFilter ? (smoothingSeconds / 0.1f) : 0f;
        hand.source = hand.palmFilter.Filter(measured, dt, responsiveness);

        Quaternion toPalm = Quaternion.Inverse(measured);
        for (int i = 0; i < 21; i++)
        {
            Vector3 point = toPalm * (Point(i) - wrist);
            hand.filtered[i] = hand.pointFilters[i].Filter(point, dt, responsiveness);
        }
        hand.hasFilter = true;

        for (int f = 0; f < 5; f++)
        {
            int start = f == 0 ? 1 : 5 + (f - 1) * 4;
            hand.fingerValid[f] = true;
            for (int j = 0; j < 3; j++)
            {
                float length = (hand.filtered[start + j + 1] - hand.filtered[start + j]).magnitude;
                if (length < .003f || length > .12f) hand.fingerValid[f] = false;
            }
        }
        hand.hasSource = true;
    }

    private void Apply(HandRig hand, float dt)
    {
        if (hand == null || !hand.palm) return;
        float step = dt / .3f;
        hand.missingSeconds = hand.tracked ? 0f : hand.missingSeconds + dt;

        if (!hand.tracked && hand.missingSeconds > .12f && hand.missingSeconds - dt <= .12f)
            hand.hasFilter = false;

        // A missing hand packet in a continuing body stream need not move the wrist.
        float targetWeight = hand.tracked ? strength : 0f;
        if (!hand.tracked && previousSnapshot != null && hand.missingSeconds <= .12f)
            targetWeight = Mathf.Min(hand.weight, strength);

        hand.weight = Mathf.MoveTowards(hand.weight, targetWeight, step);
        for (int f = 0; f < 5; f++)
            hand.fingerWeight[f] = Mathf.MoveTowards(hand.fingerWeight[f],
                hand.tracked && hand.fingerValid[f] ? strength : 0f, step);

        if (!hand.hasSource) return;
        if (hand.weight <= 0f && Quaternion.Angle(hand.offset, Quaternion.identity) < .01f)
        {
            if (!hand.tracked)
            {
                hand.relative = Quaternion.identity;
                hand.forearmTwist = 0f;
            }
            return;
        }
        if (!TryRigBasis(hand, out var avatar)) return;

        hand.animatedPalm = hand.palm.localRotation;
        if (hand.forearm) hand.animatedForearm = hand.forearm.localRotation;
        for (int f = 0; f < 5; f++)
            for (int j = 0; j < 3; j++)
                hand.animatedFingers[f, j] = hand.fingers[f, j].localRotation;
        hand.applied = true;

        Quaternion localBasis = Quaternion.Inverse(hand.palm.rotation) * avatar;
        if (hand.tracked)
        {
            // Swing-twist residual: forearm IK already rotated the parent; apply only the remaining palm orientation.
            Quaternion desired = rig.transform.rotation * cameraToRigRotation * hand.source;
            Quaternion relative = localBasis * Quaternion.Inverse(avatar) * desired * Quaternion.Inverse(localBasis);
            if (Quaternion.Dot(hand.relative, relative) < 0f)
                relative = new Quaternion(-relative.x, -relative.y, -relative.z, -relative.w);
            hand.relative = relative;
        }

        hand.relative.ToAngleAxis(out float angle, out Vector3 axis);
        Quaternion targetOffset = Quaternion.AngleAxis(angle * hand.weight, axis);
        hand.offset = Quaternion.RotateTowards(hand.offset, targetOffset, 360f * Mathf.Min(dt, .05f));
        hand.palm.localRotation = hand.animatedPalm * hand.offset;
        if (hand.forearm)
        {
            Quaternion desiredPalm = hand.palm.rotation;
            Quaternion basePalm = hand.forearm.rotation * hand.animatedPalm;
            Quaternion delta = desiredPalm * Quaternion.Inverse(basePalm);
            Vector3 forearmAxis = (hand.palm.position - hand.forearm.position).normalized;
            float projected = Vector3.Dot(new Vector3(delta.x, delta.y, delta.z), forearmAxis);
            float targetTwist = hand.forearmTwist;
            // Pure 180-degree swing has no uniquely defined axial twist.
            if (projected * projected + delta.w * delta.w > .000001f)
            {
                float twistAngle = 2f * Mathf.Atan2(projected, delta.w) * Mathf.Rad2Deg;
                float continuous = hand.forearmTwist / ForearmTwistShare;
                twistAngle = continuous + Mathf.DeltaAngle(continuous, twistAngle);
                targetTwist = Mathf.Clamp(twistAngle * ForearmTwistShare, -120f, 120f);
            }
            hand.forearmTwist = Mathf.MoveTowards(hand.forearmTwist, targetTwist, 240f * Mathf.Min(dt, .05f));
            // Rotating about elbow-to-wrist leaves the IK endpoint fixed.
            // Compensating at the palm preserves its final world orientation.
            hand.forearm.rotation = Quaternion.AngleAxis(hand.forearmTwist, forearmAxis) * hand.forearm.rotation;
            hand.palm.rotation = desiredPalm;
        }
        if (!TryRigBasis(hand, out avatar)) return;

        for (int f = 0; f < 5; f++)
        {
            int start = f == 0 ? 1 : 5 + (f - 1) * 4;
            for (int j = 0; j < 3; j++)
            {
                Transform bone = hand.fingers[f, j];
                Vector3 target = hand.filtered[start + j + 1] - hand.filtered[start + j];
                Vector3 current = j < 2
                    ? hand.fingers[f, j + 1].position - bone.position
                    : hand.fingers[f, 2].position - hand.fingers[f, 1].position;
                if (target.sqrMagnitude < .000001f || current.sqrMagnitude < .000001f) continue;
                Vector3 mapped = avatar * target.normalized;
                bone.rotation = Quaternion.FromToRotation(current, mapped) * bone.rotation;
                bone.localRotation = Quaternion.Slerp(hand.animatedFingers[f, j], bone.localRotation,
                    hand.fingerWeight[f]);
            }
        }
    }

    private static bool TryRigBasis(HandRig hand, out Quaternion basis)
    {
        Vector3 index = hand.fingers[1, 0].position;
        Vector3 pinky = hand.fingers[4, 0].position;
        return BuildBasis(pinky - index, (index + pinky) * .5f - hand.palm.position, out basis);
    }

    private static bool BuildBasis(Vector3 across, Vector3 forward, out Quaternion basis)
    {
        basis = Quaternion.identity;
        if (across.sqrMagnitude < .000001f || forward.sqrMagnitude < .000001f) return false;
        Vector3 normal = Vector3.Cross(across, forward);
        if (normal.sqrMagnitude < .09f * across.sqrMagnitude * forward.sqrMagnitude) return false;
        basis = Quaternion.LookRotation(forward, normal);
        return true;
    }

    private static EVAPoseHand Find(EVAPoseFrame frame, string side)
    {
        if (frame?.hands == null) return null;
        foreach (var hand in frame.hands)
            if (hand.side == side) return hand;
        return null;
    }

    private static bool HasCompleteFingers(HandRig hand)
    {
        for (int f = 0; f < 5; f++)
            for (int j = 0; j < 3; j++)
                if (!hand.fingers[f, j]) return false;
        return true;
    }

    private static void ResetTracking(HandRig hand)
    {
        if (hand == null) return;
        hand.tracked = hand.hasFilter = hand.hasSource = hand.hasCandidate = false;
        hand.offset = hand.relative = Quaternion.identity;
        hand.weight = hand.forearmTwist = 0f;
        hand.ResetFilters();
        for (int f = 0; f < 5; f++)
        {
            hand.fingerValid[f] = false;
            hand.fingerWeight[f] = 0f;
        }
    }

    private static void Restore(HandRig hand)
    {
        if (hand == null || !hand.applied) return;
        if (hand.forearm) hand.forearm.localRotation = hand.animatedForearm;
        if (hand.palm) hand.palm.localRotation = hand.animatedPalm;
        for (int f = 0; f < 5; f++)
            for (int j = 0; j < 3; j++)
                if (hand.fingers[f, j]) hand.fingers[f, j].localRotation = hand.animatedFingers[f, j];
        hand.applied = false;
    }

    private void Bind(Animator active)
    {
        Restore(left);
        Restore(right);
        rig = active;
        previousSnapshot = null;
        previousTimestamp = 0;
        left = new HandRig();
        right = new HandRig();
        Transform skeleton = rig ? rig.transform.Find("Bip01") : null;
        if (!skeleton) return;
        foreach (var bone in skeleton.GetComponentsInChildren<Transform>(true))
        {
            if (bone.name == "Bip01 L Forearm") left.forearm = bone;
            if (bone.name == "Bip01 R Forearm") right.forearm = bone;
            if (bone.name == "Bip01 L Hand") left.palm = bone;
            if (bone.name == "Bip01 R Hand") right.palm = bone;
            for (int f = 0; f < 5; f++)
                for (int j = 0; j < 3; j++)
                {
                    string suffix = j == 0 ? "" : j.ToString();
                    if (bone.name == "Bip01 L Finger" + f + suffix) left.fingers[f, j] = bone;
                    if (bone.name == "Bip01 R Finger" + f + suffix) right.fingers[f, j] = bone;
                }
        }
        if (!left.palm || !right.palm || !HasCompleteFingers(left) || !HasCompleteFingers(right))
            Debug.LogWarning("[EVA Mirroring] Finger-Rig unvollständig: " + rig.name, this);
    }

    private void OnDisable()
    {
        Restore(left);
        Restore(right);
        rig = null;
    }
}
