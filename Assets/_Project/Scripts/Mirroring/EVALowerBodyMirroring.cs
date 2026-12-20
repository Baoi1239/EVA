using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Drives pelvis height/tilt, legs, and planted foot contacts independently from upper-body IK.
/// Reads directly from EVAPoseReceiver.LatestSnapshot and shares pelvis world offset for spine splitting.
/// </summary>
[DefaultExecutionOrder(195), DisallowMultipleComponent]
public sealed class EVALowerBodyMirroring : MonoBehaviour
{
    public sealed class Leg
    {
        internal bool tracked, footTracked;
        internal Transform thigh, calf, ankle, toe;
        internal Vector3 hipPoint, kneePoint, anklePoint, footAxis;
        internal Vector3 neutralAnkle, neutralFoot, firstAnkle, firstKnee, firstAxis;
        private Vector3 quietAnkle, quietKnee;
        internal float weight, footWeight;
        private Vector3 meanUpper, meanLower, meanFoot;
        private float upperLength, lowerLength, referenceLength;
        private readonly List<float> upperSamples = new List<float>();
        private readonly List<float> lowerSamples = new List<float>();
        internal float soleDepth, neutralSoleDepth;
        internal Vector3 ankleOrigin, toeLever, desired, hint, previousTarget, contact;
        internal Vector3 animatedAnkle;
        internal Quaternion footOrigin, footTurn = Quaternion.identity;
        internal bool planted, hasTarget;
        private long lastFootSampleMs;
        private const long ContactGraceMs = 180;
        private bool UseFootPose => footTracked || planted;
        internal Quaternion thighBase, calfBase, footBase;

        // Stronger damping on knee direction suppresses monocular Z-depth chatter during squats.
        private readonly EVAOneEuroVector3 kneeHintFilter = new EVAOneEuroVector3(1.1f, 1.1f, 1.0f);
        private readonly EVAOneEuroQuaternion footTurnFilter = new EVAOneEuroQuaternion(1.8f, 0.03f, 1.0f);

        internal void ResetFilters()
        {
            kneeHintFilter.Reset();
            footTurnFilter.Reset();
        }

        internal void Read(
            EVAMirroringSnapshot snapshot,
            bool regionAllowed,
            bool mirrorHorizontal,
            float minimumConfidence,
            int hip,
            long timestamp)
        {
            tracked = regionAllowed
                && snapshot.TryGetPoint(hip, mirrorHorizontal, minimumConfidence, out hipPoint)
                && snapshot.TryGetPoint(hip + 2, mirrorHorizontal, minimumConfidence, out kneePoint)
                && snapshot.TryGetPoint(hip + 4, mirrorHorizontal, minimumConfidence, out anklePoint)
                && Vector3.Distance(kneePoint, hipPoint) > .08f
                && Vector3.Distance(anklePoint, kneePoint) > .08f;

            footTracked = false;
            if (tracked
                && snapshot.TryGetPoint(hip + 6, mirrorHorizontal, minimumConfidence, out var heel)
                && snapshot.TryGetPoint(hip + 8, mirrorHorizontal, minimumConfidence, out var tip))
            {
                footTracked = Vector3.Distance(tip, heel) > .04f;
                if (footTracked)
                {
                    footAxis = tip - heel;
                    soleDepth = Mathf.Min(tip.y, heel.y) - anklePoint.y;
                    lastFootSampleMs = timestamp;
                }
            }

            if (!tracked) { hasTarget = false; kneeHintFilter.Reset(); }
            if (!footTracked) footTurnFilter.Reset();
            if (!tracked || timestamp - lastFootSampleMs > ContactGraceMs) planted = false;
        }

        internal void SampleReference(float fraction)
        {
            meanUpper = Vector3.Lerp(meanUpper, (kneePoint - hipPoint).normalized, fraction);
            meanLower = Vector3.Lerp(meanLower, (anklePoint - kneePoint).normalized, fraction);
            meanFoot = Vector3.Lerp(meanFoot, footAxis.normalized, fraction);
            upperSamples.Add(Vector3.Distance(hipPoint, kneePoint));
            lowerSamples.Add(Vector3.Distance(kneePoint, anklePoint));
            neutralSoleDepth = Mathf.Lerp(neutralSoleDepth, soleDepth, fraction);
        }

