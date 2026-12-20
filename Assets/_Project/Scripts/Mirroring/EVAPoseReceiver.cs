using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using NativeWebSocket;
using UnityEngine;

[Serializable]
public sealed class EVAPoseLandmark
{
    public float x, y, z, visibility, presence;
}

[Serializable]
public sealed class EVAPoseRegions
{
    public bool torso;
    public bool head;
    public bool leftArm;
    public bool rightArm;
    public bool leftLeg;
    public bool rightLeg;
}

[Serializable]
public sealed class EVAPoseFrame
{
    public string selectionId;
    public string type;
    public int schemaVersion;
    public string coordinateSpace;
    public long sequence;
    public long sourceTimestampMs;
    public long captureTimestampMs;
    public long poseDoneTimestampMs;
    public long sendTimestampMs;
    public bool valid;
    public EVAPoseRegions regions;
    internal EVAMirroringRegionMask EffectiveRegions { get; set; } = EVAMirroringRegionMask.AllTrue;
    public EVAPoseLandmark[] landmarks;
    public EVAPoseHand[] hands;
}

[Serializable]
public sealed class EVAPoseHand
{
    public string side;
    public EVAPoseLandmark[] landmarks;
}

/// <summary>Receives the latest webcam pose without depending on EVA's speech backend.</summary>
[DisallowMultipleComponent]
public sealed class EVAPoseReceiver : MonoBehaviour
{
    [Serializable]
    private sealed class ServiceMessage
    {
        public string type;
        public string state;
        public string code;
        public string message;
    }

    [SerializeField] private string serviceUrl = "ws://127.0.0.1:8766";
    [SerializeField, Range(0, 10)] private int cameraIndex;
    [SerializeField, Min(0.1f)] private float reconnectSeconds = 2f;

    private WebSocket socket;
    private bool connecting;
    private int sourceFailures;
    private float firstPoseAt = -1f;
    private const int MaxRetries = 3;
    public bool RetryRequired { get; private set; }
    private float nextConnectAt;
    private long lastSequence = -1;
    private readonly EVAPoseContinuity continuity = new EVAPoseContinuity();

    private string lastStatus = "Disconnected";

    public string LastStatus
    {
        get => lastStatus == "Tracking" && !HasFreshPose ? "Keine neuen Pose-Daten" : lastStatus;
        private set => lastStatus = value;
    }

    public bool IsConnected => socket != null && socket.State == WebSocketState.Open;
    public EVAPoseFrame LatestFrame => continuity.Accepted;
    public EVAMirroringSnapshot LatestSnapshot { get; private set; }
    public float LastPipelineLatencyMs => LatestSnapshot?.PipelineLatencyMs ?? 0f;
    public bool HasFreshPose => continuity.Fresh(Time.realtimeSinceStartup);
    internal int TrackingGeneration => continuity.Generation;

    private void OnEnable()
    {
        Application.runInBackground = true;
        RetrySource();
    }

    public void RetrySource()
    {
        RetryRequired = false;
        sourceFailures = 0;
        nextConnectAt = 0f;
    }

