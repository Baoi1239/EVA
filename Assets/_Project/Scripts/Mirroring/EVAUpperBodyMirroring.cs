using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies independently tracked upper-body segments after the Animator evaluates its base pose.
/// Uses a speed-adaptive 1 Euro filter and head-relative self-contact anchoring for hand-to-head gestures.
/// </summary>
[RequireComponent(typeof(EVALowerBodyMirroring)), DefaultExecutionOrder(200), DisallowMultipleComponent]
public sealed class EVAUpperBodyMirroring : MonoBehaviour
{
    [SerializeField] private EVAPoseReceiver receiver;
    [SerializeField] private EVAAnimationController animationController;
    [SerializeField] private EVALowerBodyMirroring lowerBody;
    [SerializeField] private bool mirrorHorizontal = true;
    [SerializeField, Range(0f, 1f)] private float strength = 0.7f;
    [SerializeField, Range(0f, 1f)] private float minimumConfidence = 0.5f;
    [SerializeField, Min(0.05f)] private float fadeSeconds = 0.3f;
    [SerializeField, Range(0f, .25f)] private float smoothingSeconds = .1f;
    [SerializeField] private Vector3 torsoLimits = new Vector3(30, 45, 20);
    [SerializeField] private float backwardLimit = 15;
    [SerializeField] private Vector3 headLimits = new Vector3(30, 60, 25);

    [Header("Self-Contact Retargeting (Hand-to-Head)")]
    [SerializeField, Range(0.08f, 0.30f)] private float headContactOuterMeters = 0.22f;
    [SerializeField, Range(0.04f, 0.20f)] private float headContactInnerMeters = 0.11f;
    [SerializeField, Range(0.06f, 0.18f)] private float avatarHeadCollisionRadius = 0.105f;

    private class Segment
    {
        public bool tracked;
        public float weight;
        public void Blend(float targetStrength, float step) =>
            weight = Mathf.MoveTowards(weight, tracked ? targetStrength : 0f, step);
    }

    private sealed class Orientation : Segment
    {
        public Quaternion reference = Quaternion.identity, filtered = Quaternion.identity;
        public readonly EVAOneEuroQuaternion filter = new EVAOneEuroQuaternion(1.8f, 0.04f, 1.0f);
    }

    private struct ArmPose
    {
        public Vector3 upper, lower;
        public Vector3 headToWristLocal;
        public float headScale;
        public bool hasHeadContext;
    }

    private sealed class Arm : Segment
    {
        public readonly List<float> upperSamples = new List<float>();
        public readonly List<float> lowerSamples = new List<float>();
        public float referenceUpper, referenceLower;

        public void SampleLengths(ArmPose pose, bool first)
        {
            if (first)
            {
                upperSamples.Clear();
                lowerSamples.Clear();
            }
            upperSamples.Add(pose.upper.magnitude);
            lowerSamples.Add(pose.lower.magnitude);
        }

        public void CaptureLengths()
        {
            upperSamples.Sort();
            lowerSamples.Sort();
            referenceUpper = upperSamples[upperSamples.Count / 2];
            referenceLower = lowerSamples[lowerSamples.Count / 2];
        }
        public Transform clavicle, upper, lower, hand;
        public Vector3 wristTarget, elbowHint, pole, wristAxis;
        public float contactWeight;
        public Vector3 contactDirection;
        public float twistDegrees;
        public bool initialized;
        public readonly EVAOneEuroVector3 wristFilter = new EVAOneEuroVector3(1.8f, 2.2f, 1.0f);
        public readonly EVAOneEuroVector3 elbowFilter = new EVAOneEuroVector3(1.6f, 1.8f, 1.0f);
    }

    private Animator rig;
    private Transform spine, chest, neck, head;
    private Arm left, right;
    private Orientation torso, face;
    private Transform[] drivenBones;
    private Quaternion[] animatedLocals;
    private bool applied;
    private EVAMirroringSnapshot previousSnapshot;
    private string selectionId;
    private int trackingGeneration;
    private bool seedFilters;
    private long sampleStart;
    private int samples;
    private Quaternion observedTorso;