        internal bool Quiet(float alpha)
        {
            quietAnkle = Vector3.Lerp(quietAnkle, anklePoint, alpha);
            quietKnee = Vector3.Lerp(quietKnee, kneePoint, alpha);
            return Vector3.Distance(firstAnkle, quietAnkle) < .035f
                && Vector3.Distance(firstKnee, quietKnee) < .04f
                && Vector3.Distance(firstAnkle, anklePoint) < .10f
                && Vector3.Angle(firstAxis, footAxis) < 12f;
        }

        internal void BeginWindow()
        {
            upperSamples.Clear();
            lowerSamples.Clear();
            firstAnkle = quietAnkle;
            firstKnee = quietKnee;
            firstAxis = footAxis;
        }

        internal void CaptureReference()
        {
            upperSamples.Sort();
            lowerSamples.Sort();
            referenceLength = upperSamples[upperSamples.Count / 2] + lowerSamples[lowerSamples.Count / 2];
            upperLength = Vector3.Distance(thigh.position, calf.position);
            lowerLength = Vector3.Distance(calf.position, ankle.position);
            neutralAnkle = meanUpper.normalized * upperLength + meanLower.normalized * lowerLength;
            neutralFoot = meanFoot.normalized;
            footOrigin = ankle.rotation;
            toeLever = toe.position - ankle.position;
            ResetFilters();
        }

        internal Vector3 Offset => (kneePoint - hipPoint).normalized * upperLength
            + (anklePoint - kneePoint).normalized * lowerLength - neutralAnkle;

        internal float FloorOffset => Offset.y + (UseFootPose && referenceLength > .01f
            ? (soleDepth - neutralSoleDepth) * (upperLength + lowerLength) / referenceLength : 0f);

        internal void Target(Quaternion root, Vector3 smoothedShift, float dt, float responsivenessScale)
        {
            if (!tracked) return;

            // Use already-smoothed pelvis shift directly to avoid double-lagging squats.
            Vector3 target = ankleOrigin + root * (Offset + smoothedShift);
            Vector3 rawKneeDirection = root * (kneePoint - hipPoint).normalized;
            hint = kneeHintFilter.Filter(rawKneeDirection, dt, responsivenessScale).normalized;

            if (footTracked)
            {
                Quaternion turn = Quaternion.FromToRotation(neutralFoot, footAxis.normalized);
                Quaternion worldTurn = root * turn * Quaternion.Inverse(root);
                footTurn = footTurnFilter.Filter(worldTurn, dt, responsivenessScale);
            }

            float rollLift = UseFootPose ? Mathf.Max(0f, toeLever.y - (footTurn * toeLever).y) : 0f;
            float clearance = target.y - ankleOrigin.y - rollLift;
            target.y = Mathf.Max(target.y, ankleOrigin.y + rollLift);

            float speed = hasTarget && dt > 0.0001f ? (target - previousTarget).magnitude / dt : 0f;
            if (planted && (clearance > .065f || Vector3.ProjectOnPlane(target - contact, Vector3.up).magnitude > .10f))
                planted = false;
            if (footTracked && !planted && clearance < .025f && speed < .20f)
            {
                contact = target;
                contact.y = ankleOrigin.y;
                planted = true;
            }

            previousTarget = target;
            desired = planted ? contact + Vector3.up * rollLift : target;
            hasTarget = true;
        }

        internal void Drive(float strength, float step, Vector3 fullHip)
        {
            thighBase = thigh.localRotation;
            calfBase = calf.localRotation;
            footBase = ankle.localRotation;
            weight = Mathf.MoveTowards(weight, tracked ? strength : 0f, step);
            footWeight = Mathf.MoveTowards(footWeight, UseFootPose ? strength : 0f, step);
            if (weight <= 0f) return;

            Vector3 toAnkle = Vector3.Lerp(animatedAnkle, desired, weight) - thigh.position;
            float upper = Vector3.Distance(thigh.position, calf.position);
            float lower = Vector3.Distance(calf.position, ankle.position);
            if (toAnkle.sqrMagnitude < .00001f || Mathf.Min(upper, lower) < .001f) return;

            float reach = Mathf.Clamp(toAnkle.magnitude, Mathf.Abs(upper - lower) + .0001f, upper + lower);
            if (weight < 1f)
            {
                float animatedBend = Vector3.Angle(calf.position - thigh.position, ankle.position - calf.position);
                float fullReachSq = (desired - fullHip).sqrMagnitude;
                float cosine = (fullReachSq - upper * upper - lower * lower) / (2f * upper * lower);
                float fullBend = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f));
                float bend = Mathf.Lerp(animatedBend * Mathf.Deg2Rad, fullBend, weight);
                reach = Mathf.Sqrt(Mathf.Max(0f, upper * upper + lower * lower + 2f * upper * lower * Mathf.Cos(bend)));
            }