    private void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        socket?.DispatchMessageQueue();
#endif
        if (!RetryRequired && !connecting && !IsConnected && Time.realtimeSinceStartup >= nextConnectAt)
            _ = ConnectAsync();
    }

    private WebSocket LocalSocket()
    {
        if (!Uri.TryCreate(serviceUrl, UriKind.Absolute, out var uri)
            || uri.Scheme != "ws" || uri.Host != "127.0.0.1" || uri.UserInfo.Length != 0
            || uri.PathAndQuery != "/" || uri.Fragment.Length != 0)
            throw new InvalidOperationException("Lokale Pose-Adresse erforderlich");
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EVA", "Mirroring", $"pose-{uri.Port}.token");
        string key = File.ReadAllText(path).Trim();
        if (key.Length != 43 || !System.Text.RegularExpressions.Regex.IsMatch(key, @"^[A-Za-z0-9_-]+$"))
            throw new InvalidDataException("Ungültiger Sitzungsschlüssel");
        return new WebSocket(uri.AbsoluteUri, new Dictionary<string, string> { ["Authorization"] = "Bearer " + key });
    }

    private async Task ConnectAsync()
    {
        nextConnectAt = Time.realtimeSinceStartup + reconnectSeconds;
        WebSocket candidate;
        try { candidate = LocalSocket(); }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException
                                      || error is InvalidOperationException || error is InvalidDataException)
        {
            LastStatus = "Lokalen Pose-Dienst starten oder Sitzung prüfen";
            return;
        }
        connecting = true;
        socket = candidate;
        candidate.OnOpen += () =>
        {
            if (socket != candidate || !isActiveAndEnabled) return;
            lastSequence = -1;
            firstPoseAt = -1f;
            continuity.Miss();
            LastStatus = "Connected; starting camera";
            _ = SendStartAsync(candidate);
        };
        candidate.OnMessage += bytes =>
        {
            if (socket == candidate && isActiveAndEnabled) Receive(bytes);
        };
        candidate.OnError += error =>
        {
            if (socket == candidate && !RetryRequired) LastStatus = "WebSocket error: " + error;
        };
        candidate.OnClose += code =>
        {
            if (socket != candidate) return;
            continuity.Miss();
            if (!RetryRequired) LastStatus = "Disconnected: " + code;
            nextConnectAt = Time.realtimeSinceStartup + reconnectSeconds;
        };
        try { await candidate.Connect(); }
        catch (Exception error)
        {
            if (socket == candidate) LastStatus = "Connection failed: " + error.Message;
        }
        finally
        {
            connecting = false;
            nextConnectAt = Time.realtimeSinceStartup + reconnectSeconds;
        }
    }

    private async Task SendStartAsync(WebSocket candidate)
    {
        try
        {
            await candidate.SendText("{\"type\":\"start\",\"cameraIndex\":" + cameraIndex + "}");
        }
        catch (Exception error)
        {
            if (socket == candidate) LastStatus = "Camera start failed: " + error.Message;
        }
    }

    private string selectionId;

    private void Receive(byte[] bytes)
    {
        string json = Encoding.UTF8.GetString(bytes);
        EVAPoseFrame frame;
        try { frame = JsonUtility.FromJson<EVAPoseFrame>(json); }
        catch (Exception error) { LastStatus = "Invalid pose JSON: " + error.Message; return; }
        if (frame == null) return;

        if (frame.type == "status" || frame.type == "error")
        {
            var serviceMessage = JsonUtility.FromJson<ServiceMessage>(json);
            LastStatus = !string.IsNullOrEmpty(serviceMessage?.message)
                ? serviceMessage.message : serviceMessage?.state ?? frame.type;
            if (serviceMessage?.state == "idle")
            {
                continuity.Clear();
                LatestSnapshot = null;
            }
            else if (frame.type == "error")
            {
                continuity.Miss();
                if (serviceMessage?.code == "source_failed")
                    RetryRequired = ++sourceFailures > MaxRetries;
                else if (serviceMessage?.code == "record_failed" || serviceMessage?.code == "replay_failed")
                    RetryRequired = true;
            }
            return;
        }

        if (frame.type != "pose" || frame.schemaVersion != 1
            || frame.coordinateSpace != "mediapipe_world_m" || frame.sequence <= lastSequence)
            return;

        lastSequence = frame.sequence;
        // Even an empty frame means the camera is delivering images. Avoid a
        // retry loop if the source keeps failing immediately after opening.
        if (firstPoseAt < 0f) firstPoseAt = Time.realtimeSinceStartup;
        if (Time.realtimeSinceStartup - firstPoseAt >= 5f) sourceFailures = 0;
        if (!string.IsNullOrEmpty(frame.selectionId) && frame.selectionId != selectionId)
        {
            if (selectionId != null || LatestSnapshot != null)
            {
                continuity.Clear();
                LatestSnapshot = null;
            }
            selectionId = frame.selectionId;
        }

        if (!frame.valid || frame.landmarks == null || frame.landmarks.Length != 33
            || !AreFinite(frame.landmarks))
        {
            continuity.Miss();
            LastStatus = "Keine zuverlässige Pose";
            return;
        }

        if (frame.regions != null && !frame.regions.torso && !frame.regions.head
            && !frame.regions.leftArm && !frame.regions.rightArm && !frame.regions.leftLeg && !frame.regions.rightLeg
            && !System.Text.RegularExpressions.Regex.IsMatch(json, "\"regions\"\\s*:\\s*\\{\\s*\""))
            frame.regions = null;
        frame.hands = SanitizeHands(frame.hands);

        float now = Time.realtimeSinceStartup;
        if (continuity.Offer(frame, now))
        {
            long captureMs = frame.captureTimestampMs > 0 ? frame.captureTimestampMs : frame.sourceTimestampMs;
            long sendMs = frame.sendTimestampMs > 0 ? frame.sendTimestampMs : frame.poseDoneTimestampMs;
            float latencyMs = captureMs > 0 && sendMs >= captureMs ? (sendMs - captureMs) : 0f;
            LatestSnapshot = new EVAMirroringSnapshot(
                frame,
                frame.EffectiveRegions,
                continuity.Generation,
                now,
                latencyMs);
            LastStatus = "Tracking";
        }
        else
        {
            LastStatus = "Pose wird bestätigt";
        }
    }

    private static EVAPoseHand[] SanitizeHands(EVAPoseHand[] rawHands)
    {
        if (rawHands == null || rawHands.Length == 0) return null;
        List<EVAPoseHand> validHands = null;
        bool left = false, right = false;
        foreach (var hand in rawHands)
        {
            if (hand == null || hand.landmarks == null || hand.landmarks.Length != 21
                || !AreFinite(hand.landmarks)
                || (hand.side != "left" && hand.side != "right")
                || (hand.side == "left" ? left : right))
            {
                continue;
            }
            if (hand.side == "left") left = true; else right = true;
            validHands ??= new List<EVAPoseHand>(2);
            validHands.Add(hand);
        }
        return validHands?.ToArray();
    }

    private static bool AreFinite(EVAPoseLandmark[] landmarks)
    {
        foreach (var point in landmarks)
        {
            if (point == null || float.IsNaN(point.x) || float.IsInfinity(point.x)
                || float.IsNaN(point.y) || float.IsInfinity(point.y)
                || float.IsNaN(point.z) || float.IsInfinity(point.z)
                || float.IsNaN(point.visibility) || float.IsInfinity(point.visibility)
                || float.IsNaN(point.presence) || float.IsInfinity(point.presence)) return false;
        }
        return true;
    }

    private void OnDisable()
    {
        continuity.Clear();
        LatestSnapshot = null;
        var oldSocket = socket;
        socket = null;
        oldSocket?.CancelConnection();
        if (oldSocket != null) _ = CloseSafelyAsync(oldSocket);
    }

    private static async Task CloseSafelyAsync(WebSocket oldSocket)
    {
        try { await oldSocket.Close(); }
        catch (Exception) { /* A stopped editor may already have closed the socket. */ }
    }
}