    private EVAHandMirroring hands;
    internal EVALowerBodyMirroring Legs => lowerBody;
    public bool IsCalibrated { get; private set; }
    public string CalibrationStatus { get; private set; }
    public float Strength => strength;
    public float SmoothingSeconds => smoothingSeconds;
    public bool MirrorsHorizontal => mirrorHorizontal;
    internal Quaternion CameraToRigRotation => IsCalibrated
        ? Quaternion.Inverse(torso.reference) : Quaternion.identity;
    public bool TracksLeftArm => IsCalibrated && left != null && left.tracked;
    public bool TracksRightArm => IsCalibrated && right != null && right.tracked;
    public bool TracksTorso => IsCalibrated && torso != null && torso.tracked;
    public bool TracksHead => IsCalibrated && face != null && face.tracked;

    public void SetStrength(float value)
    {
        strength = Mathf.Clamp01(value);
        if (hands) hands.SetStrength(strength);
        if (lowerBody) lowerBody.SetStrength(strength);
    }

    public void SetSmoothingSeconds(float value)
    {
        smoothingSeconds = Mathf.Clamp(value, 0f, .25f);
        if (hands) hands.SetSmoothingSeconds(smoothingSeconds);
        if (lowerBody) lowerBody.SetSmoothingSeconds(smoothingSeconds);
    }

    public void RequestCalibration()
    {
        if (lowerBody) lowerBody.ResetCalibration();
        ResetUpperCalibration();
    }

    private void ResetUpperCalibration()
    {
        if (hands) hands.ClearCalibration();
        IsCalibrated = false;
        samples = 0;
        previousSnapshot = null;
        CalibrationStatus = "Frontal stehen · Arme locker und sichtbar halten";
        torso = new Orientation();
        face = new Orientation();
        observedTorso = Quaternion.identity;
        foreach (var arm in new[] { left, right })
        {
            if (arm == null) continue;
            arm.initialized = arm.tracked = false;
            arm.weight = 0f;
            arm.twistDegrees = 0f;
            arm.wristAxis = Vector3.down;
            arm.pole = Vector3.back;
            arm.wristFilter.Reset();
            arm.elbowFilter.Reset();
        }
    }

    private void Awake()
    {
        if (!receiver) receiver = GetComponent<EVAPoseReceiver>();
        if (!animationController) animationController = GetComponent<EVAAnimationController>();
        if (!lowerBody) lowerBody = GetComponent<EVALowerBodyMirroring>();
        hands = GetComponent<EVAHandMirroring>();
        if (hands)
        {
            hands.SetMirrorHorizontal(mirrorHorizontal);
            hands.SetStrength(strength);
            hands.SetSmoothingSeconds(smoothingSeconds);
        }
        lowerBody.SetMirrorHorizontal(mirrorHorizontal);
        lowerBody.SetStrength(strength);
        lowerBody.SetSmoothingSeconds(smoothingSeconds);
    }

    // Restore even bones for which the current clip has no rotation curve.
    private void Update() => RestoreAnimation();

    private void LateUpdate()
    {
        Animator active = animationController ? animationController.CurrentAnimator : null;
        if (active && (!active.isInitialized || !active.isActiveAndEnabled)) active = null;
        if (rig != active) Bind(active);
        if (!rig) return;

        var snapshot = receiver && receiver.HasFreshPose ? receiver.LatestSnapshot : null;
        string incomingSelection = snapshot?.Frame.selectionId;
        if (!string.IsNullOrEmpty(incomingSelection) && incomingSelection != selectionId)
        {
            selectionId = incomingSelection;
            ResetUpperCalibration();
        }

        if (snapshot != null && trackingGeneration != snapshot.Generation)
        {
            trackingGeneration = snapshot.Generation;
            seedFilters = true;
            previousSnapshot = null;
            samples = 0;
            torso.filter.Reset();
            face.filter.Reset();
            foreach (var arm in new[] { left, right })
            {
                arm.initialized = false;
                arm.twistDegrees = 0f;
                arm.pole = Vector3.back;
                arm.wristAxis = Vector3.down;
                arm.wristFilter.Reset();
                arm.elbowFilter.Reset();
            }
        }

        Tick(snapshot, Time.deltaTime);
    }