            SolveAnkle(toAnkle, reach, upper, lower, hint, weight);
            ankle.rotation = Quaternion.Slerp(ankle.rotation, footTurn * footOrigin, footWeight);
        }

        internal void HoldIdleAnkle(Vector3 position, Quaternion rotation, Vector3 forward)
        {
            Vector3 target = position - thigh.position;
            float upper = Vector3.Distance(thigh.position, calf.position);
            float lower = Vector3.Distance(calf.position, ankle.position);
            if (target.sqrMagnitude < .00001f || Mathf.Min(upper, lower) < .001f) return;
            float reach = Mathf.Clamp(target.magnitude, Mathf.Abs(upper - lower) + .0001f, upper + lower);
            SolveAnkle(target, reach, upper, lower, forward, .1f);
            ankle.rotation = rotation;
        }

        private void SolveAnkle(Vector3 toAnkle, float reach, float upper, float lower, Vector3 hint, float weight)
        {
            Vector3 axis = toAnkle.normalized;
            Vector3 animatedPole = Vector3.ProjectOnPlane(calf.position - thigh.position, axis);
            Vector3 measuredPole = Vector3.ProjectOnPlane(hint, axis);
            Vector3 pole = Vector3.Slerp(animatedPole.normalized, measuredPole.normalized, weight);
            if (pole.sqrMagnitude < .0001f)
                pole = Vector3.ProjectOnPlane(calf.position - thigh.position, axis);

            float along = (upper * upper - lower * lower + reach * reach) / (2f * reach);
            Vector3 knee = thigh.position + along * axis
                + Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along)) * pole.normalized;

            thigh.rotation = Quaternion.FromToRotation(calf.position - thigh.position, knee - thigh.position) * thigh.rotation;
            calf.rotation = Quaternion.FromToRotation(ankle.position - calf.position,
                thigh.position + axis * reach - calf.position) * calf.rotation;
        }
    }

    [SerializeField] private EVAPoseReceiver receiver;
    [SerializeField] private EVAAnimationController animationController;
    [SerializeField] private bool mirrorHorizontal = true;
    [SerializeField, Range(0f, 1f)] private float strength = 0.7f;
    [SerializeField, Range(0f, 1f)] private float minimumConfidence = 0.5f;
    [SerializeField, Min(0.05f)] private float fadeSeconds = 0.3f;
    [SerializeField, Range(0f, .25f)] private float smoothingSeconds = .1f;

    internal readonly Leg Left = new Leg(), Right = new Leg();
    public bool Ready { get; private set; }
    public Quaternion AppliedPelvisLocalOffset { get; private set; } = Quaternion.identity;

    private Animator rig;
    private Transform pelvis, root;
    private bool bound, applied;
    private EVAMirroringSnapshot previousSnapshot;
    private string selectionId;
    private int trackingGeneration;
    private bool seedFilters;
    private long stableSince = -1;
    private int referenceSamples;
    private Vector3 neutralHipCenter;
    private Vector3 neutralAcross, firstAcross, shift, pelvisBasePosition;
    private Quaternion pelvisBaseRotation, tilt = Quaternion.identity;
    private float pelvisWeight, idleWeight;

    private readonly EVAOneEuroVector3 shiftFilter = new EVAOneEuroVector3(1.5f, 1.5f, 1.0f);
    private readonly EVAOneEuroQuaternion tiltFilter = new EVAOneEuroQuaternion(1.5f, 0.03f, 1.0f);

    public void SetMirrorHorizontal(bool value) => mirrorHorizontal = value;
    public void SetStrength(float value) => strength = Mathf.Clamp01(value);
    public void SetSmoothingSeconds(float value) => smoothingSeconds = Mathf.Clamp(value, 0f, .25f);

    private void Awake()
    {
        if (!receiver) receiver = GetComponent<EVAPoseReceiver>();
        if (!animationController) animationController = GetComponent<EVAAnimationController>();
    }

    private void Update() => Restore();

    private void LateUpdate()
    {
        Animator active = animationController ? animationController.CurrentAnimator : null;
        if (active && (!active.isInitialized || !active.isActiveAndEnabled)) active = null;
        if (rig != active) Bind(active);
        if (!rig || !bound)
        {
            AppliedPelvisLocalOffset = Quaternion.identity;
            return;
        }

        var snapshot = receiver && receiver.HasFreshPose ? receiver.LatestSnapshot : null;
        Tick(snapshot, Time.deltaTime);
        float idleTarget = rig.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Idle") ? 1f : 0f;
        idleWeight = Mathf.MoveTowards(idleWeight, idleTarget, Time.deltaTime / fadeSeconds);
        ApplyIdleSway(rig.transform, Time.time, idleWeight * (1f - pelvisWeight));
    }

    private void Tick(EVAMirroringSnapshot snapshot, float seconds)
    {
        if (!bound) return;
        string incomingSelection = snapshot?.Frame.selectionId;
        if (!string.IsNullOrEmpty(incomingSelection) && incomingSelection != selectionId)
        {
            selectionId = incomingSelection;
            ResetCalibration();
        }

        if (snapshot != null && trackingGeneration != snapshot.Generation)
        {
            trackingGeneration = snapshot.Generation;
            seedFilters = true;
            previousSnapshot = null;
            LoseTracking();
        }

        if (snapshot == null)
        {
            // Preserve the calibration window until the receiver changes generation.
            FadeTracking();
        }
        else if (snapshot != previousSnapshot)
        {
            float dt = previousSnapshot == null
                ? 0f
                : (snapshot.Frame.sourceTimestampMs - previousSnapshot.Frame.sourceTimestampMs) * .001f;
            previousSnapshot = snapshot;
            Observe(snapshot, dt);
            seedFilters = false;
        }

        float step = seconds / Mathf.Max(.05f, fadeSeconds);
        AppliedPelvisLocalOffset = Apply(rig.transform.rotation, strength, step);
    }

    public void Bind(Animator active)
    {
        Restore();
        ResetCalibration();
        rig = active;
        root = active ? active.transform : null;
        var skeleton = root ? root.Find("Bip01") : null;
        bound = false;
        if (!skeleton) return;
        var bones = skeleton.GetComponentsInChildren<Transform>(true);
        Transform Find(string name) => System.Array.Find(bones, t => t.name == "Bip01 " + name);
        bool BindLeg(Leg leg, string side)
        {
            leg.thigh = Find(side + " Thigh");
            leg.calf = Find(side + " Calf");
            leg.ankle = Find(side + " Foot");
            leg.toe = Find(side + " Toe0");
            return leg.thigh && leg.calf && leg.ankle && leg.toe;
        }
        pelvis = Find("Pelvis");
        bound = pelvis && BindLeg(Left, "L") && BindLeg(Right, "R");
    }

    public void LoseTracking()
    {
        stableSince = -1;
        FadeTracking();
    }

    private void FadeTracking()
    {
        seedFilters = true;
        Left.ResetFilters();
        Right.ResetFilters();
        Left.tracked = Right.tracked = Left.footTracked = Right.footTracked = false;
        Left.planted = Right.planted = Left.hasTarget = Right.hasTarget = false;
    }

    public void ResetCalibration()
    {
        LoseTracking();
        Ready = false;
        previousSnapshot = null;
        Left.weight = Right.weight = Left.footWeight = Right.footWeight = pelvisWeight = 0f;
        Left.footTurn = Right.footTurn = tilt = AppliedPelvisLocalOffset = Quaternion.identity;
        shift = Vector3.zero;
        shiftFilter.Reset();
        tiltFilter.Reset();
        Left.ResetFilters();
        Right.ResetFilters();
    }

    private void Observe(EVAMirroringSnapshot snapshot, float dt)
    {
        if (!bound) return;
        if (dt <= 0f || dt > .5f) LoseTracking();

        var regions = snapshot.ValidRegions;
        long timestamp = snapshot.Frame.sourceTimestampMs;

        bool leftAllowed = mirrorHorizontal ? regions.rightLeg : regions.leftLeg;
        bool rightAllowed = mirrorHorizontal ? regions.leftLeg : regions.rightLeg;

        Left.Read(snapshot, leftAllowed, mirrorHorizontal, minimumConfidence, mirrorHorizontal ? 24 : 23, timestamp);
        Right.Read(snapshot, rightAllowed, mirrorHorizontal, minimumConfidence, mirrorHorizontal ? 23 : 24, timestamp);

        Vector3 across = Right.hipPoint - Left.hipPoint;
        if (!Ready)
        {
            if (!Left.footTracked || !Right.footTracked || across.magnitude < .08f
                || Mathf.Abs(Left.anklePoint.y - Right.anklePoint.y) > .07f
                || Vector3.Angle(Left.kneePoint - Left.hipPoint, Left.anklePoint - Left.kneePoint) > 30f
                || Vector3.Angle(Right.kneePoint - Right.hipPoint, Right.anklePoint - Right.kneePoint) > 30f)
            {
                stableSince = -1;
                return;
            }

            float quietAlpha = stableSince < 0 ? 1f : 1f - Mathf.Exp(-Mathf.Max(dt, 1f / 30f) / .12f);
            bool leftQuiet = Left.Quiet(quietAlpha);
            bool rightQuiet = Right.Quiet(quietAlpha);
            if (stableSince < 0 || !leftQuiet || !rightQuiet || Vector3.Angle(firstAcross, across) > 6f)
            {
                stableSince = timestamp;
                referenceSamples = 0;
                firstAcross = across;
                Left.BeginWindow();
                Right.BeginWindow();
            }

            float fraction = 1f / ++referenceSamples;
            Left.SampleReference(fraction);
            Right.SampleReference(fraction);
            if (timestamp - stableSince < 1000) return;

            Left.CaptureReference();
            Right.CaptureReference();
            neutralAcross = across.normalized;
            neutralHipCenter = (Left.thigh.position + Right.thigh.position) * .5f;
            Vector3 halfWidth = root.rotation * neutralAcross * (.5f * Vector3.Distance(Left.thigh.position, Right.thigh.position));
            Left.ankleOrigin = neutralHipCenter - halfWidth + root.rotation * Left.neutralAnkle;
            Right.ankleOrigin = neutralHipCenter + halfWidth + root.rotation * Right.neutralAnkle;
            float ankleHeight = (Left.ankle.position.y + Right.ankle.position.y) * .5f;
            neutralHipCenter.y += ankleHeight - (Left.ankleOrigin.y + Right.ankleOrigin.y) * .5f;
            Left.ankleOrigin.y = Right.ankleOrigin.y = ankleHeight;
            shiftFilter.Reset();
            tiltFilter.Reset();
            Ready = true;
        }

        if (!Left.tracked && !Right.tracked) return;
        float clampedDt = dt > 0f && dt <= .5f ? dt : 1f / 30f;
        float responsiveness = seedFilters ? 0f : (smoothingSeconds / 0.1f);

        Leg support = !Left.tracked || (Right.tracked && Right.FloorOffset < Left.FloorOffset) ? Right : Left;
        float lateral = support.Offset.x;
        if (Left.tracked && Right.tracked && Mathf.Abs(Left.Offset.y - Right.Offset.y) < .035f)
            lateral = (Left.Offset.x + Right.Offset.x) * .5f;

        Vector3 targetShift = new Vector3(
            Mathf.Clamp(-lateral, -.16f, .16f),
            Mathf.Clamp(-support.FloorOffset, -.55f, .12f),
            Mathf.Clamp(-support.Offset.z, -.16f, .16f));

        shift = shiftFilter.Filter(targetShift, clampedDt, responsiveness);

        if (regions.torso
            && snapshot.TryGetPoint(23, mirrorHorizontal, minimumConfidence, out var hip23)
            && snapshot.TryGetPoint(24, mirrorHorizontal, minimumConfidence, out var hip24)
            && (hip23 - hip24).magnitude > .08f)
        {
            Vector3 hipAxis = mirrorHorizontal ? hip23 - hip24 : hip24 - hip23;
            Quaternion rawTilt = Quaternion.FromToRotation(neutralAcross, hipAxis.normalized);
            tilt = tiltFilter.Filter(rawTilt, clampedDt, responsiveness);
        }

        Left.Target(root.rotation, shift, clampedDt, responsiveness);
        Right.Target(root.rotation, shift, clampedDt, responsiveness);
    }

    private Quaternion Apply(Quaternion orientation, float targetStrength, float step)
    {
        if (!Ready) return Quaternion.identity;
        pelvisBasePosition = pelvis.localPosition;
        pelvisBaseRotation = pelvis.localRotation;
        applied = true;
        Left.animatedAnkle = Left.ankle.position;
        Right.animatedAnkle = Right.ankle.position;
        pelvisWeight = Mathf.MoveTowards(pelvisWeight, Left.tracked || Right.tracked ? targetStrength : 0f, step);

        Vector3 animatedAcross = Right.thigh.position - Left.thigh.position;
        Quaternion align = Quaternion.FromToRotation(animatedAcross, orientation * (tilt * neutralAcross));
        Vector3 fullCenter = neutralHipCenter + orientation * shift;
        Vector3 fullHalfWidth = align * animatedAcross * .5f;
        Quaternion worldOffset = Quaternion.Slerp(Quaternion.identity, align, pelvisWeight);

        pelvis.rotation = worldOffset * pelvis.rotation;
        Vector3 hipCenter = (Left.thigh.position + Right.thigh.position) * .5f;
        pelvis.position += (fullCenter - hipCenter) * pelvisWeight;

        Left.Drive(targetStrength, step, fullCenter - fullHalfWidth);
        Right.Drive(targetStrength, step, fullCenter + fullHalfWidth);

        int supports = (Left.planted ? 1 : 0) + (Right.planted ? 1 : 0);
        if (supports > 0)
        {
            float HeightError(Leg leg) => leg.planted
                ? Mathf.Lerp(leg.animatedAnkle.y, leg.desired.y, leg.weight) - leg.ankle.position.y : 0f;
            pelvis.position += Vector3.up * ((HeightError(Left) + HeightError(Right)) / supports);
        }
        return Quaternion.Inverse(orientation) * worldOffset * orientation;
    }

    private void ApplyIdleSway(Transform root, float seconds, float weight)
    {
        if (weight <= 0f) return;
        if (!applied)
        {
            pelvisBasePosition = pelvis.localPosition;
            pelvisBaseRotation = pelvis.localRotation;
            foreach (Leg leg in new[] { Left, Right })
            {
                leg.thighBase = leg.thigh.localRotation;
                leg.calfBase = leg.calf.localRotation;
                leg.footBase = leg.ankle.localRotation;
            }
            applied = true;
        }

        Vector3 leftPosition = Left.ankle.position;
        Vector3 rightPosition = Right.ankle.position;
        Quaternion leftRotation = Left.ankle.rotation;
        Quaternion rightRotation = Right.ankle.rotation;
        float sway = Mathf.Sin(seconds * (2f * Mathf.PI / 6f));
        pelvis.position += root.right * (.015f * sway * weight)
            - root.up * (.004f * Mathf.Abs(sway) * weight);
        Left.HoldIdleAnkle(leftPosition, leftRotation, root.forward);
        Right.HoldIdleAnkle(rightPosition, rightRotation, root.forward);
    }

    public void Restore()
    {
        if (!applied) return;
        applied = false;
        if (!pelvis) return;
        pelvis.localPosition = pelvisBasePosition;
        pelvis.localRotation = pelvisBaseRotation;
        RestoreLeg(Left);
        RestoreLeg(Right);
    }

    private static void RestoreLeg(Leg leg)
    {
        leg.thigh.localRotation = leg.thighBase;
        leg.calf.localRotation = leg.calfBase;
        leg.ankle.localRotation = leg.footBase;
    }

    private void OnDisable()
    {
        Restore();
        Bind(null);
    }
}
