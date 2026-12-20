using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LowerPlaybackCheck
{
    [Serializable] class Data { public EVAPoseFrame[] frames, angleFrames; }
    static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MirroringDemo.unity");
        var body=UnityEngine.Object.FindFirstObjectByType<EVAUpperBodyMirroring>();
        var rig=body.GetComponent<EVAAnimationController>().CurrentAnimator;
        var bones=rig.transform.Find("Bip01").GetComponentsInChildren<Transform>(true);
        Transform Bone(string name)=>bones.Single(x=>x.name=="Bip01 "+name);
        var left=Bone("L Foot"); var right=Bone("R Foot"); var pelvis=Bone("Pelvis"); var spine=Bone("Spine2");
        var clip=AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx").OfType<AnimationClip>().First(c=>!c.name.StartsWith("__"));
        var lower = body.GetComponent<EVALowerBodyMirroring>();
        void Call(string name, params object[] values)
        {
            if (name == "Bind") lower.Bind((Animator)values[0]);
            if (name == "RestoreAnimation") lower.Restore();
            if (name == "Tick") { Tick(body, (EVAPoseFrame)values[0]); return; }
            typeof(EVAUpperBodyMirroring).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(body, values);
        }
        var args=Environment.GetCommandLineArgs();
        int option=Array.IndexOf(args,"-lowerPoseFixtures");
        Check(option>=0 && option+1<args.Length,"Pass -lowerPoseFixtures with the exported playback JSON path");
        var data=JsonUtility.FromJson<Data>(File.ReadAllText(args[option+1]));
        var frames=data.frames;
        CheckPoseLoss(frames);
        long stamp=0;
        void Feed(int phase,int count,bool animate=false)
        {
            for(int i=0;i<count;i++){
                Call("RestoreAnimation"); stamp+=33;
                clip.SampleAnimation(rig.gameObject,animate ? (stamp%2000)/1000f : 0);
                Call("Tick",new EVAPoseFrame{sourceTimestampMs=stamp,landmarks=frames[phase].landmarks},.033f);
            }
        }
        Call("Bind",rig);
        clip.SampleAnimation(rig.gameObject, 0f);
        Vector3 idlePelvis = pelvis.position;
        Vector3 idleLeft = left.position;
        Vector3 idleRight = right.position;
        var sway = typeof(EVALowerBodyMirroring).GetMethod("ApplyIdleSway",
            BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (float time in new[] { 1.5f, 4.5f })
        {
            sway.Invoke(lower, new object[] { rig.transform, time, 1f });
            float lateral = Vector3.Dot(pelvis.position - idlePelvis, rig.transform.right);
            Check(Mathf.Abs(lateral - (time < 3f ? .015f : -.015f)) < .001f, "idle sway excursion");
            Check(Vector3.Distance(left.position, idleLeft) < .003f
                && Vector3.Distance(right.position, idleRight) < .003f, "idle feet drift");
            lower.Restore();
        }
        Check(Vector3.Distance(pelvis.position, idlePelvis) < .001f, "idle base pose restoration");
        Debug.Log("[LowerQA] PASS idle sway and planted feet");
        foreach(float strength in new[]{0f,.5f,1f}){
            Call("RestoreAnimation"); body.RequestCalibration(); body.SetStrength(strength);
            Feed(0,100);
            Vector3 l=left.position,r=right.position; float neutralY=pelvis.position.y;
            Quaternion baseSpine=spine.rotation, baseFoot=left.rotation;
            Feed(1,60);
            float drop=neutralY-pelvis.position.y;
            float footError=Mathf.Max(Mathf.Abs(left.position.y-l.y),Mathf.Abs(right.position.y-r.y));
            Check(strength==0 ? Mathf.Abs(drop)<.001 : drop>.035*strength,"squat "+drop);
            Check(footError<.02,"squat feet "+footError);
            Feed(2,60);
            float lift=left.position.y-l.y;
            Check(strength==0 ? Mathf.Abs(lift)<.001 : lift>.08*strength,"left lift "+lift);
            Vector3 planted=right.position; float drift=0;
            for(int i=0;i<62;i++){
                Feed(2,1,true);
                drift=Mathf.Max(drift,Vector3.ProjectOnPlane(right.position-planted,Vector3.up).magnitude);
            }
            if(strength==1) Check(drift<.02,"drift "+drift);
            Feed(3,60);
            if(strength>0) Check(right.position.y-r.y>.08*strength,"right lift");
            Feed(4,60); float turn=Quaternion.Angle(baseFoot,left.rotation);
            Feed(5,60); float roll=Quaternion.Angle(baseFoot,left.rotation);
            if(strength>0) Check(turn>5*strength && roll>5*strength,"foot motion");
            Feed(6,60); float yaw=Quaternion.Angle(baseSpine,spine.rotation);
            Check(Mathf.Abs(yaw-25*strength)<1,"spine yaw "+yaw);
            var legs=typeof(EVAUpperBodyMirroring).GetProperty("Legs",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(body);
            var side=legs.GetType().GetField("Left",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(legs);
            bool Flag(string field)=>(bool)side.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(side);
            Feed(0,60);
            for (int count=1; count<=3; count++)
            {
                Vector3 before=left.position;
                Feed(7,count);
                Check(!Flag("footTracked") && Flag("planted"),"brief toe loss");
                if (strength==1) Check(Vector3.Distance(before,left.position)<.002f,"planted foot moved");
                Feed(0,1);
            }
            var toe=frames[2].landmarks[32];
            float visibility=toe.visibility;
            toe.visibility=0;
            Feed(2,1);
            toe.visibility=visibility;
            Check(!Flag("planted") && Flag("tracked"),"lift during toe loss");
            Feed(0,60);
            Feed(7,6); Check(Flag("tracked") && !Flag("footTracked") && !Flag("planted"),"sustained toe loss");
            Feed(8,60); Check(!Flag("tracked") && !Flag("planted"),"leg loss");
            Feed(9,60); Check(Flag("tracked") && Flag("planted"),"recovery");
            Debug.Log($"[LowerQA] strength={strength} drop={drop:F4} lift={lift:F4} drift={drift:F5} squatFeet={footError:F4} chest={yaw:F2} footTurn={turn:F2} roll={roll:F2}");
        }
        Check(data.angleFrames?.Length == 3, "Export the three angleFrames with the lower-body fixtures");
        Call("RestoreAnimation");
        CheckAngles(body, clip, data.angleFrames);
    }

    private static void Tick(EVAUpperBodyMirroring body, EVAPoseFrame frame)
    {
        var snapshot = new EVAMirroringSnapshot(frame, EVAMirroringRegionMask.AllTrue, 1, frame.sourceTimestampMs * .001f, 0f);
        const BindingFlags members = BindingFlags.Instance | BindingFlags.NonPublic;
        var lower = body.GetComponent<EVALowerBodyMirroring>();
        object[] args = { snapshot, .033f };
        typeof(EVALowerBodyMirroring).GetMethod("Tick", members).Invoke(lower, args);
        typeof(EVAUpperBodyMirroring).GetMethod("Tick", members).Invoke(body, args);
    }

    private static void CheckAngles(EVAUpperBodyMirroring body, AnimationClip clip, EVAPoseFrame[] poses)
    {
        var controller = body.GetComponent<EVAAnimationController>();
        var appearance = body.GetComponent<EVAAppearanceController>();
        var canvas = new GameObject("QA canvas", typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var diagram = new GameObject("QA diagram", typeof(RectTransform)).AddComponent<EVAPoseDiagram>();
        diagram.transform.SetParent(canvas.transform, false);
        const BindingFlags members = BindingFlags.Instance | BindingFlags.NonPublic;
        var draw = typeof(EVAPoseDiagram).GetMethod("OnPopulateMesh", members, null,
            new[] {typeof(UnityEngine.UI.VertexHelper)}, null);
        var restore = body.GetType().GetMethod("RestoreAnimation", members);
        var lower = body.GetComponent<EVALowerBodyMirroring>();
        for (int model = 0; model < EVAAppearanceController.AppearanceNames.Length; model++)
        {
            appearance.SetAppearance(model);
            diagram.Configure(null, controller);
            var rig = controller.CurrentAnimator;
            lower.Bind(rig);
            body.GetType().GetMethod("Bind", members).Invoke(body, new object[] { rig });
            using (var mesh = new UnityEngine.UI.VertexHelper()) draw.Invoke(diagram, new object[] { mesh });
            var drawn = (Transform[])typeof(EVAPoseDiagram).GetField("bones", members).GetValue(diagram);
            // Read the active skin independently from the diagram and retargeter's name lookups.
            var skin = rig.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => r.enabled && r.sharedMesh)
                .SelectMany(r => r.bones).Where(b => b).Distinct().ToArray();
            Transform Bone(string name) => skin.Single(b => b.name == "Bip01 " + name);
            foreach (var bone in drawn)
                Check(bone && skin.Any(b => b == bone || b.IsChildOf(bone)), $"diagram/skin mismatch: {model} {bone}");
            var joints = new[] {
                new[] {Bone("L UpperArm"), Bone("L Forearm"), Bone("L Hand")},
                new[] {Bone("R UpperArm"), Bone("R Forearm"), Bone("R Hand")},
                new[] {Bone("L Thigh"), Bone("L Calf"), Bone("L Foot")},
                new[] {Bone("R Thigh"), Bone("R Calf"), Bone("R Foot")}
            };
            static float Bend(Transform[] j) => Vector3.Angle(j[1].position-j[0].position, j[2].position-j[1].position);
            int[] mirroredStart = {12, 11, 24, 23};
            float worst = 0, drift = 0;
            foreach (float phase in new[] {0f, .43f})
            foreach (var pose in poses)
            {
                var previous = new float[4];
                var halfway = new float[4];
                foreach (float strength in new[] {0f, .5f, 1f})
                {
                    lower.Restore(); restore.Invoke(body, null);
                    body.RequestCalibration();
                    body.SetStrength(strength);
                    Vector3[] feet = new Vector3[2];
                    float[] animated = null;
                    // The second idle phase also tests changing posture after calibration.
                    const int lastFrame = 195;
                    for (int frame = 0; frame <= lastFrame; frame++)
                    {
                        lower.Restore(); restore.Invoke(body, null);
                        clip.SampleAnimation(rig.gameObject, (phase * clip.length + frame / 30f) % clip.length);
                        if (frame == lastFrame) animated = joints.Select(Bend).ToArray();
                        var observation = phase > 0 && frame < 80 ? poses[0] : pose;
                        // Tick recognizes new observations by frame identity, as in the actual receiver.
                        Tick(body, new EVAPoseFrame {
                            landmarks = observation.landmarks, sourceTimestampMs = 1000 + frame * 33 });
                        if (strength != 1 || frame < lastFrame - 62) continue;
                        for (int side = 0; side < 2; side++)
                        {
                            Vector3 foot = joints[side+2][2].position;
                            if (frame == lastFrame - 62) feet[side] = foot;
                            drift = Mathf.Max(drift, Vector3.ProjectOnPlane(foot-feet[side], Vector3.up).magnitude);
                        }
                    }
                    for (int j = 0; j < joints.Length; j++)
                    {
                        float measured = Bend(joints[j]);
                        Vector3 Point(int i) {
                            var p = pose.landmarks[i];
                            return new Vector3(p.x, p.y, p.z);
                        }
                        int start = mirroredStart[j];
                        float expected = Vector3.Angle(Point(start+2)-Point(start), Point(start+4)-Point(start+2));
                        if (strength == 0) {
                            Check(Mathf.Abs(measured-animated[j]) < .1f, "0% changed animated joint");
                            previous[j] = measured;
                        }
                        else if (strength == .5f) halfway[j] = measured;
                        else {
                            float error = Mathf.Abs(measured-expected);
                            worst = Mathf.Max(worst, error);
                            string id = $"{rig.name}, {joints[j][1].name}, idle={phase}, input={expected:F2}, base={previous[j]:F2}, half={halfway[j]:F2}, full={measured:F2}";
                            Check(error <= 5, "joint angle: " + id);
                            Check(halfway[j] >= Mathf.Min(previous[j], measured)-.5f &&
                                  halfway[j] <= Mathf.Max(previous[j], measured)+.5f, "strength blend: " + id);
                        }
                    }
                }
            }
            Check(drift <= .02f, $"standing foot drift: {rig.name} {drift}");
            var camera = Camera.main;
            Check(camera, "Missing demo camera");
            diagram.ConfigureOverlay(controller, camera);
            Canvas.ForceUpdateCanvases();
            using (var mesh = new UnityEngine.UI.VertexHelper()) draw.Invoke(diagram, new object[] { mesh });
            var positions = (Vector2[])typeof(EVAPoseDiagram).GetField("positions", members).GetValue(diagram);
            foreach (var joint in joints.SelectMany(chain => chain))
            {
                int index = Array.IndexOf(drawn, joint);
                Check(index >= 0, $"Skin joint missing from overlay: {joint.name}");
                var screen = RectTransformUtility.WorldToScreenPoint(null, diagram.rectTransform.TransformPoint(positions[index]));
                Check(Vector2.Distance(screen, camera.WorldToScreenPoint(joint.position)) < 1f,
                    $"Projected skin joint differs by at least one pixel: {joint.name}");
            }
            // The camera wrist is above the midpoint of the ears, inside the inner contact radius.
            var contactPose = JsonUtility.FromJson<EVAPoseFrame>(JsonUtility.ToJson(poses[0]));
            var wrist = contactPose.landmarks[16];
            wrist.x = 0f;
            wrist.y = -.80f;
            wrist.z = 0f;
            contactPose.landmarks[14].x = -.34f;
            contactPose.landmarks[14].y = -.65f;
            float contactError = 0f;
            var avatarHead = Bone("Head");
            for (int sample = 0; sample < 60; sample++)
            {
                lower.Restore();
                restore.Invoke(body, null);
                clip.SampleAnimation(rig.gameObject, sample / 30f % clip.length);
                Tick(body, new EVAPoseFrame { landmarks = contactPose.landmarks, sourceTimestampMs = 8000 + sample * 33 });
                if (sample < 30) continue;
                Vector3 center = avatarHead.position + avatarHead.up * .055f;
                float radiusError = Mathf.Abs(Vector3.Distance(center, joints[0][2].position) - .105f);
                contactError = Mathf.Max(contactError, radiusError);
            }
            Check(contactError < .005f, $"head contact {model}: {contactError:F4} m");
            Debug.Log($"[ContactQA] {EVAAppearanceController.AppearanceNames[model]} radiusError={contactError:F5} m");
            Debug.Log($"[AngleQA] {EVAAppearanceController.AppearanceNames[model]} maxError={worst:F3} deg, maxDrift={drift:F5} m");
            lower.Restore(); restore.Invoke(body, null);
        }
        UnityEngine.Object.DestroyImmediate(canvas.gameObject);
    }

    // Exercise the same arrival clock and confirmation logic used by the WebSocket receiver.
    private static void CheckPoseLoss(EVAPoseFrame[] frames)
    {
        var type = typeof(EVAPoseReceiver).Assembly.GetType("EVAPoseContinuity", true);
        var gate = Activator.CreateInstance(type, true);
        object Call(string method, params object[] args) =>
            type.GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(gate, args);
        bool Offer(int phase, int ms) => (bool)Call("Offer", new EVAPoseFrame {
            sourceTimestampMs = ms, landmarks = frames[phase].landmarks }, ms / 1000f);
        bool Fresh(int ms) => (bool)Call("Fresh", ms/1000f);
        Check(!Offer(0,0) && !Offer(0,50) && Offer(0,100), "start confirmation");
        for (int missing=1; missing<=3; missing++)
        {
            int now=200+100*(missing-1);
            for(int j=0;j<missing;j++) Call("Miss");
            Check(Fresh(now) && Offer(0,now),"short dropout");
        }
        Call("Miss");
        Check(Offer(2,430),"isolated knee jump blocked torso");
        var accepted = (EVAPoseFrame)type.GetProperty("Accepted", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(gate);
        var mask = (EVAMirroringRegionMask)typeof(EVAPoseFrame).GetProperty("EffectiveRegions", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(accepted);
        Check(mask.torso && mask.leftLeg && !mask.rightLeg, "isolated knee jump mask");
        for(int i=0;i<8;i++) Call("Miss");
        Check(Fresh(579) && !Fresh(581),"invalid frames extended hold");
        Check(!Offer(2,900) && !Offer(2,930),"unstable reacquisition");
        Call("Miss");
        Check(!Offer(2,970) && !Offer(2,1020) && Offer(2,1070),"stable return");
        Check(!Fresh(1221),"silent stream");
        foreach (int interval in new[] { 160, 200 })
        {
            Call("Clear");
            Check(!Offer(0, 0) && !Offer(0, interval) && Offer(0, 2 * interval), "slow start");
            for (int i = 3; i < 25; ++i)
            {
                Check(!Fresh((i - 1) * interval + 155), "slow stream must still fade");
                Check(Offer(0, i * interval), "stable slow stream restarted");
            }
        }
        Call("Clear");
        Check(!Offer(0, 0) && !Offer(0, 260) && !Offer(0, 520), "long gaps confirmed");
        Debug.Log("[LowerQA] PASS pose hold, silence, jump and recovery");
    }
}
