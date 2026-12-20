using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Batch Play Mode acceptance check against test_pose_service.py --unity-fixture.</summary>
public static class MirroringPlayCheck
{
    private const string Session = "EVA.MirroringPlayCheck";
    private static double deadline;
    private static EVAPoseReceiver receiver;
    private static EVAUpperBodyMirroring body;
    private static EVALowerBodyMirroring legs;
    private static EVAHandMirroring hands;
    private static bool retried, before, calibrated, partial, reset, gap;
    private static long firstStamp;

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode required");
        string[] args = Environment.GetCommandLineArgs();
        int option = Array.IndexOf(args, "-poseTestPort");
        if (option < 0 || option + 1 >= args.Length || !int.TryParse(args[option + 1], out int port)
            || port < 1024 || port > 65535 || port == 8766)
            throw new ArgumentException("Supply the isolated fixture port with -poseTestPort");
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MirroringDemo.unity");
        var settings = new SerializedObject(UnityEngine.Object.FindFirstObjectByType<EVAPoseReceiver>());
        settings.FindProperty("serviceUrl").stringValue = $"ws://127.0.0.1:{port}";
        settings.ApplyModifiedPropertiesWithoutUndo(); // temporary play scene only
        SessionState.SetInt(Session, port);
        Resume();
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Resume()
    {
        if (SessionState.GetInt(Session, 0) == 0) return;
        deadline = EditorApplication.timeSinceStartup + 45;
        EditorApplication.update -= Check;
        EditorApplication.update += Check;
    }

    private static void Finish(bool ok, string detail)
    {
        EditorApplication.update -= Check;
        SessionState.EraseInt(Session);
        if (ok) Debug.Log("[MirroringPlay] PASS " + detail);
        else Debug.LogError("[MirroringPlay] FAIL " + detail);
        EditorApplication.Exit(ok ? 0 : 1);
    }

    private static void Check()
    {
        if (EditorApplication.timeSinceStartup > deadline)
        {
            Finish(false, $"timeout: {receiver?.LastStatus}, before={before}, calibrated={calibrated}, " +
                $"partial={partial}, reset={reset}, gap={gap}, status={body?.CalibrationStatus}");
            return;
        }
        if (!EditorApplication.isPlaying || Time.frameCount < 2) return;
        if (!receiver)
        {
            receiver = UnityEngine.Object.FindFirstObjectByType<EVAPoseReceiver>();
            if (!receiver) return;
            body = receiver.GetComponent<EVAUpperBodyMirroring>();
            legs = receiver.GetComponent<EVALowerBodyMirroring>();
            hands = receiver.GetComponent<EVAHandMirroring>();
            Application.targetFrameRate = 60;
        }
        if (receiver.RetryRequired)
        {
            if (retried) { Finish(false, receiver.LastStatus); return; }
            if (receiver.IsConnected) return;
            var button = GameObject.Find("Calibration Button");
            if (!button) { Finish(false, "retry button missing"); return; }
            button.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            retried = true;
            return;
        }
        if (!receiver.HasFreshPose)
        {
            if (before && !calibrated) gap = true;
            return;
        }
        var snapshot = receiver.LatestSnapshot;
        var frame = snapshot.Frame;
        bool handActive = hands.TracksLeftHand || hands.TracksRightHand;
        if (frame.selectionId == "A")
        {
            if (firstStamp == 0) firstStamp = frame.sourceTimestampMs;
            if (frame.sourceTimestampMs - firstStamp < 800)
            {
                if (body.IsCalibrated || handActive) { Finish(false, "early hand movement"); return; }
                before = frame.hands?.Length == 2;
            }
            if (body.IsCalibrated && legs.Ready && hands.TracksLeftHand && hands.TracksRightHand)
                calibrated = true;
            if (!snapshot.ValidRegions.torso && !body.TracksTorso && body.TracksLeftArm
                && body.TracksRightArm && body.TracksHead && legs.Ready && handActive
                && snapshot.TryGetPoint(24, true, .5f, out _)
                && !snapshot.TryGetPoint(23, true, .5f, out _))
                partial = true;
        }
        else if (frame.selectionId == "B")
        {
            if (!body.IsCalibrated && !legs.Ready && !handActive) reset = true;
            if (retried && before && calibrated && partial && reset && gap
                && body.IsCalibrated && legs.Ready && handActive)
                Finish(true, "bounded retry, manual restart, 5 Hz, hand gating, partial torso, selection change");
        }
    }
}