    private void Tick(EVAMirroringSnapshot snapshot, float seconds)
    {
        if (snapshot == null)
        {
            torso.tracked = face.tracked = left.tracked = right.tracked = false;
            seedFilters = true;
            // A new tracking generation resets samples. Render gaps alone do not.
        }
        else if (snapshot != previousSnapshot)
        {
            float dt = previousSnapshot == null
                ? 0f
                : (snapshot.Frame.sourceTimestampMs - previousSnapshot.Frame.sourceTimestampMs) * .001f;
            if (dt <= 0f || dt > .5f) { samples = 0; seedFilters = true; }
            previousSnapshot = snapshot;
            Observe(snapshot, dt > 0f && dt <= .5f ? dt : 1f / 30f);
            seedFilters = false;
        }

        if (!IsCalibrated) return;

        for (int i = 0; i < drivenBones.Length; i++)
            if (drivenBones[i]) animatedLocals[i] = drivenBones[i].localRotation;
        applied = true;

        float step = seconds / Mathf.Max(.05f, fadeSeconds);
        torso.Blend(strength, step);
        face.Blend(strength, step);

        Quaternion root = rig.transform.rotation;
        Quaternion trunkOffset = Quaternion.Slerp(Quaternion.identity, torso.filtered, torso.weight);
        Quaternion pelvisOffset = lowerBody && lowerBody.Ready
            ? lowerBody.AppliedPelvisLocalOffset
            : Quaternion.identity;

        // The pelvis is an ancestor of both spine bones. Only add the remaining world rotation.
        SplitRotation(spine, chest, root, trunkOffset * Quaternion.Inverse(pelvisOffset), .4f);
        Quaternion body = root * trunkOffset;
        SplitRotation(neck, head, body, Quaternion.Slerp(Quaternion.identity, face.filtered, face.weight), .3f);

        left.Blend(strength, step);
        right.Blend(strength, step);
        DriveArm(left, body, seconds);
        DriveArm(right, body, seconds);
    }

    private void Observe(EVAMirroringSnapshot snapshot, float dt)
    {
        var regions = snapshot.ValidRegions;
        long timestamp = snapshot.Frame.sourceTimestampMs;

        torso.tracked = ReadTorso(snapshot, out var trunk);
        if (torso.tracked) observedTorso = trunk;
        Quaternion inverse = Quaternion.Inverse(observedTorso);

        face.tracked = ReadHead(snapshot, out var headWorld, out var headCenterCam, out float earWidthCam);
        Quaternion headRelative = inverse * headWorld;

        int leftShoulderIdx = mirrorHorizontal ? 12 : 11;
        int rightShoulderIdx = mirrorHorizontal ? 11 : 12;
        bool leftArmAllowed = mirrorHorizontal ? regions.rightArm : regions.leftArm;
        bool rightArmAllowed = mirrorHorizontal ? regions.leftArm : regions.rightArm;

        left.tracked = ReadArm(snapshot, leftShoulderIdx, inverse, face.tracked, headCenterCam, earWidthCam, out var l) && leftArmAllowed;
        right.tracked = ReadArm(snapshot, rightShoulderIdx, inverse, face.tracked, headCenterCam, earWidthCam, out var r) && rightArmAllowed;

        if (!IsCalibrated)
        {
            string missing = !torso.tracked ? "Schultern und Hüften" : !face.tracked ? "Nase und Ohren"
                : !left.tracked ? "Arm L" : !right.tracked ? "Arm R" : null;
            if (missing != null)
            {
                CalibrationStatus = "Kalibrierung · sichtbar machen: " + missing;
                samples = 0;
                return;
            }
            if (samples == 0) sampleStart = timestamp;
            left.SampleLengths(l, samples == 0);
            right.SampleLengths(r, samples == 0);
            float fraction = 1f / ++samples;
            torso.reference = Quaternion.Slerp(torso.reference, trunk, fraction);
            face.reference = Quaternion.Slerp(face.reference, headRelative, fraction);
            CalibrationStatus = "Eine Sekunde frontal stehen · Arme locker halten";
            if (timestamp - sampleStart < 1000) return;

            left.CaptureLengths();
            right.CaptureLengths();
            IsCalibrated = true;
            if (hands) hands.SetCameraToRigRotation(CameraToRigRotation);
            CalibrationStatus = "Kalibriert";
            torso.filter.Reset();
            face.filter.Reset();
        }

        float responsiveness = seedFilters ? 0f : (smoothingSeconds / 0.1f);
        if (torso.tracked) Filter(torso, Quaternion.Inverse(torso.reference) * trunk, torsoLimits, backwardLimit, dt, responsiveness);
        else torso.filter.Reset();
        if (face.tracked) Filter(face, headRelative * Quaternion.Inverse(face.reference), headLimits, headLimits.x, dt, responsiveness);
        else face.filter.Reset();
        if (left.tracked) UpdateArm(left, l, dt, responsiveness);
        else { left.wristFilter.Reset(); left.elbowFilter.Reset(); }
        if (right.tracked) UpdateArm(right, r, dt, responsiveness);
        else { right.wristFilter.Reset(); right.elbowFilter.Reset(); }
    }

