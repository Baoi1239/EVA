using System;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WristPlaybackCheck
{
    const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    const float Dt = 1f / 30f;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MirroringDemo.unity");
        var body = UnityEngine.Object.FindFirstObjectByType<EVAUpperBodyMirroring>();
        var hands = body.GetComponent<EVAHandMirroring>() ?? body.gameObject.AddComponent<EVAHandMirroring>();
        var rig = body.GetComponent<EVAAnimationController>().CurrentAnimator;
        var type = typeof(EVAHandMirroring);
        type.GetMethod("Awake", Instance).Invoke(hands, null);
        typeof(EVAUpperBodyMirroring).GetMethod("Awake", Instance).Invoke(body, null);
        var restore = type.GetMethod("Restore", BindingFlags.Static | BindingFlags.NonPublic);
        var observe = type.GetMethod("Observe", Instance);
        var apply = type.GetMethod("Apply", Instance);
        foreach (var side in new[] {"left", "right"})
        foreach (float strength in new[] {.7f, 1f})
        foreach (float smoothing in new[] {0f, .1f})
        {
            type.GetMethod("Bind", Instance).Invoke(hands, new object[] {rig});
            var hand = type.GetField(side, Instance).GetValue(hands);
            var palm = (Transform)hand.GetType().GetField("palm").GetValue(hand);
            hands.SetStrength(strength);
            hands.SetSmoothingSeconds(smoothing);
            Quaternion neutral = palm.rotation;
            var fingers = (Transform[,])hand.GetType().GetField("fingers").GetValue(hand);
            Vector3 across = fingers[4,0].position - fingers[1,0].position;
            Vector3 forward = (fingers[4,0].position + fingers[1,0].position) * .5f - palm.position;
            var neutralBasis = Quaternion.Inverse(rig.transform.rotation) *
                Quaternion.LookRotation(forward, Vector3.Cross(across, forward));
            float peak = 0;
            void Frame(EVAPoseHand data)
            {
                Quaternion before = palm.rotation;
                Vector3 wristPosition = palm.position;
                Vector3 elbowPosition = palm.parent.position;
                restore.Invoke(null, new[] {hand});
                observe.Invoke(hands, new object[] {hand, data, Dt});
                apply.Invoke(hands, new object[] {hand, Dt});
                Check(Vector3.Distance(wristPosition,palm.position) < .00001f, "twist moved wrist");
                Check(Vector3.Distance(elbowPosition,palm.parent.position) < .00001f, "twist moved elbow");
                float step = Quaternion.Angle(before, palm.rotation);
                peak = Mathf.Max(peak, step);
                Check(step <= 12.1f, "wrist jumped " + step);
            }
            void Hold(float degrees, int frames)
            {
                var sample = Pose(side, neutralBasis, degrees);
                for (int i = 0; i < frames; i++) Frame(sample);
            }
            Hold(0, 20);
            Hold(165, 1);
            Check(Quaternion.Angle(neutral, palm.rotation) < .1f, "single flipped frame affected wrist");
            Check((bool)hand.GetType().GetField("tracked").GetValue(hand), "one outlier released tracking");
            Hold(0, 1);
            for (int angle = 5; angle <= 170; angle += 5) Hold(angle, 1);
            Hold(170, 24);
            var expectedForearm = (Quaternion)hand.GetType().GetField("animatedForearm").GetValue(hand);
            typeof(EVAUpperBodyMirroring).GetMethod("RestoreAnimation", Instance).Invoke(body, null);
            Check(Quaternion.Angle(expectedForearm, palm.parent.localRotation) < .05f,
                "body restore retained hand forearm twist");
            // Reapply without measuring this deliberately restored frame as a tracking step.
            observe.Invoke(hands, new object[] {hand, Pose(side, neutralBasis, 170), Dt});
            apply.Invoke(hands, new object[] {hand, Dt});
            Quaternion beforeCrossing = palm.rotation;
            for (int angle = 175; angle <= 190; angle += 5) Hold(angle, 1);
            Hold(190, 24);
            Check(Mathf.Abs(Quaternion.Angle(beforeCrossing, palm.rotation) - 20 * strength) < 1f,
                "partial strength reversed direction near 180 degrees");
            type.GetField("previousSnapshot", Instance).SetValue(hands, new EVAMirroringSnapshot(new EVAPoseFrame(), EVAMirroringRegionMask.AllTrue, 1, 0f, 0f));
            Quaternion lastValid = palm.rotation;
            for (int i = 0; i < 3; i++) Frame(null);
            Check(Quaternion.Angle(lastValid, palm.rotation) < .3f, "brief hand loss flickered");
            var collapsed = Pose(side, neutralBasis, 0);
            collapsed.landmarks[5] = collapsed.landmarks[17];
            Frame(collapsed);
            for (int i = 0; i < 30; i++) Frame(null);
            Check(Quaternion.Angle(neutral, palm.rotation) < .1f, "hand loss did not return to animation");
            Hold(45, 50);
            Check(Mathf.Abs(Quaternion.Angle(neutral, palm.rotation) - 45 * strength) < 1f,
                "confirmed hand did not return to its tracked orientation");
            Hold(0, 40);
            restore.Invoke(null, new[] {hand});
            var forearm = palm.parent;
            Quaternion originalForearm = forearm.rotation;
            var armTurn = Quaternion.AngleAxis(75, Vector3.forward);
            forearm.rotation = rig.transform.rotation * armTurn * Quaternion.Inverse(rig.transform.rotation) * forearm.rotation;
            var straight = Pose(side, armTurn * neutralBasis, 0);
            for (int i = 0; i < 50; i++) Frame(straight);
            Check(Quaternion.Angle(rig.transform.rotation * armTurn * Quaternion.Inverse(rig.transform.rotation) * neutral, palm.rotation) < 1f, "arm rotation bent a straight wrist");
            restore.Invoke(null, new[] {hand});
            forearm.rotation = originalForearm;
            hands.SetStrength(0);
            Hold(45, 30);
            Check(Quaternion.Angle(neutral, palm.rotation) < .1f, "0% did not restore the animated wrist");
            restore.Invoke(null, new[] {hand});
            Debug.Log($"[WristQA] {side} strength={strength} smoothing={smoothing} maxStep={peak:F2} degrees at 30 Hz");
        }
    }

    static EVAPoseHand Pose(string side, Quaternion palmBasis, float degrees)
    {
        var points = new EVAPoseLandmark[21];
        points[0] = new EVAPoseLandmark();
        for (int f = 0; f < 5; f++)
        for (int j = 0; j < 4; j++)
        {
            Vector3 p = palmBasis * Quaternion.AngleAxis(degrees, Vector3.forward) *
                new Vector3((2.5f-f) * .02f, 0, .045f+j*.022f);
            points[1 + 4*f + j] = new EVAPoseLandmark {x=p.x, y=-p.y, z=-p.z};
        }
        return new EVAPoseHand {side=side, landmarks=points};
    }

    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException(detail);
    }
}
