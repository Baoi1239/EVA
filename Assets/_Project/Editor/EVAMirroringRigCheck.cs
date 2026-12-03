using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

internal static class EVAMirroringRigCheck
{
    [MenuItem("EVA/Mirroring/Aktives Skelett prüfen")]
    private static void Run()
    {
        var body = Object.FindFirstObjectByType<EVAUpperBodyMirroring>();
        if (!body || !Application.isPlaying)
        {
            Debug.Log("[RigCheck] MirroringDemo im Play-Modus öffnen.");
            return;
        }
        var receiver = body.GetComponent<EVAPoseReceiver>();
        var animator = body.GetComponent<EVAAnimationController>().CurrentAnimator;
        var rig = typeof(EVAUpperBodyMirroring).GetField("rig",
            BindingFlags.NonPublic | BindingFlags.Instance).GetValue(body) as Animator;
        var skins = body.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s => s.enabled && s.sharedMesh).ToArray();
        var bones = skins.SelectMany(s => s.bones).ToHashSet();
        var skeleton = rig ? rig.transform.Find("Bip01") : null;
        var arms = skeleton ? skeleton.GetComponentsInChildren<Transform>().Where(t =>
            t.name.EndsWith(" UpperArm") || t.name.EndsWith(" Forearm") || t.name.EndsWith(" Hand")).ToArray() : new Transform[0];
        Debug.Log($"[RigCheck] Animator={animator}, gebunden={rig}, aktiv={body.isActiveAndEnabled}, " +
            $"Arm-/Handknochen im aktiven Mesh={arms.Count(bones.Contains)}/{arms.Length}, " +
            $"Quelle={receiver.LastStatus}, frisch={receiver.HasFreshPose}, Kalibrierung={body.CalibrationStatus}, " +
            $"Arm L/R={body.TracksLeftArm}/{body.TracksRightArm}, Stärke={body.Strength}, Zeitskala={Time.timeScale}", body);
    }

    [InitializeOnLoadMethod]
    private static void CheckRunningScene()
    {
        if (EditorApplication.isPlaying) EditorApplication.delayCall += Run;
    }
}