    private static void Filter(
        Orientation region,
        Quaternion delta,
        Vector3 limits,
        float backward,
        float dt,
        float responsiveness)
    {
        Vector3 a = delta.eulerAngles;
        var target = Quaternion.Euler(
            Mathf.Clamp(Mathf.DeltaAngle(0, a.x), -backward, limits.x),
            Mathf.Clamp(Mathf.DeltaAngle(0, a.y), -limits.y, limits.y),
            Mathf.Clamp(Mathf.DeltaAngle(0, a.z), -limits.z, limits.z));
        region.filtered = region.filter.Filter(target, dt, responsiveness);
    }

    private static void SplitRotation(Transform first, Transform second, Quaternion space, Quaternion offset, float share)
    {
        if (first) first.rotation = space * Quaternion.Slerp(Quaternion.identity, offset, second ? share : 1f)
            * Quaternion.Inverse(space) * first.rotation;
        if (second) second.rotation = space * Quaternion.Slerp(Quaternion.identity, offset, first ? 1f - share : 1f)
            * Quaternion.Inverse(space) * second.rotation;
    }

    private bool ReadTorso(EVAMirroringSnapshot snapshot, out Quaternion orientation)
    {
        orientation = Quaternion.identity;
        if (!snapshot.ValidRegions.torso
            || !snapshot.TryGetPoint(11, mirrorHorizontal, minimumConfidence, out var ls)
            || !snapshot.TryGetPoint(12, mirrorHorizontal, minimumConfidence, out var rs)
            || !snapshot.TryGetPoint(23, mirrorHorizontal, minimumConfidence, out var lh)
            || !snapshot.TryGetPoint(24, mirrorHorizontal, minimumConfidence, out var rh))
            return false;

        Vector3 across = mirrorHorizontal ? ls - rs : rs - ls;
        Vector3 up = (ls + rs - lh - rh) * 0.5f;
        if (!Usable(across) || !Usable(up)) return false;
        Vector3 forward = Vector3.Cross(across.normalized, up.normalized);
        if (!Usable(forward)) return false;
        orientation = Quaternion.LookRotation(forward, up);
        return true;
    }

    private bool ReadHead(
        EVAMirroringSnapshot snapshot,
        out Quaternion orientation,
        out Vector3 headCenter,
        out float earSpan)
    {
        orientation = Quaternion.identity;
        headCenter = Vector3.zero;
        earSpan = 0.15f;
        if (!snapshot.TryGetPoint(0, mirrorHorizontal, minimumConfidence, out var nose)
            || !snapshot.TryGetPoint(7, mirrorHorizontal, minimumConfidence, out var le)
            || !snapshot.TryGetPoint(8, mirrorHorizontal, minimumConfidence, out var re))
            return false;

        Vector3 across = mirrorHorizontal ? le - re : re - le;
        if (!Usable(across)) return false;
        headCenter = (le + re) * 0.5f;
        earSpan = Mathf.Clamp(across.magnitude, 0.10f, 0.25f);
        Vector3 forward = Vector3.ProjectOnPlane(nose - headCenter, across);
        if (!Usable(forward)) return false;
        orientation = Quaternion.LookRotation(forward, Vector3.Cross(forward, across));
        return true;
    }

    private bool ReadArm(
        EVAMirroringSnapshot snapshot,
        int side,
        Quaternion inverse,
        bool hasHead,
        Vector3 headCenterCam,
        float earSpanCam,
        out ArmPose pose)
    {
        pose = default;
        if (!snapshot.TryGetPoint(side, mirrorHorizontal, minimumConfidence, out var shoulder)
            || !snapshot.TryGetPoint(side + 2, mirrorHorizontal, minimumConfidence, out var elbow)
            || !snapshot.TryGetPoint(side + 4, mirrorHorizontal, minimumConfidence, out var wrist))
            return false;

        pose.upper = inverse * (elbow - shoulder);
        pose.lower = inverse * (wrist - elbow);
        pose.hasHeadContext = hasHead;
        if (hasHead)
        {
            pose.headToWristLocal = inverse * (wrist - headCenterCam);
            pose.headScale = earSpanCam;
        }
        return Usable(pose.upper) && Usable(pose.lower);
    }

