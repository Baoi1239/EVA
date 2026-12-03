using UnityEngine;
using UnityEngine.UI;

/// <summary>Orthographic comparison of incoming world landmarks and the animated rig.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class EVAPoseDiagram : MaskableGraphic
{
    private static readonly int[] PoseEdges = {
        0,1, 1,2, 2,3, 3,7, 0,4, 4,5, 5,6, 6,8, 9,10, 11,12, 11,13, 13,15,
        15,17, 15,19, 15,21, 17,19, 12,14, 14,16, 16,18, 16,20, 16,22, 18,20,
        11,23, 12,24, 23,24, 23,25, 25,27, 27,29, 27,31, 29,31,
        24,26, 26,28, 28,30, 28,32, 30,32
    };
    private static readonly string[] BoneNames = {
        "Pelvis","Spine","Spine1","Spine2","Neck","Head",
        "L Clavicle","L UpperArm","L Forearm","L Hand",
        "R Clavicle","R UpperArm","R Forearm","R Hand",
        "L Thigh","L Calf","L Foot","L Toe0","R Thigh","R Calf","R Foot","R Toe0"
    };
    private static readonly int[] RigEdges = {
        0,1, 1,2, 2,3, 3,4, 4,5, 3,6, 6,7, 7,8, 8,9, 3,10, 10,11, 11,12, 12,13,
        0,14, 14,15, 15,16, 16,17, 0,18, 18,19, 19,20, 20,21
    };
    private readonly Vector2[] positions = new Vector2[33];
    private readonly bool[] visible = new bool[33];
    private readonly Transform[] bones = new Transform[BoneNames.Length];
    private readonly Transform[,,] fingerBones = new Transform[2, 5, 3];
    private EVAPoseReceiver receiver;
    private EVAAnimationController animations;
    private Animator rig;
    private bool side;
    private Camera sceneCamera;
    private bool overlay;

    public void Configure(EVAPoseReceiver source, EVAAnimationController avatar)
    {
        receiver = source;
        animations = avatar;
        overlay = false;
        sceneCamera = null;
        raycastTarget = false;
    }

    public void SetSideView(bool value) { side = value; SetVerticesDirty(); }

    public void ConfigureOverlay(EVAAnimationController avatar, Camera camera)
    {
        Configure(null, avatar);
        overlay = true;
        sceneCamera = camera;
    }

    private void LateUpdate() => SetVerticesDirty();

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect area = rectTransform.rect;
        float scale = Mathf.Min(area.width * .24f, area.height * .46f);
        Vector2 origin = new Vector2(area.xMin + area.width * .25f, area.center.y);
        var points = receiver && receiver.HasFreshPose ? receiver.LatestFrame.landmarks : null;
        if (points != null)
        {
            for (int i = 0; i < points.Length; i++)
            {
                var p = points[i];
                visible[i] = p.visibility >= .5f && p.presence >= .5f;
                positions[i] = origin + scale * new Vector2(side ? -p.z : -p.x, -p.y);
            }
            Draw(mesh, PoseEdges, points.Length, new Color32(84,221,247,255));
            DrawInputHands(mesh, receiver.LatestFrame.hands, points, origin, scale);
        }

        Animator current = animations ? animations.CurrentAnimator : null;
        if (rig != current)
        {
            rig = current;
            System.Array.Clear(bones, 0, bones.Length);
            System.Array.Clear(fingerBones, 0, fingerBones.Length);
            Transform skeleton = rig ? rig.transform.Find("Bip01") : null;
            if (skeleton)
                foreach (var bone in skeleton.GetComponentsInChildren<Transform>(true))
                {
                    if (!bone.name.StartsWith("Bip01 ", System.StringComparison.Ordinal)) continue;
                    int index = System.Array.IndexOf(BoneNames, bone.name.Substring(6));
                    if (index >= 0) bones[index] = bone;
                    for (int sideIndex = 0; sideIndex < 2; sideIndex++)
                        for (int finger = 0; finger < 5; finger++)
                            for (int segment = 0; segment < 3; segment++)
                            {
                                string suffix = segment == 0 ? "" : segment.ToString();
                                if (bone.name == "Bip01 " + (sideIndex == 0 ? "L" : "R")
                                    + " Finger" + finger + suffix)
                                    fingerBones[sideIndex, finger, segment] = bone;
                            }
                }
        }
        if (!rig || !bones[0]) return;
        origin.x += area.width * .5f;
        for (int i = 0; i < bones.Length; i++)
        {
            visible[i] = bones[i] != null;
            if (!visible[i]) continue;
            visible[i] = ProjectBone(bones[i], origin, scale, out positions[i]);
        }
        Draw(mesh, RigEdges, bones.Length, new Color32(255,186,89,255));
        DrawRigFingers(mesh, origin, scale);
    }

    private bool ProjectBone(Transform bone, Vector2 origin, float scale, out Vector2 position)
    {
        position = default;
        if (overlay)
        {
            if (!sceneCamera) return false;
            Vector3 screen = sceneCamera.WorldToScreenPoint(bone.position);
            return screen.z >= sceneCamera.nearClipPlane && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, screen, null, out position);
        }
        Vector3 local = rig.transform.InverseTransformDirection(bone.position - bones[0].position);
        position = origin + scale * new Vector2(side ? local.z : -local.x, local.y);
        return true;
    }

    private void DrawInputHands(VertexHelper mesh, EVAPoseHand[] hands, EVAPoseLandmark[] pose,
        Vector2 origin, float scale)
    {
        if (hands == null) return;
        Color32 tint = new Color32(84,221,247,255);
        foreach (var hand in hands)
        {
            if (hand?.landmarks == null || hand.landmarks.Length != 21) continue;
            int wrist = hand.side == "left" ? 15 : 16;
            if (!visible[wrist]) continue;
            var source = hand.landmarks;
            Vector3 anchor = new Vector3(pose[wrist].x, pose[wrist].y, pose[wrist].z);
            Vector3 sourceWrist = new Vector3(source[0].x, source[0].y, source[0].z);
            Vector2[] projected = new Vector2[21];
            for (int i = 0; i < 21; i++)
            {
                Vector3 point = anchor + new Vector3(source[i].x, source[i].y, source[i].z) - sourceWrist;
                projected[i] = origin + scale * new Vector2(side ? -point.z : -point.x, -point.y);
            }
            for (int f = 0; f < 5; f++)
            {
                int start = f == 0 ? 1 : 5 + (f - 1) * 4;
                Line(mesh, projected[0], projected[start], tint);
                for (int j = 0; j < 3; j++) Line(mesh, projected[start+j], projected[start+j+1], tint);
            }
            for (int i = 0; i < 21; i++) Dot(mesh, projected[i]);
        }
    }

    private void DrawRigFingers(VertexHelper mesh, Vector2 origin, float scale)
    {
        Color32 tint = new Color32(255,186,89,255);
        for (int sideIndex = 0; sideIndex < 2; sideIndex++)
        {
            Transform palm = bones[sideIndex == 0 ? 9 : 13];
            if (!palm || !ProjectBone(palm, origin, scale, out var wrist)) continue;
            for (int f = 0; f < 5; f++)
            {
                Vector2 from = wrist;
                for (int j = 0; j < 3; j++)
                {
                    Transform bone = fingerBones[sideIndex,f,j];
                    if (!bone || !ProjectBone(bone, origin, scale, out var to)) break;
                    Line(mesh, from, to, tint);
                    Dot(mesh, to);
                    from = to;
                }
            }
        }
    }

    private static void Line(VertexHelper mesh, Vector2 start, Vector2 end, Color32 tint)
    {
        Vector2 normal = Vector2.Perpendicular(end - start).normalized * 1.25f;
        Quad(mesh,start-normal,start+normal,end+normal,end-normal,tint);
    }

    private static void Dot(VertexHelper mesh, Vector2 p) =>
        Quad(mesh,p+Vector2.left*3,p+Vector2.up*3,p+Vector2.right*3,p+Vector2.down*3,Color.white);

    private void Draw(VertexHelper mesh, int[] edges, int count, Color32 tint)
    {
        for (int i = 0; i < edges.Length; i += 2)
        {
            int a = edges[i], b = edges[i+1];
            if (!visible[a] || !visible[b]) continue;
            Vector2 start = positions[a], end = positions[b];
            Vector2 normal = Vector2.Perpendicular(end - start).normalized * 1.25f;
            Quad(mesh,start-normal,start+normal,end+normal,end-normal,tint);
        }
        for (int i = 0; i < count; i++)
        {
            if (!visible[i]) continue;
            Vector2 p = positions[i];
            Quad(mesh,p+Vector2.left*4,p+Vector2.up*4,p+Vector2.right*4,p+Vector2.down*4,Color.white);
        }
    }

    private static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 color)
    {
        int i = mesh.currentVertCount;
        mesh.AddVert(a, color, Vector2.zero); mesh.AddVert(b, color, Vector2.zero);
        mesh.AddVert(c, color, Vector2.zero); mesh.AddVert(d, color, Vector2.zero);
        mesh.AddTriangle(i,i+1,i+2); mesh.AddTriangle(i,i+2,i+3);
    }
}