    private void UpdateArm(Arm arm, ArmPose pose, float dt, float responsiveness)
    {
        if (!arm.upper || !arm.lower || !arm.hand) { arm.tracked = false; return; }
        float upper = Vector3.Distance(arm.upper.position, arm.lower.position);
        float lower = Vector3.Distance(arm.lower.position, arm.hand.position);
        Vector3 elbow = pose.upper.normalized * upper;
        Vector3 rawWrist = elbow + pose.lower.normalized * lower;
        float reach = (pose.upper + pose.lower).magnitude;
        float a = arm.referenceUpper;
        float b = arm.referenceLower;
        // Transfer elbow bend from the person's calibrated reach to the avatar's lengths.
        float cosine = Mathf.Clamp((reach * reach - a * a - b * b) / (2f * a * b), -1f, 1f);
        float rigReach = Mathf.Sqrt(Mathf.Max(0f, upper * upper + lower * lower + 2f * upper * lower * cosine));
        rawWrist = rawWrist.normalized * rigReach;

        float outer = Mathf.Max(headContactOuterMeters, headContactInnerMeters + .001f);
        float distance = pose.hasHeadContext ? pose.headToWristLocal.magnitude * (.15f / pose.headScale) : outer;
        arm.contactWeight = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(headContactInnerMeters, outer, distance));
        arm.contactDirection = pose.headToWristLocal.sqrMagnitude > .0001f ? pose.headToWristLocal.normalized : Vector3.up;

        arm.elbowHint = arm.initialized
            ? arm.elbowFilter.Filter(elbow, dt, responsiveness)
            : arm.elbowFilter.Filter(elbow, 0f, 0f);
        arm.wristTarget = arm.initialized
            ? arm.wristFilter.Filter(rawWrist, dt, responsiveness)
            : arm.wristFilter.Filter(rawWrist, 0f, 0f);
        arm.initialized = true;

        Vector3 axis = arm.wristTarget.normalized;
        if (axis.sqrMagnitude < .5f) return;
        Vector3 hint = Vector3.ProjectOnPlane(arm.elbowHint, axis);
        Vector3 transported = Quaternion.FromToRotation(arm.wristAxis, axis) * arm.pole;
        Vector3 previousPole = Vector3.ProjectOnPlane(transported, axis);
        arm.wristAxis = axis;
        if (previousPole.sqrMagnitude < .001f)
            previousPole = Vector3.ProjectOnPlane(Mathf.Abs(axis.y) < .8f ? Vector3.down : Vector3.back, axis);
        arm.pole = previousPole.normalized;
        if (hint.magnitude > .1f * upper)
        {
            float angle = Vector3.SignedAngle(arm.pole, hint, axis);
            arm.pole = Quaternion.AngleAxis(Mathf.Clamp(angle, -360f * dt, 360f * dt), axis) * arm.pole;
        }
    }

    private void DriveArm(Arm arm, Quaternion body, float seconds)
    {
        if (!arm.initialized || arm.weight <= 0f) return;

        Quaternion upperBase = arm.upper.localRotation, lowerBase = arm.lower.localRotation;
        Quaternion shoulderBase = arm.clavicle ? arm.clavicle.localRotation : Quaternion.identity;
        if (arm.clavicle)
        {
            Vector3 lateral = arm.upper.position - arm.clavicle.position;
            float lift = Mathf.Clamp01((Vector3.Angle(Vector3.down, arm.elbowHint) - 60f) / 100f);
            arm.clavicle.rotation = Quaternion.AngleAxis(20f * lift, Vector3.Cross(lateral, body * Vector3.up).normalized)
                * arm.clavicle.rotation;
        }
        Vector3 wrist = arm.wristTarget;
        if (arm.tracked && arm.contactWeight > 0f && head)
        {
            Vector3 center = head.position + head.up * .055f;
            Vector3 anchor = Quaternion.Inverse(body) * (center - arm.upper.position)
                + arm.contactDirection * avatarHeadCollisionRadius;
            wrist = Vector3.Lerp(wrist, anchor, arm.contactWeight);
        }
        Vector3 direction = body * wrist.normalized;
        if (direction.sqrMagnitude < .5f) return;
        float a = Vector3.Distance(arm.upper.position, arm.lower.position);
        float b = Vector3.Distance(arm.lower.position, arm.hand.position);
        float Reach(float degrees) => Mathf.Sqrt(a * a + b * b + 2f * a * b * Mathf.Cos(degrees * Mathf.Deg2Rad));
        float d = Mathf.Clamp(wrist.magnitude, Reach(150f), a + b);
        float along = (a * a - b * b + d * d) / (2f * d);
        // Transport the elbow plane when contact redirects the wrist.
        Vector3 pole = Quaternion.FromToRotation(body * arm.wristAxis, direction) * (body * arm.pole);
        Vector3 elbow = along * direction + Mathf.Sqrt(Mathf.Max(0f, a * a - along * along)) * pole;
        Vector3 forearm = d * direction - elbow;
        Vector3 oldUpper = arm.lower.position - arm.upper.position;
        Vector3 oldLower = arm.hand.position - arm.lower.position;
        Vector3 normal = Vector3.Cross(oldUpper.normalized, oldLower.normalized);
        if (normal.magnitude < .08f) normal = Vector3.Cross(oldUpper.normalized, body * Vector3.forward);
        Quaternion swing = Quaternion.FromToRotation(oldUpper, elbow);
        Vector3 targetNormal = Vector3.Cross(pole, direction);
        float twist = Vector3.SignedAngle(swing * normal, targetNormal, elbow);
        arm.twistDegrees = Mathf.MoveTowards(arm.twistDegrees, Mathf.Clamp(twist, -75f, 75f), 240f * seconds);
        arm.upper.rotation = Quaternion.AngleAxis(arm.twistDegrees, elbow.normalized) * swing * arm.upper.rotation;
        arm.lower.rotation = Quaternion.FromToRotation(arm.hand.position - arm.lower.position, forearm) * arm.lower.rotation;
        arm.upper.localRotation = Quaternion.Slerp(upperBase, arm.upper.localRotation, arm.weight);
        arm.lower.localRotation = Quaternion.Slerp(lowerBase, arm.lower.localRotation, arm.weight);
        if (arm.clavicle) arm.clavicle.localRotation = Quaternion.Slerp(shoulderBase, arm.clavicle.localRotation, arm.weight);
    }

    private static bool Usable(Vector3 direction) =>
        direction.sqrMagnitude >= 0.0001f && !float.IsInfinity(direction.sqrMagnitude);

    private void Bind(Animator animator)
    {
        RestoreAnimation();
        rig = animator;
        left = new Arm();
        right = new Arm();
        ResetUpperCalibration();
        spine = chest = neck = head = null;
        if (!rig) return;
        Transform skeleton = rig.transform.Find("Bip01");
        if (skeleton)
        {
            foreach (var bone in skeleton.GetComponentsInChildren<Transform>(true))
            {
                switch (bone.name)
                {
                    case "Bip01 L Clavicle": left.clavicle = bone; break;
                    case "Bip01 R Clavicle": right.clavicle = bone; break;
                    case "Bip01 Neck": neck = bone; break;
                    case "Bip01 Spine2": chest = bone; break;
                    case "Bip01 Spine1": spine = bone; break;
                    case "Bip01 Head": head = bone; break;
                    case "Bip01 L UpperArm": left.upper = bone; break;
                    case "Bip01 L Forearm": left.lower = bone; break;
                    case "Bip01 L Hand": left.hand = bone; break;
                    case "Bip01 R UpperArm": right.upper = bone; break;
                    case "Bip01 R Forearm": right.lower = bone; break;
                    case "Bip01 R Hand": right.hand = bone; break;
                }
            }
        }
        drivenBones = new[] { spine, chest, neck, head, left.clavicle, right.clavicle, left.upper, left.lower, right.upper, right.lower };
        animatedLocals = new Quaternion[drivenBones.Length];
        if (!chest || !head || !left.upper || !left.lower || !left.hand ||
            !right.upper || !right.lower || !right.hand)
            Debug.LogWarning("[EVA Mirroring] Unvollständiges Oberkörper-Rig: " + rig.name, this);
    }

    private void RestoreAnimation()
    {
        // Undo the hand driver first because it also distributes twist onto the forearm.
        if (hands) hands.RestoreAnimation();
        if (!applied) return;
        for (int i = 0; i < drivenBones.Length; i++)
            if (drivenBones[i]) drivenBones[i].localRotation = animatedLocals[i];
        applied = false;
    }

    private void OnDisable()
    {
        RestoreAnimation();
        Bind(null);
    }
}
