# EVA · Abhängigkeitsindex

[Aufgaben und Tests](CODEBASE.md) · [Graph](codebase.html) · Erstellt mit tools/codebase.py

189 Dateien, davon 61 Quell- und Skriptdateien. 302 gerichtete Verweise. Pro Dateipaar steht die erste Fundstelle in der verweisenden Datei. Bei Aufrufen über Dienste zeigt der Pfeil vom Client zum Dienst. Unity-GUIDs belegen eine gespeicherte Referenz, auch bei deaktivierten Komponenten.

Stand · 266d53b5ea43


## Audio · Code

### [Assets/_Project/Scripts/Audio/MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs)

Mikrofon, Push-to-talk, PCM-Upload und Abbrechen

- Quellstand · 7e343fd8034a
- Symbole · [MicrophoneCapture](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L9), [Awake](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L109), [OnEnable](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L118), [PrepareMicrophone](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L124), [OpenMicrophone](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L158), [ReleaseMicrophone](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L183), [Update](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L194), [IsKeyboardPushToTalkHeld](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L244), [IsControllerPushToTalkHeld](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L254), [BeginRecording](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L272), [EndRecordingAndSend](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L340), [StreamRecordingAsync](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L382), [SendRecordingStartAsync](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L405), [GetRecordedFrames](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L416), [CaptureMicrophoneFrames](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L425), [SendFramesAsync](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L447), [EnsureConnected](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L461), [SendRecordingCancellationAsync](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L467), [SendResponseCancellation](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L477), [ResolveRecordingVoiceProfile](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L501), [ResolveVoiceSource](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L508), [ConvertToMonoPcm16](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L527), [SetInteractionEnabled](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L562), [CancelActiveRecording](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L572), [OnDisable](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L593)
- Verweist auf [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Typ · EVAAppearanceController, Z. 19), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Typ · StreamingAudioPlayer, Z. 16), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 74), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 120), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 13)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L29), [EVA.prefab](Assets/_Project/Prefabs/EVA.prefab#L76), [Main.unity](Assets/_Project/Scenes/Main.unity#L986), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L53), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs#L39), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L41), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs#L352), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs#L19)

### [Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs)

Audiopuffer, Samplerate und Wiedergabe der Antwort

- Quellstand · ff5e46175c3d
- Symbole · [StreamingAudioPlayer](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L8), [Awake](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L80), [OnEnable](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L89), [OnDisable](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L107), [Update](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L121), [HandleTextMessage](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L159), [InterruptPlayback](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L217), [BeginStream](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L237), [HandleAudioStart](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L247), [EnsureAudioFormat](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L317), [HandleBinaryMessage](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L358), [CreateStreamingClip](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L460), [ConvertPcm16ToFloat](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L489), [StartBufferedPlayback](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L516), [CompletePlayback](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L540), [HandleAudioRead](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L562), [HandleAudioSetPosition](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L638), [GetQueuedSampleValueCount](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L642), [GetBufferedSeconds](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L648), [ResetStream](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L663), [DestroyStreamingClip](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L694)
- Verweist auf [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 12)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L30), [Main.unity](Assets/_Project/Scenes/Main.unity#L1036), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L31), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L16), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L42), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs#L22)

## Avatar · Code

### [Assets/_Project/Scripts/Animation/EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs)

Aktiver Animator, Animationsstil und Zustandsübergänge

- Quellstand · e6c6cf8ee783
- Symbole · [EVAAnimationStyle](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L3), [EVAAnimationController](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L10), [SetStyle](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L60), [SetAnimator](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L69), [Awake](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L96), [OnEnable](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L109), [Start](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L117), [OnValidate](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L130), [Update](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L151), [OnDisable](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L162), [HandleStateChanged](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L170), [ApplyAnimationStyle](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L178), [GetSelectedController](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L230), [PlayState](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L248), [GetStateHash](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L286)
- Verweist auf [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs) (Typ · EVAStateController, Z. 29)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L36), [EVAMirroringRigCheck.cs](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L18), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L17), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L16), [Main.unity](Assets/_Project/Scenes/Main.unity#L817), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L756), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L24), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L20), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L34), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L47), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L221), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L159), [EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L29), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L12)

### [Assets/_Project/Scripts/Animation/EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs)

Modellwechsel und Bindung von Animator und Gesicht

- Quellstand · 8e72569cfc85
- Symbole · [EVAAppearanceController](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L7), [Configure](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L38), [SetAppearance](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L53), [RepairMissingModelReferences](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L61), [OnEnable](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L95), [OnValidate](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L96), [Update](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L98), [ApplyAppearance](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L104)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 24), [EVABlinkController.cs](Assets/_Project/Scripts/Animation/EVABlinkController.cs) (Typ · EVABlinkController, Z. 26), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs) (Typ · EVAVisemeController, Z. 25)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L35), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L131), [Main.unity](Assets/_Project/Scenes/Main.unity#L779), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L718), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L21), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L19), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L32)

### [Assets/_Project/Scripts/Animation/EVABlinkController.cs](Assets/_Project/Scripts/Animation/EVABlinkController.cs)

Lidschlag und Blendshapes

- Quellstand · 612e1749e2e3
- Symbole · [EVABlinkController](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L5), [SetFaceRenderer](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L56), [Awake](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L80), [OnEnable](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L90), [LateUpdate](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L96), [OnDisable](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L165), [OnValidate](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L173), [ResolveBlendShapes](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L181), [FindFaceRenderer](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L225), [RendererContainsBlinkShapes](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L256), [FindBlendShapeIndex](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L275), [StartPhase](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L312), [SmoothProgress](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L318), [ScheduleNextBlink](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L327), [ApplyBlinkWeight](Assets/_Project/Scripts/Animation/EVABlinkController.cs#L345)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L1297), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L1277), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L26)

### [Assets/_Project/Scripts/Animation/EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs)

Blickrichtung und Körperdrehung zum Nutzer

- Quellstand · 3c9a14975f26
- Symbole · [EVAGazeController](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L4), [Awake](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L34), [Update](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L41), [BeginFrame](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L48), [TickBody](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L54), [BeginTurn](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L86), [LateUpdate](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L100), [TickGaze](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L102), [RefreshRig](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L132), [RestoreAnimatedPose](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L169), [OnDisable](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L177)
- Verweist auf [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset) (Resources.Load, Z. 38), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 20), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Typ · EVAAppearanceController, Z. 21), [EVARocketboxHeadAxes.cs](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs) (Typ · EVARocketboxHeadAxes, Z. 158), [EVATurnAnimationLibrary.cs](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs) (Typ · EVATurnAnimationLibrary, Z. 22)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L45), [Main.unity](Assets/_Project/Scenes/Main.unity#L878), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L817)

### [Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs)

Lokale Vorwärts- und Hochachse des Kopfes

- Quellstand · 30ed1ee75a3e
- Symbole · [EVARocketboxHeadAxes](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs#L4)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L559), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L531), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L158)

### [Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs)

Verweise auf Drehclips für die Avatarvarianten

- Quellstand · dd115758e324
- Symbole · [EVATurnAnimationLibrary](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs#L3), [GetClip](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs#L8), [StateName](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs#L11)
- Referenziert von [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset#L12), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L22)

### [Assets/_Project/Scripts/Animation/EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs)

Zeitliche Zuordnung von Visemen zur Sprachausgabe

- Quellstand · b04890cad570
- Symbole · [EVAVisemeController](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L5), [SetFaceRenderer](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L64), [Awake](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L119), [OnEnable](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L141), [Update](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L174), [OnDisable](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L219), [ResolveBlendShapes](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L240), [FindFaceRenderer](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L306), [RendererContainsAllVisemes](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L337), [FindBlendShapeIndex](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L362), [HandleTextMessage](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L404), [AppendVisemeCues](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L448), [GetVisemeNumber](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L524), [HandlePlaybackStarted](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L547), [HandlePlaybackStopped](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L554), [UpdateBlendShapeWeights](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L559), [StopAndReset](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L593), [ResetBlendShapeWeights](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L606)
- Verweist auf [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Typ · StreamingAudioPlayer, Z. 31), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 28)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L31), [Main.unity](Assets/_Project/Scenes/Main.unity#L1317), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L1297), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs#L25)

## Gespräch & UI · Code

### [Assets/_Project/Scripts/EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs)

Steuerungsmodus und Abmessungen der VR-Panels

- Quellstand · 205c57c5d4f1
- Symbole · [EVAControlMode](Assets/_Project/Scripts/EVAControlSettings.cs#L3), [EVAControlSettings](Assets/_Project/Scripts/EVAControlSettings.cs#L6), [ResetCache](Assets/_Project/Scripts/EVAControlSettings.cs#L37)
- Verweist auf [EVAControlSettings.asset](Assets/_Project/Resources/EVAControlSettings.asset) (Resources.Load, Z. 24)
- Referenziert von [EVAControlSetup.cs](Assets/Editor/EVAControlSetup.cs#L13), [EVAControlSettings.asset](Assets/_Project/Resources/EVAControlSettings.asset#L12), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L761), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs#L23), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L180), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L73), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L21), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L40)

### [Assets/_Project/Scripts/EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs)

Gesprächsfenster, Sitzungen, Teiltexte und Antwortanzeige

- Quellstand · c5d1b5236fc0
- Symbole · [EVAConversationDisplay](Assets/_Project/Scripts/EVAConversationDisplay.cs#L9), [EnsureInstanceExists](Assets/_Project/Scripts/EVAConversationDisplay.cs#L29), [Awake](Assets/_Project/Scripts/EVAConversationDisplay.cs#L130), [OnEnable](Assets/_Project/Scripts/EVAConversationDisplay.cs#L149), [Update](Assets/_Project/Scripts/EVAConversationDisplay.cs#L154), [OnDisable](Assets/_Project/Scripts/EVAConversationDisplay.cs#L175), [OnDestroy](Assets/_Project/Scripts/EVAConversationDisplay.cs#L180), [SubscribeToEvents](Assets/_Project/Scripts/EVAConversationDisplay.cs#L191), [UnsubscribeFromEvents](Assets/_Project/Scripts/EVAConversationDisplay.cs#L224), [HandleListeningStarted](Assets/_Project/Scripts/EVAConversationDisplay.cs#L251), [HandleProcessingStarted](Assets/_Project/Scripts/EVAConversationDisplay.cs#L258), [HandleInteractionFailed](Assets/_Project/Scripts/EVAConversationDisplay.cs#L263), [HandleDisconnected](Assets/_Project/Scripts/EVAConversationDisplay.cs#L270), [HandleTextMessageReceived](Assets/_Project/Scripts/EVAConversationDisplay.cs#L276), [HandleTranscriptionResult](Assets/_Project/Scripts/EVAConversationDisplay.cs#L349), [HandleLlmStarted](Assets/_Project/Scripts/EVAConversationDisplay.cs#L365), [HandleLlmToken](Assets/_Project/Scripts/EVAConversationDisplay.cs#L378), [HandleLlmCompleted](Assets/_Project/Scripts/EVAConversationDisplay.cs#L398), [HandleResponseCancelled](Assets/_Project/Scripts/EVAConversationDisplay.cs#L419), [HandleError](Assets/_Project/Scripts/EVAConversationDisplay.cs#L431), [BeginSession](Assets/_Project/Scripts/EVAConversationDisplay.cs#L472), [IsCurrentSession](Assets/_Project/Scripts/EVAConversationDisplay.cs#L486), [ResetConversationState](Assets/_Project/Scripts/EVAConversationDisplay.cs#L493), [FlushStreamingResponse](Assets/_Project/Scripts/EVAConversationDisplay.cs#L495), [SetUserText](Assets/_Project/Scripts/EVAConversationDisplay.cs#L507), [SetEvaText](Assets/_Project/Scripts/EVAConversationDisplay.cs#L516), [NormalizeDisplayText](Assets/_Project/Scripts/EVAConversationDisplay.cs#L525), [SetVisibility](Assets/_Project/Scripts/EVAConversationDisplay.cs#L532), [RecenterVRPanel](Assets/_Project/Scripts/EVAConversationDisplay.cs#L533), [SetMenuSuppressed](Assets/_Project/Scripts/EVAConversationDisplay.cs#L535), [ToggleVisibility](Assets/_Project/Scripts/EVAConversationDisplay.cs#L543), [HandleVisibilityShortcut](Assets/_Project/Scripts/EVAConversationDisplay.cs#L549), [HandlePointerInteraction](Assets/_Project/Scripts/EVAConversationDisplay.cs#L564), [MoveConversationArea](Assets/_Project/Scripts/EVAConversationDisplay.cs#L634), [ResizeConversationArea](Assets/_Project/Scripts/EVAConversationDisplay.cs#L645), [ConvertScreenDeltaToCanvas](Assets/_Project/Scripts/EVAConversationDisplay.cs#L670), [IsPointerOverControls](Assets/_Project/Scripts/EVAConversationDisplay.cs#L688), [ContainsPointer](Assets/_Project/Scripts/EVAConversationDisplay.cs#L692), [ClampConversationSize](Assets/_Project/Scripts/EVAConversationDisplay.cs#L708), [ClampConversationAreaToSafeArea](Assets/_Project/Scripts/EVAConversationDisplay.cs#L739), [SetConversationVisible](Assets/_Project/Scripts/EVAConversationDisplay.cs#L770), [LoadLayout](Assets/_Project/Scripts/EVAConversationDisplay.cs#L793), [SaveLayout](Assets/_Project/Scripts/EVAConversationDisplay.cs#L839), [CreateDisplay](Assets/_Project/Scripts/EVAConversationDisplay.cs#L867), [CreateToggleButton](Assets/_Project/Scripts/EVAConversationDisplay.cs#L990), [CreateDragHandle](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1033), [CreateResizeHandle](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1069), [CreatePanel](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1101), [CreateLabel](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1129), [CreateBodyText](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1160), [GetRuntimeFont](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1193), [CreateUiObject](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1200), [UpdateSafeAreaIfRequired](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1217), [ApplySafeArea](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1232), [StretchAcrossParent](Assets/_Project/Scripts/EVAConversationDisplay.cs#L1272)
- Verweist auf [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 53), [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 761), [EVAInterfaceTheme.cs](Assets/_Project/Scripts/EVAInterfaceTheme.cs) (Typ · EVAInterfaceTheme, Z. 56), [EVAStableTranscript.cs](Assets/_Project/Scripts/EVAStableTranscript.cs) (Typ · EVAStableTranscript, Z. 96), [EVAWordStream.cs](Assets/_Project/Scripts/EVAWordStream.cs) (Typ · EVAWordStream, Z. 95), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 35), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs) (Typ · EVAVRPanelAnchor, Z. 104)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L28), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs#L14), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L53), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L383)

### [Assets/_Project/Scripts/EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs)

Bewegung, Maus und Bedienung am Desktop

- Quellstand · f0e0b2c277a2
- Symbole · [EVADesktopController](Assets/_Project/Scripts/EVADesktopController.cs#L5), [EnsureInstanceExists](Assets/_Project/Scripts/EVADesktopController.cs#L21), [Awake](Assets/_Project/Scripts/EVADesktopController.cs#L28), [Update](Assets/_Project/Scripts/EVADesktopController.cs#L38), [ReadMovement](Assets/_Project/Scripts/EVADesktopController.cs#L65), [ApplyMotion](Assets/_Project/Scripts/EVADesktopController.cs#L69), [CaptureMouse](Assets/_Project/Scripts/EVADesktopController.cs#L80), [ReleaseMouse](Assets/_Project/Scripts/EVADesktopController.cs#L86), [OnApplicationFocus](Assets/_Project/Scripts/EVADesktopController.cs#L91), [OnDisable](Assets/_Project/Scripts/EVADesktopController.cs#L92)
- Verweist auf [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 23), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs) (Typ · EVAConversationDisplay, Z. 14), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 40), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 13), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs) (Typ · EVAMirroringDemoUI, Z. 24)
- Referenziert von [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L265)

### [Assets/_Project/Scripts/EVAInterfaceTheme.cs](Assets/_Project/Scripts/EVAInterfaceTheme.cs)

Gemeinsame Gestaltung der Gesprächsoberfläche

- Quellstand · 057e64aea03d
- Symbole · [EVAInterfaceTheme](Assets/_Project/Scripts/EVAInterfaceTheme.cs#L3)
- Referenziert von [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L56), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L447)

### [Assets/_Project/Scripts/EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs)

Ladezustand und Fehler beim Start

- Quellstand · 2beea4d10540
- Symbole · [EVALoadingOverlay](Assets/_Project/Scripts/EVALoadingOverlay.cs#L8), [EnsureInstanceExists](Assets/_Project/Scripts/EVALoadingOverlay.cs#L15), [Awake](Assets/_Project/Scripts/EVALoadingOverlay.cs#L85), [OnEnable](Assets/_Project/Scripts/EVALoadingOverlay.cs#L111), [Update](Assets/_Project/Scripts/EVALoadingOverlay.cs#L131), [OnDisable](Assets/_Project/Scripts/EVALoadingOverlay.cs#L151), [OnDestroy](Assets/_Project/Scripts/EVALoadingOverlay.cs#L159), [ApplyCurrentLauncherState](Assets/_Project/Scripts/EVALoadingOverlay.cs#L167), [HandleStatusChanged](Assets/_Project/Scripts/EVALoadingOverlay.cs#L191), [CompleteLoading](Assets/_Project/Scripts/EVALoadingOverlay.cs#L211), [ShowLoadingState](Assets/_Project/Scripts/EVALoadingOverlay.cs#L226), [ShowFailureState](Assets/_Project/Scripts/EVALoadingOverlay.cs#L243), [SetInteractionEnabled](Assets/_Project/Scripts/EVALoadingOverlay.cs#L260), [CacheAdditionalInteractionStates](Assets/_Project/Scripts/EVALoadingOverlay.cs#L283), [CreateOverlay](Assets/_Project/Scripts/EVALoadingOverlay.cs#L309), [CreateSpinnerBars](Assets/_Project/Scripts/EVALoadingOverlay.cs#L374), [CreateStatusText](Assets/_Project/Scripts/EVALoadingOverlay.cs#L423), [SetSpinnerColor](Assets/_Project/Scripts/EVALoadingOverlay.cs#L458), [CreateUiObject](Assets/_Project/Scripts/EVALoadingOverlay.cs#L477), [StretchAcrossParent](Assets/_Project/Scripts/EVALoadingOverlay.cs#L494)
- Verweist auf [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 39), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 21), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 295), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs) (Typ · EVAVRPanelAnchor, Z. 341)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L27)

### [Assets/_Project/Scripts/EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs)

Avatar, Stil, Sprache, Stimmprofil, Hörproben und gespeicherte Auswahl

- Quellstand · 9c481b56fb28
- Symbole · [EVAResponseLanguage](Assets/_Project/Scripts/EVASelectionMenu.cs#L10), [EVASelectionMenu](Assets/_Project/Scripts/EVASelectionMenu.cs#L14), [ResetInstance](Assets/_Project/Scripts/EVASelectionMenu.cs#L117), [EnsureInstanceExists](Assets/_Project/Scripts/EVASelectionMenu.cs#L120), [FindDefaultAvatar](Assets/_Project/Scripts/EVASelectionMenu.cs#L127), [Awake](Assets/_Project/Scripts/EVASelectionMenu.cs#L149), [OnEnable](Assets/_Project/Scripts/EVASelectionMenu.cs#L167), [Start](Assets/_Project/Scripts/EVASelectionMenu.cs#L174), [Update](Assets/_Project/Scripts/EVASelectionMenu.cs#L223), [CanChangeCharacter](Assets/_Project/Scripts/EVASelectionMenu.cs#L248), [TryOpenMenu](Assets/_Project/Scripts/EVASelectionMenu.cs#L253), [StartConversation](Assets/_Project/Scripts/EVASelectionMenu.cs#L276), [ChooseCharacter](Assets/_Project/Scripts/EVASelectionMenu.cs#L299), [ChooseBehaviour](Assets/_Project/Scripts/EVASelectionMenu.cs#L308), [ChooseLanguage](Assets/_Project/Scripts/EVASelectionMenu.cs#L317), [GetVoiceIndex](Assets/_Project/Scripts/EVASelectionMenu.cs#L327), [ChooseVoice](Assets/_Project/Scripts/EVASelectionMenu.cs#L330), [ToggleVoicePreview](Assets/_Project/Scripts/EVASelectionMenu.cs#L340), [StopVoicePreview](Assets/_Project/Scripts/EVASelectionMenu.cs#L365), [FailVoicePreview](Assets/_Project/Scripts/EVASelectionMenu.cs#L375), [RefreshPreviewButtons](Assets/_Project/Scripts/EVASelectionMenu.cs#L381), [HandleVoicePreview](Assets/_Project/Scripts/EVASelectionMenu.cs#L397), [RefreshChoices](Assets/_Project/Scripts/EVASelectionMenu.cs#L430), [MarkChoice](Assets/_Project/Scripts/EVASelectionMenu.cs#L444), [IsPointerOverMenuControls](Assets/_Project/Scripts/EVASelectionMenu.cs#L454), [ReadVRButton](Assets/_Project/Scripts/EVASelectionMenu.cs#L465), [HandleVRInput](Assets/_Project/Scripts/EVASelectionMenu.cs#L472), [OnDisable](Assets/_Project/Scripts/EVASelectionMenu.cs#L503), [OnDestroy](Assets/_Project/Scripts/EVASelectionMenu.cs#L515), [CreateInterface](Assets/_Project/Scripts/EVASelectionMenu.cs#L524), [Rect](Assets/_Project/Scripts/EVASelectionMenu.cs#L637), [Label](Assets/_Project/Scripts/EVASelectionMenu.cs#L648), [MakeButton](Assets/_Project/Scripts/EVASelectionMenu.cs#L663)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationStyle, Z. 34), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Typ · EVAAppearanceController, Z. 32), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 41), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Typ · StreamingAudioPlayer, Z. 42), [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 180), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs) (Typ · EVAConversationDisplay, Z. 53), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs) (Typ · EVADesktopController, Z. 265), [EVAInterfaceTheme.cs](Assets/_Project/Scripts/EVAInterfaceTheme.cs) (Typ · EVAInterfaceTheme, Z. 447), [EVASelectionPreviewIcon.cs](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs) (Typ · EVASelectionPreviewIcon, Z. 387), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 39), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 40), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs) (Typ · EVAStateController, Z. 43), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs) (Typ · EVAVRPanelAnchor, Z. 58)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L26), [Main.unity](Assets/_Project/Scenes/Main.unity#L158), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L74), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs#L40), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L292), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L56), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L97)

### [Assets/_Project/Scripts/EVASelectionPreviewIcon.cs](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs)

Symbole für Wiedergabe, Laden und Stopp der Hörprobe

- Quellstand · 6af5fccf0450
- Symbole · [EVASelectionPreviewIcon](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs#L6), [SetGlyph](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs#L11), [Update](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs#L18), [OnPopulateMesh](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs#L23)
- Referenziert von [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L387)

### [Assets/_Project/Scripts/EVAStableTranscript.cs](Assets/_Project/Scripts/EVAStableTranscript.cs)

Stabilisiert Wörter über mehrere Erkennungsergebnisse

- Quellstand · ef42bbde90c0
- Symbole · [EVAStableTranscript](Assets/_Project/Scripts/EVAStableTranscript.cs#L5), [Clear](Assets/_Project/Scripts/EVAStableTranscript.cs#L13), [Accept](Assets/_Project/Scripts/EVAStableTranscript.cs#L20), [FindConsumedPrefix](Assets/_Project/Scripts/EVAStableTranscript.cs#L46), [WordKey](Assets/_Project/Scripts/EVAStableTranscript.cs#L83)
- Referenziert von [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L96)

### [Assets/_Project/Scripts/EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs)

Start und Ende von Ollama und Sprachserver, Prozessbesitz und Zeitlimits

- Quellstand · 821b52148ddc
- Symbole · [EVASystemLauncher](Assets/_Project/Scripts/EVASystemLauncher.cs#L17), [Awake](Assets/_Project/Scripts/EVASystemLauncher.cs#L88), [Start](Assets/_Project/Scripts/EVASystemLauncher.cs#L109), [Update](Assets/_Project/Scripts/EVASystemLauncher.cs#L117), [RetryStartup](Assets/_Project/Scripts/EVASystemLauncher.cs#L131), [StartupRoutine](Assets/_Project/Scripts/EVASystemLauncher.cs#L142), [ConnectBackend](Assets/_Project/Scripts/EVASystemLauncher.cs#L374), [WaitForOllama](Assets/_Project/Scripts/EVASystemLauncher.cs#L406), [CheckOllamaReady](Assets/_Project/Scripts/EVASystemLauncher.cs#L439), [WaitForPort](Assets/_Project/Scripts/EVASystemLauncher.cs#L459), [CheckPortOnce](Assets/_Project/Scripts/EVASystemLauncher.cs#L499), [ProbePortAsync](Assets/_Project/Scripts/EVASystemLauncher.cs#L517), [StartManagedProcess](Assets/_Project/Scripts/EVASystemLauncher.cs#L556), [ResolveBackendDirectory](Assets/_Project/Scripts/EVASystemLauncher.cs#L649), [ResolvePythonExecutable](Assets/_Project/Scripts/EVASystemLauncher.cs#L669), [ResolveOllamaExecutablePath](Assets/_Project/Scripts/EVASystemLauncher.cs#L677), [SetStatus](Assets/_Project/Scripts/EVASystemLauncher.cs#L702), [FailStartup](Assets/_Project/Scripts/EVASystemLauncher.cs#L709), [FinishCancelledStartup](Assets/_Project/Scripts/EVASystemLauncher.cs#L718), [BuildProcessFailureMessage](Assets/_Project/Scripts/EVASystemLauncher.cs#L724), [StoreRecentProcessError](Assets/_Project/Scripts/EVASystemLauncher.cs#L753), [GetRecentProcessErrors](Assets/_Project/Scripts/EVASystemLauncher.cs#L766), [HasExited](Assets/_Project/Scripts/EVASystemLauncher.cs#L774), [OnApplicationQuit](Assets/_Project/Scripts/EVASystemLauncher.cs#L791), [OnDisable](Assets/_Project/Scripts/EVASystemLauncher.cs#L796), [OnDestroy](Assets/_Project/Scripts/EVASystemLauncher.cs#L801), [ShutDownManagedProcesses](Assets/_Project/Scripts/EVASystemLauncher.cs#L811), [StopManagedProcess](Assets/_Project/Scripts/EVASystemLauncher.cs#L838)
- Verweist auf [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 352), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 26), [server.py](Backend/server.py) (Prozessstart, Z. 262)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L24), [Main.unity](Assets/_Project/Scenes/Main.unity#L752), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L120), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs#L13), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs#L21), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L39), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L48), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L17)

### [Assets/_Project/Scripts/EVAWordStream.cs](Assets/_Project/Scripts/EVAWordStream.cs)

Gibt den Text wortweise frei

- Quellstand · e4677b7e059d
- Symbole · [EVAWordStream](Assets/_Project/Scripts/EVAWordStream.cs#L1), [Clear](Assets/_Project/Scripts/EVAWordStream.cs#L8), [SetTarget](Assets/_Project/Scripts/EVAWordStream.cs#L10), [TryAdvance](Assets/_Project/Scripts/EVAWordStream.cs#L24)
- Referenziert von [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L95)

### [Assets/_Project/Scripts/Networking/BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs)

Sprach-WebSocket, Handshake, JSON- und Binärereignisse

- Quellstand · c3d95e396fc2
- Symbole · [BackendConnection](Assets/_Project/Scripts/Networking/BackendConnection.cs#L7), [Start](Assets/_Project/Scripts/Networking/BackendConnection.cs#L39), [ConnectAsync](Assets/_Project/Scripts/Networking/BackendConnection.cs#L49), [DisconnectAsync](Assets/_Project/Scripts/Networking/BackendConnection.cs#L81), [SendJsonAsync](Assets/_Project/Scripts/Networking/BackendConnection.cs#L96), [SendBinaryAsync](Assets/_Project/Scripts/Networking/BackendConnection.cs#L108), [HandleOpen](Assets/_Project/Scripts/Networking/BackendConnection.cs#L120), [HandleError](Assets/_Project/Scripts/Networking/BackendConnection.cs#L139), [HandleClose](Assets/_Project/Scripts/Networking/BackendConnection.cs#L145), [HandleMessage](Assets/_Project/Scripts/Networking/BackendConnection.cs#L153), [LooksLikeJson](Assets/_Project/Scripts/Networking/BackendConnection.cs#L172), [OnDestroy](Assets/_Project/Scripts/Networking/BackendConnection.cs#L182), [OnDisable](Assets/_Project/Scripts/Networking/BackendConnection.cs#L188)
- Verweist auf [server.py](Backend/server.py) (WebSocket · 8765, Z. 11)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L25), [EVA.prefab](Assets/_Project/Prefabs/EVA.prefab#L125), [Main.unity](Assets/_Project/Scenes/Main.unity#L686), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs#L28), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs#L13), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs#L12), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L35), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs#L295), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L40), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs#L26), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs#L16)

### [Assets/_Project/Scripts/State/EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs)

Idle, Listening, Thinking und Speaking aus Audio- und Serverereignissen

- Quellstand · 67a5923744d7
- Symbole · [EVAState](Assets/_Project/Scripts/State/EVAStateController.cs#L4), [EVAStateController](Assets/_Project/Scripts/State/EVAStateController.cs#L12), [Awake](Assets/_Project/Scripts/State/EVAStateController.cs#L38), [OnEnable](Assets/_Project/Scripts/State/EVAStateController.cs#L59), [Start](Assets/_Project/Scripts/State/EVAStateController.cs#L90), [OnDisable](Assets/_Project/Scripts/State/EVAStateController.cs#L98), [HandleListeningStarted](Assets/_Project/Scripts/State/EVAStateController.cs#L129), [HandleProcessingStarted](Assets/_Project/Scripts/State/EVAStateController.cs#L134), [HandleInteractionFailed](Assets/_Project/Scripts/State/EVAStateController.cs#L139), [HandlePlaybackStarted](Assets/_Project/Scripts/State/EVAStateController.cs#L144), [HandlePlaybackCompleted](Assets/_Project/Scripts/State/EVAStateController.cs#L149), [HandlePlaybackInterrupted](Assets/_Project/Scripts/State/EVAStateController.cs#L154), [HandleBackendDisconnected](Assets/_Project/Scripts/State/EVAStateController.cs#L159), [HandleBackendMessage](Assets/_Project/Scripts/State/EVAStateController.cs#L164), [SetState](Assets/_Project/Scripts/State/EVAStateController.cs#L200)
- Verweist auf [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 19), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Typ · StreamingAudioPlayer, Z. 22), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 16)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L1490), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L1516), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs#L29), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L43)

## Handbücher · Code

### [Documentation_EN/build.ps1](Documentation_EN/build.ps1)

Drei englische Handbücher mit pdfLaTeX erstellen

- Quellstand · a40ec377258f
- Verweist auf [cheat_sheet.tex](Documentation_EN/cheat_sheet.tex) (pdfLaTeX, Z. 15), [main.tex](Documentation_EN/main.tex) (pdfLaTeX, Z. 15), [setup_guide.tex](Documentation_EN/setup_guide.tex) (pdfLaTeX, Z. 15)

## Kameradienst · Code

### [Mirroring/person_tracker.py](Mirroring/person_tracker.py)

Zielperson per Handzeichen auswählen und wiedererkennen

- Quellstand · 5000e8505d47
- Symbole · [visible](Mirroring/person_tracker.py#L7), [torso](Mirroring/person_tracker.py#L15), [Track](Mirroring/person_tracker.py#L45), [PersonTracker](Mirroring/person_tracker.py#L55), [__init__](Mirroring/person_tracker.py#L60), [update](Mirroring/person_tracker.py#L65), [translated](Mirroring/person_tracker.py#L27)
- Referenziert von [pose_preview.py](Mirroring/pose_preview.py#L11), [pose_server.py](Mirroring/pose_server.py#L26), [test_person_tracker.py](Mirroring/test_person_tracker.py#L10)

### [Mirroring/pose_preview.py](Mirroring/pose_preview.py)

Geschützte Vorschau, Skelettzeichnung und PNG-Ausgabe

- Quellstand · 2c58ca74eda6
- Symbole · [render_frame](Mirroring/pose_preview.py#L59), [preview_routes](Mirroring/pose_preview.py#L105), [response](Mirroring/pose_preview.py#L108), [handle](Mirroring/pose_preview.py#L117)
- Verweist auf [person_tracker.py](Mirroring/person_tracker.py) (Import, Z. 11)
- Referenziert von [pose_server.py](Mirroring/pose_server.py#L27), [test_person_tracker.py](Mirroring/test_person_tracker.py#L11)

### [Mirroring/pose_quality.py](Mirroring/pose_quality.py)

Rumpfgeometrie und Ausreißer an den Gliedmaßen prüfen

- Quellstand · 65c5b6359642
- Symbole · [PoseQuality](Mirroring/pose_quality.py#L5), [__init__](Mirroring/pose_quality.py#L6), [screen](Mirroring/pose_quality.py#L13), [screen_with_regions](Mirroring/pose_quality.py#L16), [visible](Mirroring/pose_quality.py#L33), [hide](Mirroring/pose_quality.py#L36)
- Referenziert von [pose_server.py](Mirroring/pose_server.py#L25), [test_pose_quality.py](Mirroring/test_pose_quality.py#L4)

### [Mirroring/pose_server.py](Mirroring/pose_server.py)

PoseService, Kamera, Handzuordnung, Referenzposen und JSONL-Replay

- Quellstand · 33a7ef10c1bd
- Symbole · [HandObservation](Mirroring/pose_server.py#L31), [HandMatcher](Mirroring/pose_server.py#L57), [LatestFrameGrabber](Mirroring/pose_server.py#L147), [RecordingError](Mirroring/pose_server.py#L193), [recording_paths](Mirroring/pose_server.py#L197), [BaseWorker](Mirroring/pose_server.py#L206), [CaptureWorker](Mirroring/pose_server.py#L288), [JsonlReplayWorker](Mirroring/pose_server.py#L416), [PlaybackWorker](Mirroring/pose_server.py#L501), [PoseService](Mirroring/pose_server.py#L662), [token_path](Mirroring/pose_server.py#L750), [publish_token](Mirroring/pose_server.py#L756), [local_server](Mirroring/pose_server.py#L771), [main](Mirroring/pose_server.py#L794), [read](Mirroring/pose_server.py#L38), [__init__](Mirroring/pose_server.py#L58), [match](Mirroring/pose_server.py#L61), [assign](Mirroring/pose_server.py#L124), [start](Mirroring/pose_server.py#L157), [_run](Mirroring/pose_server.py#L160), [pop_latest](Mirroring/pose_server.py#L178), [stop](Mirroring/pose_server.py#L187), [_open_recorder](Mirroring/pose_server.py#L217), [fail](Mirroring/pose_server.py#L226), [_close_recorder](Mirroring/pose_server.py#L237), [publish](Mirroring/pose_server.py#L243), [latest](Mirroring/pose_server.py#L255), [publish_pose](Mirroring/pose_server.py#L259), [run](Mirroring/pose_server.py#L279), [_open_camera](Mirroring/pose_server.py#L302), [validate](Mirroring/pose_server.py#L423), [records](Mirroring/pose_server.py#L452), [hand](Mirroring/pose_server.py#L508), [pose](Mirroring/pose_server.py#L528), [angle_poses](Mirroring/pose_server.py#L569), [sequence](Mirroring/pose_server.py#L588), [play_pose](Mirroring/pose_server.py#L652), [handler](Mirroring/pose_server.py#L668), [authorize](Mirroring/pose_server.py#L774), [points](Mirroring/pose_server.py#L424), [notify_pose](Mirroring/pose_server.py#L676), [receive](Mirroring/pose_server.py#L679), [send](Mirroring/pose_server.py#L705)
- Verweist auf [person_tracker.py](Mirroring/person_tracker.py) (Import, Z. 26), [pose_preview.py](Mirroring/pose_preview.py) (Import, Z. 27), [pose_quality.py](Mirroring/pose_quality.py) (Import, Z. 25)
- Referenziert von [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L65), [test_hand_matcher.py](Mirroring/test_hand_matcher.py#L7), [test_person_tracker.py](Mirroring/test_person_tracker.py#L12), [test_pose_quality.py](Mirroring/test_pose_quality.py#L5), [test_pose_service.py](Mirroring/test_pose_service.py#L16)

### [Mirroring/setup_mirroring.ps1](Mirroring/setup_mirroring.ps1)

Python-Umgebung für MediaPipe und Pose- und Handmodelle

- Quellstand · f4251c94e065
- Verweist auf [requirements.txt](Mirroring/requirements.txt) (Pakete, Z. 25)
- Referenziert von [setup_eva.ps1](setup_eva.ps1#L83)

## PC VR · Code

### [Assets/_Project/Scripts/VR/EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs)

OpenXR-Start, Controller, Fortbewegung und Drehung

- Quellstand · cae97eaf6fe8
- Symbole · [EVAVRController](Assets/_Project/Scripts/VR/EVAVRController.cs#L10), [EnsureInstanceExists](Assets/_Project/Scripts/VR/EVAVRController.cs#L54), [Start](Assets/_Project/Scripts/VR/EVAVRController.cs#L70), [OnEnable](Assets/_Project/Scripts/VR/EVAVRController.cs#L92), [OnDisable](Assets/_Project/Scripts/VR/EVAVRController.cs#L98), [OnDestroy](Assets/_Project/Scripts/VR/EVAVRController.cs#L104), [Update](Assets/_Project/Scripts/VR/EVAVRController.cs#L111), [IsXRDisplayRunning](Assets/_Project/Scripts/VR/EVAVRController.cs#L125), [InitializeRig](Assets/_Project/Scripts/VR/EVAVRController.cs#L141), [EnsureMenuPointer](Assets/_Project/Scripts/VR/EVAVRController.cs#L201), [ConfigureTrackingOrigin](Assets/_Project/Scripts/VR/EVAVRController.cs#L210), [RefreshInputDevices](Assets/_Project/Scripts/VR/EVAVRController.cs#L246), [UpdateHeadPose](Assets/_Project/Scripts/VR/EVAVRController.cs#L257), [UpdateLocomotion](Assets/_Project/Scripts/VR/EVAVRController.cs#L290), [ReadPrimaryAxis](Assets/_Project/Scripts/VR/EVAVRController.cs#L345), [ReadLeftButton](Assets/_Project/Scripts/VR/EVAVRController.cs#L361), [UpdatePanelControls](Assets/_Project/Scripts/VR/EVAVRController.cs#L373)
- Verweist auf [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 73), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs) (Typ · EVAConversationDisplay, Z. 383), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 292), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 48), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs) (Typ · EVAMirroringDemoUI, Z. 56), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs) (Typ · EVAVRPanelAnchor, Z. 189), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs) (Typ · EVAVRPointer, Z. 49)

### [Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs)

Platzierung der Weltkoordinaten-Panels relativ zum Nutzer

- Quellstand · 9c7839473f1a
- Symbole · [EVAVRPanelKind](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L5), [EVAVRPanelAnchor](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L8), [Configure](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L19), [OnEnable](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L51), [ResolveAvatar](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L53), [Recenter](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L62), [CalculatePosition](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L88), [LateUpdate](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L112), [FaceViewer](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L121), [RecenterAll](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L129)
- Verweist auf [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 21), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 56), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs) (Typ · EVAVRPointer, Z. 34)
- Referenziert von [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs#L104), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs#L341), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs#L58), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L189)

### [Assets/_Project/Scripts/VR/EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs)

VR-Zeiger und Interaktion mit dem Unity-EventSystem

- Quellstand · 62998002b83b
- Symbole · [EVAVRPointer](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L11), [Create](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L38), [IsModuleSupported](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L58), [ShouldActivateModule](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L59), [IsPointerOverGameObject](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L60), [IsOver](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L65), [CreateHand](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L68), [OnEnable](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L78), [PauseOtherModules](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L84), [Process](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L94), [ProcessHand](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L103), [TryReadRay](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L116), [TryReadPose](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L144), [SetRay](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L167), [IsFinite](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L178), [ReadTrigger](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L180), [ProcessFrame](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L203), [ClearPress](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L268), [CancelPointer](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L276), [CreateVisuals](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L291), [MakeLine](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L303), [DrawRay](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L320), [SetVisualsVisible](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L340), [DeactivateModule](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L347), [OnDisable](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L354), [OnDestroy](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L365)
- Verweist auf [EVAVRPointer.mat](Assets/_Project/Resources/EVAVRPointer.mat) (Resources.Load, Z. 296), [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlSettings, Z. 40), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 97), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 17)
- Referenziert von [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L49), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs#L34)

### [Assets/_Project/Scripts/VR/EVAVRPointer.shader](Assets/_Project/Scripts/VR/EVAVRPointer.shader)

Shader für den VR-Zeiger

- Quellstand · 65353ee0bc4c
- Referenziert von [EVAVRPointer.mat](Assets/_Project/Resources/EVAVRPointer.mat#L11)

## Projekt & Setup · Code

### [setup_eva.ps1](setup_eva.ps1)

Windows-Installation beider Dienste koordinieren

- Quellstand · 6920822aed36
- Symbole · [Install-WindowsPackage](setup_eva.ps1#L11), [Find-Python311](setup_eva.ps1#L17)
- Verweist auf [setup_backend.ps1](Backend/setup_backend.ps1) (Aufruf, Z. 82), [setup_mirroring.ps1](Mirroring/setup_mirroring.ps1) (Aufruf, Z. 83)

## Spiegelung · Code

### [Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs)

Handflächen, Handgelenke und Fingerknochen

- Quellstand · 3764aeea24a1
- Symbole · [EVAHandMirroring](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L8), [CreatePointFilters](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L30), [ResetFilters](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L38), [SetMirrorHorizontal](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L62), [SetStrength](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L63), [SetSmoothingSeconds](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L64), [ClearCalibration](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L67), [SetCameraToRigRotation](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L77), [Awake](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L79), [Update](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L85), [RestoreAnimation](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L87), [LateUpdate](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L93), [Observe](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L137), [Apply](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L207), [TryRigBasis](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L303), [BuildBasis](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L310), [Find](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L320), [HasCompleteFingers](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L328), [ResetTracking](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L336), [Restore](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L350), [Bind](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L361), [OnDisable](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L390)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 47), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringSnapshot, Z. 54), [EVAOneEuro.cs](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs) (Typ · EVAOneEuroQuaternion, Z. 27), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 46)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L48), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L14), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L15), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L838), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L19), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L99)

### [Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs)

Beckenhöhe, Bein-IK und Standfußkontakt

- Quellstand · 4319743abf16
- Symbole · [EVALowerBodyMirroring](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L9), [ResetFilters](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L37), [Read](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L43), [SampleReference](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L77), [Quiet](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L87), [BeginWindow](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L97), [CaptureReference](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L106), [Target](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L126), [Drive](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L161), [HoldIdleAnkle](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L190), [SolveAnkle](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L201), [SetMirrorHorizontal](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L249), [SetStrength](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L250), [SetSmoothingSeconds](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L251), [Awake](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L253), [Update](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L259), [LateUpdate](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L261), [Tick](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L279), [Bind](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L316), [LoseTracking](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L339), [FadeTracking](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L345), [ResetCalibration](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L354), [Observe](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L368), [Apply](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L456), [ApplyIdleSway](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L489), [Restore](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L516), [RestoreLeg](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L527), [OnDisable](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L534)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 221), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringSnapshot, Z. 44), [EVAOneEuro.cs](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs) (Typ · EVAOneEuroVector3, Z. 34), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 220)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L73), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L22), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L13), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L850), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L80), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L8)

### [Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs)

Stärke, Glättung, Kalibrierung und Statusanzeigen

- Quellstand · 96e1e450d611
- Symbole · [EVAMirroringDemoUI](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L7), [Awake](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L21), [Start](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L33), [Update](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L45), [BuildOverlay](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L87), [BuildPoseDiagram](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L157), [CreateSlider](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L215), [UpdatePercentage](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L241), [CreateRect](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L247), [Stretch](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L255), [CreateText](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L263), [OnDestroy](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L281)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 159), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Typ · EVAHandMirroring, Z. 19), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Typ · EVALowerBodyMirroring, Z. 80), [EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs) (Typ · EVAPoseDiagram, Z. 163), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 9), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 10)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L50), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L1455), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs#L24), [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs#L56)

### [Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs)

Pose, Regionsmaske und Zeitmessung pro akzeptiertem Frame

- Quellstand · 5ba1e86dd6a6
- Symbole · [EVAMirroringRegionMask](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L5), [Contains](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L13), [EVAMirroringSnapshot](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L27), [HasFreshPose](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L46), [TryGetPoint](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L49)
- Verweist auf [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseFrame, Z. 29)
- Referenziert von [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L120), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L77), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L54), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L44), [EVAPoseContinuity.cs](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L110), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L40), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L91)

### [Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs)

Adaptive Glättung für Vektoren und Quaternionen

- Quellstand · 4a612b6397c9
- Symbole · [EVAOneEuro](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L4), [Alpha](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L6), [EVAOneEuroVector3](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L13), [Reset](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L27), [Filter](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L29), [EVAOneEuroQuaternion](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs#L49)
- Referenziert von [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L27), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L34), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L39)

### [Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs)

Zeitliche Plausibilität, Haltezeit und Wiedererkennung je Region

- Quellstand · b3ba5f6b3418
- Symbole · [EVAPoseContinuity](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L7), [Fresh](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L24), [Miss](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L26), [Clear](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L32), [Offer](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L39), [ValidateLimb](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L88), [ResolvePythonRegions](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L110), [TorsoJump](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L127), [PointJumped](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L138)
- Verweist auf [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringRegionMask, Z. 110), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseFrame, Z. 13)
- Referenziert von [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L77)

### [Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs)

Landmarks, Skelett, Seitenansicht und Overlay

- Quellstand · a5aae4a25413
- Symbole · [EVAPoseDiagram](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L6), [Configure](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L35), [SetSideView](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L44), [ConfigureOverlay](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L46), [LateUpdate](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L53), [OnPopulateMesh](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L55), [ProjectBone](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L110), [DrawInputHands](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L125), [DrawRigFingers](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L154), [Line](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L176), [Dot](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L182), [Draw](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L185), [Quad](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L203)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 29), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 28)
- Referenziert von [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L134), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L163)

### [Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs)

Lokale Anmeldung, Pose-Empfang, Wiederverbindung und Snapshot

- Quellstand · c3e6ef4f125a
- Symbole · [EVAPoseLandmark](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L10), [EVAPoseRegions](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L16), [EVAPoseFrame](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L27), [EVAPoseHand](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L46), [EVAPoseReceiver](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L54), [OnEnable](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L94), [RetrySource](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L100), [Update](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L107), [LocalSocket](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L116), [ConnectAsync](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L130), [SendStartAsync](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L179), [Receive](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L193), [SanitizeHands](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L275), [AreFinite](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L296), [OnDisable](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L309), [CloseSafelyAsync](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs#L319)
- Verweist auf [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringRegionMask, Z. 40), [EVAPoseContinuity.cs](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs) (Typ · EVAPoseContinuity, Z. 77), [pose_server.py](Mirroring/pose_server.py) (WebSocket · 8766, Z. 65)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L44), [EVAMirroringRigCheck.cs](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L17), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L11), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L11), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L39), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L892), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs#L46), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs#L220), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L9), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs#L29), [EVAPoseContinuity.cs](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs#L13), [EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs#L28), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L11)

### [Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs)

Kalibrierung, Arm-IK, Rumpf, Kopf und Handkontakt am Kopf

- Quellstand · ab0edcd3da9e
- Symbole · [EVAUpperBodyMirroring](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L9), [Blend](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L32), [SampleLengths](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L56), [CaptureLengths](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L67), [SetStrength](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L113), [SetSmoothingSeconds](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L120), [RequestCalibration](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L127), [ResetUpperCalibration](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L133), [Awake](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L156), [Update](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L174), [LateUpdate](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L176), [Tick](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L213), [Observe](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L259), [Filter](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L318), [SplitRotation](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L334), [ReadTorso](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L342), [ReadHead](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L361), [ReadArm](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L385), [UpdateArm](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L411), [DriveArm](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L455), [Usable](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L502), [Bind](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L505), [RestoreAnimation](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L543), [OnDisable](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs#L553)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 12), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Typ · EVAHandMirroring, Z. 99), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Typ · EVALowerBodyMirroring, Z. 8), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringSnapshot, Z. 91), [EVAOneEuro.cs](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs) (Typ · EVAOneEuroQuaternion, Z. 39), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 11)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L47), [EVAMirroringRigCheck.cs](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L11), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L16), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L12), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L14), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L869), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs#L10)

## Sprachdienst · Code

### [Backend/cuda_runtime.py](Backend/cuda_runtime.py)

CUDA-Bibliotheken unter Windows für Python verfügbar machen

- Quellstand · 57d17f07f69f
- Symbole · [configure_cuda_dlls](Backend/cuda_runtime.py#L9)
- Referenziert von [server.py](Backend/server.py#L14), [verify_backend.py](Backend/verify_backend.py#L11)

### [Backend/download_backend_models.py](Backend/download_backend_models.py)

Whisper-Modell und Piper-Stimmen bereitstellen

- Quellstand · 39d3bbe33b6e
- Symbole · [download_whisper](Backend/download_backend_models.py#L19), [download_piper_voices](Backend/download_backend_models.py#L29), [main](Backend/download_backend_models.py#L53)
- Verweist auf [voice_config.py](Backend/voice_config.py) (Import, Z. 8)
- Referenziert von [setup_backend.ps1](Backend/setup_backend.ps1#L15)

### [Backend/live_transcription.py](Backend/live_transcription.py)

Teiltranskripte, Revisionen und laufende Erkennungsaufträge

- Quellstand · 972e6982bf31
- Symbole · [LiveTranscription](Backend/live_transcription.py#L6), [__init__](Backend/live_transcription.py#L7), [offer](Backend/live_transcription.py#L21), [_run](Backend/live_transcription.py#L29), [close](Backend/live_transcription.py#L50)
- Referenziert von [server.py](Backend/server.py#L15)

### [Backend/piper_compat.py](Backend/piper_compat.py)

Phoneme auf das Vokabular der Stimme begrenzen

- Quellstand · 16aaa7108152
- Symbole · [EVAPiperVoice](Backend/piper_compat.py#L6), [load](Backend/piper_compat.py#L8), [phonemize](Backend/piper_compat.py#L14)
- Referenziert von [server.py](Backend/server.py#L30)

### [Backend/server.py](Backend/server.py)

Sprachdienst mit Whisper, Ollama und Piper · Prompt, Verlauf, TTS und Viseme

- Quellstand · 79cefb262170
- Symbole · [map_phoneme_to_viseme](Backend/server.py#L178), [append_viseme_cue](Backend/server.py#L211), [build_viseme_timeline](Backend/server.py#L259), [PhraseChunker](Backend/server.py#L345), [utc_timestamp](Backend/server.py#L453), [load_whisper_model](Backend/server.py#L457), [initialize_ollama](Backend/server.py#L523), [load_piper_voices](Backend/server.py#L601), [transcribe_audio](Backend/server.py#L708), [transcribe_pcm](Backend/server.py#L712), [transcribe_source](Backend/server.py#L723), [normalize_response_language](Backend/server.py#L782), [select_piper_voice](Backend/server.py#L791), [build_language_locked_user_message](Backend/server.py#L806), [synthesize_phrase](Backend/server.py#L826), [build_voice_preview](Backend/server.py#L890), [trim_conversation_history](Backend/server.py#L913), [send_json](Backend/server.py#L930), [synthesize_and_send_phrase](Backend/server.py#L940), [stream_ollama_response](Backend/server.py#L1013), [run_response_pipeline](Backend/server.py#L1279), [handle_connection](Backend/server.py#L1321), [configure_backend_logging](Backend/server.py#L1850), [main](Backend/server.py#L1862), [__init__](Backend/server.py#L346), [add](Backend/server.py#L366), [finish](Backend/server.py#L372), [_extract_ready_phrases](Backend/server.py#L375), [_find_sentence_boundary](Backend/server.py#L411), [_find_word_boundary](Backend/server.py#L440)
- Verweist auf [cuda_runtime.py](Backend/cuda_runtime.py) (Import, Z. 14), [live_transcription.py](Backend/live_transcription.py) (Import, Z. 15), [piper_compat.py](Backend/piper_compat.py) (Import, Z. 30), [voice_config.py](Backend/voice_config.py) (Import, Z. 16)
- Referenziert von [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs#L262), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs#L11)

### [Backend/setup_backend.ps1](Backend/setup_backend.ps1)

Python-Umgebung für Sprache, CUDA, Modelle und Ollama

- Quellstand · 4e7737a343f1
- Symbole · [Invoke-CheckedCommand](Backend/setup_backend.ps1#L18), [Find-EnvironmentPython](Backend/setup_backend.ps1#L33), [Remove-PythonEnvironment](Backend/setup_backend.ps1#L48), [Find-NvidiaSmi](Backend/setup_backend.ps1#L72), [Assert-NvidiaCudaHardware](Backend/setup_backend.ps1#L86), [New-PythonEnvironment](Backend/setup_backend.ps1#L107), [Find-OllamaExecutable](Backend/setup_backend.ps1#L139), [Test-OllamaApi](Backend/setup_backend.ps1#L153), [Wait-ForOllama](Backend/setup_backend.ps1#L168)
- Verweist auf [download_backend_models.py](Backend/download_backend_models.py) (Aufruf, Z. 15), [requirements.txt](Backend/requirements.txt) (Pakete, Z. 14), [verify_backend.py](Backend/verify_backend.py) (Aufruf, Z. 16)
- Referenziert von [setup_eva.ps1](setup_eva.ps1#L82)

### [Backend/verify_backend.py](Backend/verify_backend.py)

Vorabprüfung für GPU, Pakete und Modellbestand

- Quellstand · ebb7b001533d
- Symbole · [fail](Backend/verify_backend.py#L31), [print_package_versions](Backend/verify_backend.py#L35), [check_nvidia_driver](Backend/verify_backend.py#L54), [check_cuda_runtimes](Backend/verify_backend.py#L76), [check_python_imports](Backend/verify_backend.py#L100), [check_model_files](Backend/verify_backend.py#L111), [check_ollama_installation](Backend/verify_backend.py#L131), [main](Backend/verify_backend.py#L168)
- Verweist auf [cuda_runtime.py](Backend/cuda_runtime.py) (Import, Z. 11), [voice_config.py](Backend/voice_config.py) (Import, Z. 10)
- Referenziert von [setup_backend.ps1](Backend/setup_backend.ps1#L16)

### [Backend/voice_config.py](Backend/voice_config.py)

Stimmprofile, Sprachen und Pfade für Piper-Dateien

- Quellstand · 8a8bcdf1f388
- Symbole · [normalize_voice_profile](Backend/voice_config.py#L19), [repository_path](Backend/voice_config.py#L27)
- Referenziert von [download_backend_models.py](Backend/download_backend_models.py#L8), [server.py](Backend/server.py#L16), [verify_backend.py](Backend/verify_backend.py#L10)

## Tracking-Tests · Code

### [Mirroring/test_hand_matcher.py](Mirroring/test_hand_matcher.py)

Tests der Handzuordnung

- Quellstand · 19ffe00e7085
- Symbole · [HandMatcherTest](Mirroring/test_hand_matcher.py#L10), [test_sparse_assignment_matches_exhaustive_reference](Mirroring/test_hand_matcher.py#L11), [setUp](Mirroring/test_hand_matcher.py#L28), [sample](Mirroring/test_hand_matcher.py#L33), [expect_correct](Mirroring/test_hand_matcher.py#L50), [test_crossing_with_shuffled_detections_and_noisy_wrists](Mirroring/test_hand_matcher.py#L53), [test_shape_supports_brief_occlusion_then_history_expires](Mirroring/test_hand_matcher.py#L62), [test_no_guess_for_ambiguous_start](Mirroring/test_hand_matcher.py#L68)
- Verweist auf [pose_server.py](Mirroring/pose_server.py) (Import, Z. 7)

### [Mirroring/test_person_tracker.py](Mirroring/test_person_tracker.py)

Tests der Zielperson und der lokalen Vorschau

- Quellstand · e704b3b29625
- Symbole · [pose](Mirroring/test_person_tracker.py#L15), [PersonTrackerTest](Mirroring/test_person_tracker.py#L23), [PreviewTest](Mirroring/test_person_tracker.py#L83), [test_partial_association_is_bounded_and_never_used_for_selection](Mirroring/test_person_tracker.py#L24), [test_select_and_follow_when_detection_order_changes](Mirroring/test_person_tracker.py#L44), [test_two_gestures_require_one_to_be_lowered](Mirroring/test_person_tracker.py#L52), [test_ambiguous_crossing_pauses_and_loss_requires_new_gesture](Mirroring/test_person_tracker.py#L58), [test_wrist_shared_with_another_person_is_rejected](Mirroring/test_person_tracker.py#L74), [test_preview_serves_png_without_taking_unity_connection](Mirroring/test_person_tracker.py#L84), [get](Mirroring/test_person_tracker.py#L98)
- Verweist auf [person_tracker.py](Mirroring/person_tracker.py) (Import, Z. 10), [pose_preview.py](Mirroring/pose_preview.py) (Import, Z. 11), [pose_server.py](Mirroring/pose_server.py) (Import, Z. 12)

### [Mirroring/test_pose_quality.py](Mirroring/test_pose_quality.py)

Tests der Posequalität

- Quellstand · 7ab6f621114a
- Symbole · [PoseQualityTest](Mirroring/test_pose_quality.py#L8), [setUp](Mirroring/test_pose_quality.py#L9), [test_exit_and_degenerate_torso](Mirroring/test_pose_quality.py#L14), [test_stretched_wrist_local_only](Mirroring/test_pose_quality.py#L24), [test_fast_coherent_arm_and_hidden_toe](Mirroring/test_pose_quality.py#L32), [test_low_confidence_torso](Mirroring/test_pose_quality.py#L39), [test_hidden_hip_does_not_invalidate_visible_limbs](Mirroring/test_pose_quality.py#L45), [test_departure_packets_drop_hands_and_allow_return](Mirroring/test_pose_quality.py#L53), [test_single_wrist_flip_needs_confirmation](Mirroring/test_pose_quality.py#L69), [flipped](Mirroring/test_pose_quality.py#L70)
- Verweist auf [pose_quality.py](Mirroring/pose_quality.py) (Import, Z. 4), [pose_server.py](Mirroring/pose_server.py) (Import, Z. 5)

### [Mirroring/test_pose_service.py](Mirroring/test_pose_service.py)

Protokoll, Zugriff, Aufzeichnung, Replay und synthetischer Unity-Testdienst

- Quellstand · ad95392dc2a3
- Symbole · [FailedCamera](Mirroring/test_pose_service.py#L20), [receive](Mirroring/test_pose_service.py#L25), [ServiceTest](Mirroring/test_pose_service.py#L36), [ReplayTest](Mirroring/test_pose_service.py#L123), [SlowCamera](Mirroring/test_pose_service.py#L202), [unity_fixture](Mirroring/test_pose_service.py#L222), [run](Mirroring/test_pose_service.py#L21), [asyncSetUp](Mirroring/test_pose_service.py#L37), [client](Mirroring/test_pose_service.py#L46), [released](Mirroring/test_pose_service.py#L51), [test_access_and_disabled_preview](Mirroring/test_pose_service.py#L56), [test_repeated_recordings_and_reconnect](Mirroring/test_pose_service.py#L78), [test_existing_recording_is_protected](Mirroring/test_pose_service.py#L98), [test_failed_camera_releases_socket_and_reconnects](Mirroring/test_pose_service.py#L108), [setUp](Mirroring/test_pose_service.py#L124), [test_token_lifetime](Mirroring/test_pose_service.py#L132), [test_validation_and_lazy_first_frame](Mirroring/test_pose_service.py#L140), [test_memory_is_bounded](Mirroring/test_pose_service.py#L155), [test_intervals_loop_and_interruptible_wait](Mirroring/test_pose_service.py#L170), [make](Mirroring/test_pose_service.py#L224), [request](Mirroring/test_pose_service.py#L64), [sample](Mirroring/test_pose_service.py#L79), [peak](Mirroring/test_pose_service.py#L156), [write](Mirroring/test_pose_service.py#L171), [notify](Mirroring/test_pose_service.py#L175)
- Verweist auf [pose_server.py](Mirroring/pose_server.py) (Import, Z. 16)
- Referenziert von [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L22)

## Unity-Editor · Code

### [Assets/Editor/EVAControlSetup.cs](Assets/Editor/EVAControlSetup.cs)

Editor-Menü für Desktop oder Meta Quest

- Quellstand · f38103aec6c9
- Symbole · [EVAControlSetup](Assets/Editor/EVAControlSetup.cs#L7), [ValidateMode](Assets/Editor/EVAControlSetup.cs#L17), [SetMode](Assets/Editor/EVAControlSetup.cs#L23), [DisableAutomaticXR](Assets/Editor/EVAControlSetup.cs#L36)
- Verweist auf [EVAControlSettings.asset](Assets/_Project/Resources/EVAControlSettings.asset) (Resources.Load, Z. 26), [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Typ · EVAControlMode, Z. 13)
- Referenziert von [EVAXRProjectSetup.cs](Assets/_Project/Editor/EVAXRProjectSetup.cs#L31)

### [Assets/Editor/EVARocketboxAppearanceImporter.cs](Assets/Editor/EVARocketboxAppearanceImporter.cs)

Importregeln für Rocketbox-Modelle

- Quellstand · 7345e49980c9
- Symbole · [EVARocketboxAppearanceImporter](Assets/Editor/EVARocketboxAppearanceImporter.cs#L5), [OnPreprocessModel](Assets/Editor/EVARocketboxAppearanceImporter.cs#L9), [OnPostprocessModel](Assets/Editor/EVARocketboxAppearanceImporter.cs#L24), [OnPreprocessTexture](Assets/Editor/EVARocketboxAppearanceImporter.cs#L32)

### [Assets/_Project/Editor/EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs)

Demo aus Main anlegen und Szenenaufbau validieren

- Quellstand · 0d99ef945702
- Symbole · [EVAMirroringDemoBuilder](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L5), [Build](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L11), [BuildForBatch](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L59), [ValidateForBatch](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L61)
- Verweist auf [Main.unity](Assets/_Project/Scenes/Main.unity) (Szenenpfad, Z. 7), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity) (Szenenpfad, Z. 8), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 36), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Typ · EVAAppearanceController, Z. 35), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs) (Typ · EVAGazeController, Z. 45), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs) (Typ · EVAVisemeController, Z. 31), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Typ · MicrophoneCapture, Z. 29), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Typ · StreamingAudioPlayer, Z. 30), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs) (Typ · EVAConversationDisplay, Z. 28), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs) (Typ · EVALoadingOverlay, Z. 27), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Typ · EVASelectionMenu, Z. 26), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Typ · EVASystemLauncher, Z. 24), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Typ · EVAHandMirroring, Z. 48), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Typ · EVALowerBodyMirroring, Z. 73), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs) (Typ · EVAMirroringDemoUI, Z. 50), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 44), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 47), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Typ · BackendConnection, Z. 25)

### [Assets/_Project/Editor/EVAMirroringRigCheck.cs](Assets/_Project/Editor/EVAMirroringRigCheck.cs)

Aktives Avatar-Skelett im Editor prüfen

- Quellstand · 5d40c6953c64
- Symbole · [EVAMirroringRigCheck](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L6), [Run](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L9), [CheckRunningScene](Assets/_Project/Editor/EVAMirroringRigCheck.cs#L33)
- Verweist auf [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 18), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 17), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 11)

### [Assets/_Project/Editor/EVAXRProjectSetup.cs](Assets/_Project/Editor/EVAXRProjectSetup.cs)

OpenXR im Editor für Quest PC VR konfigurieren

- Quellstand · b906e8cfe9cb
- Symbole · [EVAXRProjectSetup](Assets/_Project/Editor/EVAXRProjectSetup.cs#L14), [ConfigureMetaQuestPcVr](Assets/_Project/Editor/EVAXRProjectSetup.cs#L28), [ConfigureXR](Assets/_Project/Editor/EVAXRProjectSetup.cs#L34), [ConfigureAfterImport](Assets/_Project/Editor/EVAXRProjectSetup.cs#L98)
- Verweist auf [EVAControlSetup.cs](Assets/Editor/EVAControlSetup.cs) (Typ · EVAControlSetup, Z. 31)

### [Assets/_Project/Editor/LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs)

Referenztest für Beine, Standkontakt und Gelenkwinkel

- Quellstand · a3b97ddddb41
- Symbole · [LowerPlaybackCheck](Assets/_Project/Editor/LowerPlaybackCheck.cs#L9), [Run](Assets/_Project/Editor/LowerPlaybackCheck.cs#L13), [Tick](Assets/_Project/Editor/LowerPlaybackCheck.cs#L118), [CheckAngles](Assets/_Project/Editor/LowerPlaybackCheck.cs#L128), [CheckPoseLoss](Assets/_Project/Editor/LowerPlaybackCheck.cs#L266)
- Verweist auf [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity) (Szenenpfad, Z. 15), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 17), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Typ · EVAAppearanceController, Z. 131), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Typ · EVALowerBodyMirroring, Z. 22), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringSnapshot, Z. 120), [EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs) (Typ · EVAPoseDiagram, Z. 134), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseFrame, Z. 11), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 16)

### [Assets/_Project/Editor/MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs)

Play-Modus mit Kamerafehler, 5 Hz, Handkalibrierung und Personenwechsel

- Quellstand · 299d710f3142
- Symbole · [MirroringPlayCheck](Assets/_Project/Editor/MirroringPlayCheck.cs#L7), [Run](Assets/_Project/Editor/MirroringPlayCheck.cs#L18), [Resume](Assets/_Project/Editor/MirroringPlayCheck.cs#L36), [Finish](Assets/_Project/Editor/MirroringPlayCheck.cs#L44), [Check](Assets/_Project/Editor/MirroringPlayCheck.cs#L53)
- Verweist auf [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity) (Szenenpfad, Z. 26), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Typ · EVAHandMirroring, Z. 14), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Typ · EVALowerBodyMirroring, Z. 13), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseReceiver, Z. 11), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 12), [test_pose_service.py](Mirroring/test_pose_service.py) (Play-Test · lokaler WebSocket, Z. 22)

### [Assets/_Project/Editor/WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs)

Referenztest für die Handgelenkdrehung

- Quellstand · bdf55889f190
- Symbole · [WristPlaybackCheck](Assets/_Project/Editor/WristPlaybackCheck.cs#L6), [Run](Assets/_Project/Editor/WristPlaybackCheck.cs#L11)
- Verweist auf [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity) (Szenenpfad, Z. 13), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Typ · EVAAnimationController, Z. 16), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Typ · EVAHandMirroring, Z. 15), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs) (Typ · EVAMirroringSnapshot, Z. 77), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Typ · EVAPoseHand, Z. 39), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Typ · EVAUpperBodyMirroring, Z. 14)

## Handbücher · Projektdateien

### [Documentation_EN/cheat_sheet.tex](Documentation_EN/cheat_sheet.tex)

cheat sheet

- Verweist auf [ol-softwaremanual.cls](Documentation_EN/ol-softwaremanual.cls) (documentclass, Z. 3), [preamble.tex](Documentation_EN/preamble.tex) (input, Z. 4), [cheat_sheet.tex](Documentation_EN/sections/cheat_sheet.tex) (input, Z. 7)
- Referenziert von [build.ps1](Documentation_EN/build.ps1#L15)

### [Documentation_EN/main.tex](Documentation_EN/main.tex)

main

- Verweist auf [ol-softwaremanual.cls](Documentation_EN/ol-softwaremanual.cls) (documentclass, Z. 4), [preamble.tex](Documentation_EN/preamble.tex) (input, Z. 5), [cheat_sheet.tex](Documentation_EN/sections/cheat_sheet.tex) (input, Z. 16), [dependencies.tex](Documentation_EN/sections/dependencies.tex) (input, Z. 24), [knowledge.tex](Documentation_EN/sections/knowledge.tex) (input, Z. 17), [open_issues.tex](Documentation_EN/sections/open_issues.tex) (input, Z. 19), [others.tex](Documentation_EN/sections/others.tex) (input, Z. 21), [sources.tex](Documentation_EN/sections/sources.tex) (input, Z. 26)
- Referenziert von [build.ps1](Documentation_EN/build.ps1#L15)

### [Documentation_EN/ol-softwaremanual.cls](Documentation_EN/ol-softwaremanual.cls)

ol-softwaremanual

- Referenziert von [cheat_sheet.tex](Documentation_EN/cheat_sheet.tex#L3), [main.tex](Documentation_EN/main.tex#L4), [setup_guide.tex](Documentation_EN/setup_guide.tex#L3)

### [Documentation_EN/preamble.tex](Documentation_EN/preamble.tex)

preamble

- Referenziert von [cheat_sheet.tex](Documentation_EN/cheat_sheet.tex#L4), [main.tex](Documentation_EN/main.tex#L5), [setup_guide.tex](Documentation_EN/setup_guide.tex#L4)

### [Documentation_EN/sections/cheat_sheet.tex](Documentation_EN/sections/cheat_sheet.tex)

cheat sheet

- Referenziert von [cheat_sheet.tex](Documentation_EN/cheat_sheet.tex#L7), [main.tex](Documentation_EN/main.tex#L16)

### [Documentation_EN/sections/dependencies.tex](Documentation_EN/sections/dependencies.tex)

dependencies

- Referenziert von [main.tex](Documentation_EN/main.tex#L24)

### [Documentation_EN/sections/knowledge.tex](Documentation_EN/sections/knowledge.tex)

knowledge

- Referenziert von [main.tex](Documentation_EN/main.tex#L17)

### [Documentation_EN/sections/open_issues.tex](Documentation_EN/sections/open_issues.tex)

open issues

- Referenziert von [main.tex](Documentation_EN/main.tex#L19)

### [Documentation_EN/sections/others.tex](Documentation_EN/sections/others.tex)

others

- Referenziert von [main.tex](Documentation_EN/main.tex#L21)

### [Documentation_EN/sections/setup_guide.tex](Documentation_EN/sections/setup_guide.tex)

setup guide

- Referenziert von [setup_guide.tex](Documentation_EN/setup_guide.tex#L9)

### [Documentation_EN/sections/sources.tex](Documentation_EN/sections/sources.tex)

sources

- Referenziert von [main.tex](Documentation_EN/main.tex#L26)

### [Documentation_EN/setup_guide.tex](Documentation_EN/setup_guide.tex)

setup guide

- Verweist auf [ol-softwaremanual.cls](Documentation_EN/ol-softwaremanual.cls) (documentclass, Z. 3), [preamble.tex](Documentation_EN/preamble.tex) (input, Z. 4), [setup_guide.tex](Documentation_EN/sections/setup_guide.tex) (input, Z. 9)
- Referenziert von [build.ps1](Documentation_EN/build.ps1#L15)

## Kameradienst · Projektdateien

### [Mirroring/requirements.txt](Mirroring/requirements.txt)

Versionsvorgaben für die jeweilige Python-Umgebung

- Referenziert von [setup_mirroring.ps1](Mirroring/setup_mirroring.ps1#L25)

## Modelle & Animationen · Projektdateien

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_excited_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_excited_01.max.fbx)

f gestic listen excited 01.max

- Referenziert von [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L15)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_neutral_01.max.fbx)

f gestic listen neutral 01.max

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L330), [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L14), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L14)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_relaxed_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_relaxed_01.max.fbx)

f gestic listen relaxed 01.max

- Referenziert von [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L15)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_excited_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_excited_01.max.fbx)

f gestic talk excited 01.max

- Referenziert von [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L17)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_neutral_01.max.fbx)

f gestic talk neutral 01.max

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L23), [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L16), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L16)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_relaxed_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_relaxed_01.max.fbx)

f gestic talk relaxed 01.max

- Referenziert von [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L17)

### [Assets/_Project/Animations/Rocketbox/Clips/f_gestic_thoughtful_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_thoughtful_01.max.fbx)

f gestic thoughtful 01.max

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L75)

### [Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx)

f idle breathe 01.max

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L49), [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L12), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L12)

### [Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_02.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_02.max.fbx)

f idle breathe 02.max

- Referenziert von [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L13)

### [Assets/_Project/Animations/Rocketbox/Clips/f_idle_look_around_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_look_around_01.max.fbx)

f idle look around 01.max

- Referenziert von [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L13)

### [Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller)

EVA BaseAnimator

- Verweist auf [f_gestic_listen_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_neutral_01.max.fbx) (Unity GUID, Z. 330), [f_gestic_talk_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_neutral_01.max.fbx) (Unity GUID, Z. 23), [f_gestic_thoughtful_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_thoughtful_01.max.fbx) (Unity GUID, Z. 75), [f_idle_breathe_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx) (Unity GUID, Z. 49), [FemaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleLeft.anim) (Unity GUID, Z. 192), [FemaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleRight.anim) (Unity GUID, Z. 132), [MaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleLeft.anim) (Unity GUID, Z. 278), [MaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleRight.anim) (Unity GUID, Z. 218)
- Referenziert von [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController#L10), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController#L10), [EVA_NeutralProfessional.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_NeutralProfessional.overrideController#L10)

### [Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController)

EVA Expressive

- Verweist auf [f_gestic_listen_excited_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_excited_01.max.fbx) (Unity GUID, Z. 15), [f_gestic_listen_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_neutral_01.max.fbx) (Unity GUID, Z. 14), [f_gestic_talk_excited_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_excited_01.max.fbx) (Unity GUID, Z. 17), [f_gestic_talk_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_neutral_01.max.fbx) (Unity GUID, Z. 16), [f_idle_breathe_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx) (Unity GUID, Z. 12), [f_idle_look_around_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_look_around_01.max.fbx) (Unity GUID, Z. 13), [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller) (Unity GUID, Z. 10)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L825), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L764)

### [Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController)

EVA FriendlyRelaxed

- Verweist auf [f_gestic_listen_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_neutral_01.max.fbx) (Unity GUID, Z. 14), [f_gestic_listen_relaxed_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_listen_relaxed_01.max.fbx) (Unity GUID, Z. 15), [f_gestic_talk_neutral_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_neutral_01.max.fbx) (Unity GUID, Z. 16), [f_gestic_talk_relaxed_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_gestic_talk_relaxed_01.max.fbx) (Unity GUID, Z. 17), [f_idle_breathe_01.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_01.max.fbx) (Unity GUID, Z. 12), [f_idle_breathe_02.max.fbx](Assets/_Project/Animations/Rocketbox/Clips/f_idle_breathe_02.max.fbx) (Unity GUID, Z. 13), [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller) (Unity GUID, Z. 10)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L517), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L494)

### [Assets/_Project/Animations/Rocketbox/Controllers/EVA_NeutralProfessional.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_NeutralProfessional.overrideController)

EVA NeutralProfessional

- Verweist auf [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller) (Unity GUID, Z. 10)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L823), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L762)

### [Assets/_Project/Animations/Rocketbox/Turning/FemaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleLeft.anim)

FemaleLeft

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L192), [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset#L15)

### [Assets/_Project/Animations/Rocketbox/Turning/FemaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleRight.anim)

FemaleRight

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L132), [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset#L16)

### [Assets/_Project/Animations/Rocketbox/Turning/MaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleLeft.anim)

MaleLeft

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L278), [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset#L17)

### [Assets/_Project/Animations/Rocketbox/Turning/MaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleRight.anim)

MaleRight

- Referenziert von [EVA_BaseAnimator.controller](Assets/_Project/Animations/Rocketbox/Controllers/EVA_BaseAnimator.controller#L218), [EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset#L18)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_body.mat)

f018 body

- Verweist auf [f018_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_color.tga) (Unity GUID, Z. 44), [f018_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_normal.tga) (Unity GUID, Z. 48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_head.mat)

f018 head

- Verweist auf [f018_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_color.tga) (Unity GUID, Z. 30), [f018_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_normal.tga) (Unity GUID, Z. 34)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_opacity.mat)

f018 opacity

- Verweist auf [f018_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_opacity_color.tga) (Unity GUID, Z. 46)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Models/Female_Adult_15_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Models/Female_Adult_15_facial.fbx)

Female Adult 15 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L675), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L647)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_color.tga)

f018 body color

- Referenziert von [f018_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_body.mat#L44)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_body_normal.tga)

f018 body normal

- Referenziert von [f018_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_body.mat#L48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_color.tga)

f018 head color

- Referenziert von [f018_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_head.mat#L30)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_head_normal.tga)

f018 head normal

- Referenziert von [f018_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_head.mat#L34)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Textures/f018_opacity_color.tga)

f018 opacity color

- Referenziert von [f018_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Materials/f018_opacity.mat#L46)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_body.mat)

f010 body

- Verweist auf [f010_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_color.tga) (Unity GUID, Z. 44), [f010_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_normal.tga) (Unity GUID, Z. 48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_head.mat)

f010 head

- Verweist auf [f010_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_color.tga) (Unity GUID, Z. 43), [f010_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_normal.tga) (Unity GUID, Z. 47)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_opacity.mat)

f010 opacity

- Verweist auf [f010_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_opacity_color.tga) (Unity GUID, Z. 46)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Models/Female_Party_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Models/Female_Party_01_facial.fbx)

Female Party 01 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L124), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L124)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_color.tga)

f010 body color

- Referenziert von [f010_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_body.mat#L44)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_body_normal.tga)

f010 body normal

- Referenziert von [f010_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_body.mat#L48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_color.tga)

f010 head color

- Referenziert von [f010_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_head.mat#L43)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_head_normal.tga)

f010 head normal

- Referenziert von [f010_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_head.mat#L47)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Textures/f010_opacity_color.tga)

f010 opacity color

- Referenziert von [f010_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Materials/f010_opacity.mat#L46)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_body.mat)

m006 body

- Verweist auf [m006_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_color.tga) (Unity GUID, Z. 31), [m006_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_normal.tga) (Unity GUID, Z. 35)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_head.mat)

m006 head

- Verweist auf [m006_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_color.tga) (Unity GUID, Z. 30), [m006_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_normal.tga) (Unity GUID, Z. 34)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_opacity.mat)

m006 opacity

- Verweist auf [m006_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_opacity_color.tga) (Unity GUID, Z. 33)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Models/Male_Adult_04_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Models/Male_Adult_04_facial.fbx)

Male Adult 04 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L458), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L435)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_color.tga)

m006 body color

- Referenziert von [m006_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_body.mat#L31)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_body_normal.tga)

m006 body normal

- Referenziert von [m006_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_body.mat#L35)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_color.tga)

m006 head color

- Referenziert von [m006_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_head.mat#L30)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_head_normal.tga)

m006 head normal

- Referenziert von [m006_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_head.mat#L34)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Textures/m006_opacity_color.tga)

m006 opacity color

- Referenziert von [m006_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Materials/m006_opacity.mat#L33)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_body.mat)

m024 body

- Verweist auf [m024_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_color.tga) (Unity GUID, Z. 31), [m024_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_normal.tga) (Unity GUID, Z. 35)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_head.mat)

m024 head

- Verweist auf [m024_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_color.tga) (Unity GUID, Z. 43), [m024_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_normal.tga) (Unity GUID, Z. 47)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_opacity.mat)

m024 opacity

- Verweist auf [m024_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_opacity_color.tga) (Unity GUID, Z. 33)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Models/Male_Adult_10_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Models/Male_Adult_10_facial.fbx)

Male Adult 10 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L129), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L129)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_color.tga)

m024 body color

- Referenziert von [m024_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_body.mat#L31)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_body_normal.tga)

m024 body normal

- Referenziert von [m024_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_body.mat#L35)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_color.tga)

m024 head color

- Referenziert von [m024_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_head.mat#L43)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_head_normal.tga)

m024 head normal

- Referenziert von [m024_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_head.mat#L47)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Textures/m024_opacity_color.tga)

m024 opacity color

- Referenziert von [m024_opacity.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Materials/m024_opacity.mat#L33)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_body.mat)

m019 body

- Verweist auf [m019_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_color.tga) (Unity GUID, Z. 44), [m019_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_normal.tga) (Unity GUID, Z. 48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_head.mat)

m019 head

- Verweist auf [m019_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_color.tga) (Unity GUID, Z. 43), [m019_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_normal.tga) (Unity GUID, Z. 47)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Models/Male_Adult_16_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Models/Male_Adult_16_facial.fbx)

Male Adult 16 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L572), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L544)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_color.tga)

m019 body color

- Referenziert von [m019_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_body.mat#L44)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_body_normal.tga)

m019 body normal

- Referenziert von [m019_body.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_body.mat#L48)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_color.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_color.tga)

m019 head color

- Referenziert von [m019_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_head.mat#L43)

### [Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_normal.tga](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Textures/m019_head_normal.tga)

m019 head normal

- Referenziert von [m019_head.mat](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Materials/m019_head.mat#L47)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_body.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_body.mat)

f001 body

- Verweist auf [f001_body_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_color.tga) (Unity GUID, Z. 44), [f001_body_normal.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_normal.tga) (Unity GUID, Z. 48)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_head.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_head.mat)

f001 head

- Verweist auf [f001_head_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_color.tga) (Unity GUID, Z. 43), [f001_head_normal.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_normal.tga) (Unity GUID, Z. 47)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_opacity.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_opacity.mat)

f001 opacity

- Verweist auf [f001_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_opacity_color.tga) (Unity GUID, Z. 46)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Models/Female_Adult_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Models/Female_Adult_01_facial.fbx)

Female Adult 01 facial

- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L767), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L706)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_color.tga)

f001 body color

- Referenziert von [f001_body.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_body.mat#L44)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_normal.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_body_normal.tga)

f001 body normal

- Referenziert von [f001_body.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_body.mat#L48)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_color.tga)

f001 head color

- Referenziert von [f001_head.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_head.mat#L43)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_normal.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_head_normal.tga)

f001 head normal

- Referenziert von [f001_head.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_head.mat#L47)

### [Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_opacity_color.tga](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Textures/f001_opacity_color.tga)

f001 opacity color

- Referenziert von [f001_opacity.mat](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Materials/f001_opacity.mat#L46)

## Projekt & Setup · Projektdateien

### [Assets/InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions)

InputSystem Actions

- Referenziert von [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset#L12)

### [Assets/Settings/DefaultVolumeProfile.asset](Assets/Settings/DefaultVolumeProfile.asset)

DefaultVolumeProfile

- Referenziert von [UniversalRenderPipelineGlobalSettings.asset](Assets/Settings/UniversalRenderPipelineGlobalSettings.asset#L349)

### [Assets/Settings/Mobile_RPAsset.asset](Assets/Settings/Mobile_RPAsset.asset)

Mobile RPAsset

- Verweist auf [Mobile_Renderer.asset](Assets/Settings/Mobile_Renderer.asset) (Unity GUID, Z. 20), [SampleSceneProfile.asset](Assets/Settings/SampleSceneProfile.asset) (Unity GUID, Z. 95)
- Referenziert von [QualitySettings.asset](ProjectSettings/QualitySettings.asset#L50)

### [Assets/Settings/Mobile_Renderer.asset](Assets/Settings/Mobile_Renderer.asset)

Mobile Renderer

- Referenziert von [Mobile_RPAsset.asset](Assets/Settings/Mobile_RPAsset.asset#L20)

### [Assets/Settings/PC_RPAsset.asset](Assets/Settings/PC_RPAsset.asset)

PC RPAsset

- Verweist auf [PC_Renderer.asset](Assets/Settings/PC_Renderer.asset) (Unity GUID, Z. 20), [SampleSceneProfile.asset](Assets/Settings/SampleSceneProfile.asset) (Unity GUID, Z. 95)
- Referenziert von [GraphicsSettings.asset](ProjectSettings/GraphicsSettings.asset#L40), [QualitySettings.asset](ProjectSettings/QualitySettings.asset#L104)

### [Assets/Settings/PC_Renderer.asset](Assets/Settings/PC_Renderer.asset)

PC Renderer

- Referenziert von [PC_RPAsset.asset](Assets/Settings/PC_RPAsset.asset#L20)

### [Assets/Settings/SampleSceneProfile.asset](Assets/Settings/SampleSceneProfile.asset)

SampleSceneProfile

- Referenziert von [Mobile_RPAsset.asset](Assets/Settings/Mobile_RPAsset.asset#L95), [PC_RPAsset.asset](Assets/Settings/PC_RPAsset.asset#L95), [Main.unity](Assets/_Project/Scenes/Main.unity#L722), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L683)

### [Assets/Settings/UniversalRenderPipelineGlobalSettings.asset](Assets/Settings/UniversalRenderPipelineGlobalSettings.asset)

UniversalRenderPipelineGlobalSettings

- Verweist auf [DefaultVolumeProfile.asset](Assets/Settings/DefaultVolumeProfile.asset) (Unity GUID, Z. 349)
- Referenziert von [GraphicsSettings.asset](ProjectSettings/GraphicsSettings.asset#L61)

### [Assets/XR/Loaders/OpenXRLoader.asset](Assets/XR/Loaders/OpenXRLoader.asset)

OpenXRLoader

- Referenziert von [XRGeneralSettingsPerBuildTarget.asset](Assets/XR/XRGeneralSettingsPerBuildTarget.asset#L48)

### [Assets/XR/Settings/OpenXRPackageSettings.asset](Assets/XR/Settings/OpenXRPackageSettings.asset)

OpenXRPackageSettings

- Referenziert von [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset#L14)

### [Assets/XR/XRGeneralSettingsPerBuildTarget.asset](Assets/XR/XRGeneralSettingsPerBuildTarget.asset)

XRGeneralSettingsPerBuildTarget

- Verweist auf [OpenXRLoader.asset](Assets/XR/Loaders/OpenXRLoader.asset) (Unity GUID, Z. 48)
- Referenziert von [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset#L13)

### [Packages/manifest.json](Packages/manifest.json)

Direkte Unity-Abhängigkeiten einschließlich NativeWebSocket und OpenXR

### [Packages/packages-lock.json](Packages/packages-lock.json)

Aufgelöste Unity-Paketversionen

### [ProjectSettings/AudioManager.asset](ProjectSettings/AudioManager.asset)

AudioManager

### [ProjectSettings/ClusterInputManager.asset](ProjectSettings/ClusterInputManager.asset)

ClusterInputManager

### [ProjectSettings/DynamicsManager.asset](ProjectSettings/DynamicsManager.asset)

DynamicsManager

### [ProjectSettings/EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset)

Build-Szenen und Verweise auf Input und XR

- Verweist auf [InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions) (Unity GUID, Z. 12), [OpenXRPackageSettings.asset](Assets/XR/Settings/OpenXRPackageSettings.asset) (Unity GUID, Z. 14), [XRGeneralSettingsPerBuildTarget.asset](Assets/XR/XRGeneralSettingsPerBuildTarget.asset) (Unity GUID, Z. 13), [Main.unity](Assets/_Project/Scenes/Main.unity) (Unity GUID, Z. 10)

### [ProjectSettings/EditorSettings.asset](ProjectSettings/EditorSettings.asset)

EditorSettings

### [ProjectSettings/GraphicsSettings.asset](ProjectSettings/GraphicsSettings.asset)

GraphicsSettings

- Verweist auf [PC_RPAsset.asset](Assets/Settings/PC_RPAsset.asset) (Unity GUID, Z. 40), [UniversalRenderPipelineGlobalSettings.asset](Assets/Settings/UniversalRenderPipelineGlobalSettings.asset) (Unity GUID, Z. 61)

### [ProjectSettings/InputManager.asset](ProjectSettings/InputManager.asset)

InputManager

### [ProjectSettings/MemorySettings.asset](ProjectSettings/MemorySettings.asset)

MemorySettings

### [ProjectSettings/MultiplayerManager.asset](ProjectSettings/MultiplayerManager.asset)

MultiplayerManager

### [ProjectSettings/NavMeshAreas.asset](ProjectSettings/NavMeshAreas.asset)

NavMeshAreas

### [ProjectSettings/PackageManagerSettings.asset](ProjectSettings/PackageManagerSettings.asset)

PackageManagerSettings

### [ProjectSettings/Physics2DSettings.asset](ProjectSettings/Physics2DSettings.asset)

Physics2DSettings

### [ProjectSettings/PresetManager.asset](ProjectSettings/PresetManager.asset)

PresetManager

### [ProjectSettings/ProjectSettings.asset](ProjectSettings/ProjectSettings.asset)

ProjectSettings

### [ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt)

Unity-Editorversion

### [ProjectSettings/QualitySettings.asset](ProjectSettings/QualitySettings.asset)

QualitySettings

- Verweist auf [Mobile_RPAsset.asset](Assets/Settings/Mobile_RPAsset.asset) (Unity GUID, Z. 50), [PC_RPAsset.asset](Assets/Settings/PC_RPAsset.asset) (Unity GUID, Z. 104)

### [ProjectSettings/SceneTemplateSettings.json](ProjectSettings/SceneTemplateSettings.json)

SceneTemplateSettings

### [ProjectSettings/ShaderGraphSettings.asset](ProjectSettings/ShaderGraphSettings.asset)

ShaderGraphSettings

### [ProjectSettings/TagManager.asset](ProjectSettings/TagManager.asset)

TagManager

### [ProjectSettings/TimeManager.asset](ProjectSettings/TimeManager.asset)

TimeManager

### [ProjectSettings/URPProjectSettings.asset](ProjectSettings/URPProjectSettings.asset)

URPProjectSettings

### [ProjectSettings/UnityConnectSettings.asset](ProjectSettings/UnityConnectSettings.asset)

UnityConnectSettings

### [ProjectSettings/VFXManager.asset](ProjectSettings/VFXManager.asset)

VFXManager

### [ProjectSettings/VersionControlSettings.asset](ProjectSettings/VersionControlSettings.asset)

VersionControlSettings

### [ProjectSettings/XRSettings.asset](ProjectSettings/XRSettings.asset)

XRSettings

## Sprachdienst · Projektdateien

### [Backend/requirements.txt](Backend/requirements.txt)

Versionsvorgaben für die jeweilige Python-Umgebung

- Referenziert von [setup_backend.ps1](Backend/setup_backend.ps1#L14)

## Szenen & Ressourcen · Projektdateien

### [Assets/_Project/Prefabs/EVA.prefab](Assets/_Project/Prefabs/EVA.prefab)

Serialisierte Unity-Vorlage mit Verbindung und Mikrofon

- Verweist auf [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Unity GUID, Z. 76), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Unity GUID, Z. 125)
- Referenziert von [Main.unity](Assets/_Project/Scenes/Main.unity#L532), [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity#L701)

### [Assets/_Project/Resources/EVAControlSettings.asset](Assets/_Project/Resources/EVAControlSettings.asset)

Gespeicherter Modus und Panelwerte

- Verweist auf [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs) (Unity GUID, Z. 12)
- Referenziert von [EVAControlSetup.cs](Assets/Editor/EVAControlSetup.cs#L26), [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs#L24)

### [Assets/_Project/Resources/EVATurnAnimations.asset](Assets/_Project/Resources/EVATurnAnimations.asset)

Zuordnung der Drehclips

- Verweist auf [FemaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleLeft.anim) (Unity GUID, Z. 15), [FemaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/FemaleRight.anim) (Unity GUID, Z. 16), [MaleLeft.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleLeft.anim) (Unity GUID, Z. 17), [MaleRight.anim](Assets/_Project/Animations/Rocketbox/Turning/MaleRight.anim) (Unity GUID, Z. 18), [EVATurnAnimationLibrary.cs](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs) (Unity GUID, Z. 12)
- Referenziert von [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs#L38)

### [Assets/_Project/Resources/EVAVRPointer.mat](Assets/_Project/Resources/EVAVRPointer.mat)

EVAVRPointer

- Verweist auf [EVAVRPointer.shader](Assets/_Project/Scripts/VR/EVAVRPointer.shader) (Unity GUID, Z. 11)
- Referenziert von [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs#L296)

### [Assets/_Project/Scenes/Main.unity](Assets/_Project/Scenes/Main.unity)

Build-Szene für Gespräche am Desktop und in PC VR

- Verweist auf [SampleSceneProfile.asset](Assets/Settings/SampleSceneProfile.asset) (Unity GUID, Z. 722), [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController) (Unity GUID, Z. 825), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController) (Unity GUID, Z. 517), [EVA_NeutralProfessional.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_NeutralProfessional.overrideController) (Unity GUID, Z. 823), [Female_Adult_15_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Models/Female_Adult_15_facial.fbx) (Unity GUID, Z. 675), [Female_Party_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Models/Female_Party_01_facial.fbx) (Unity GUID, Z. 124), [Male_Adult_04_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Models/Male_Adult_04_facial.fbx) (Unity GUID, Z. 458), [Male_Adult_10_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Models/Male_Adult_10_facial.fbx) (Unity GUID, Z. 129), [Male_Adult_16_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Models/Male_Adult_16_facial.fbx) (Unity GUID, Z. 572), [Female_Adult_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Models/Female_Adult_01_facial.fbx) (Unity GUID, Z. 767), [EVA.prefab](Assets/_Project/Prefabs/EVA.prefab) (Unity GUID, Z. 532), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Unity GUID, Z. 817), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Unity GUID, Z. 779), [EVABlinkController.cs](Assets/_Project/Scripts/Animation/EVABlinkController.cs) (Unity GUID, Z. 1297), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs) (Unity GUID, Z. 878), [EVARocketboxHeadAxes.cs](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs) (Unity GUID, Z. 559), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs) (Unity GUID, Z. 1317), [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs) (Unity GUID, Z. 986), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs) (Unity GUID, Z. 1036), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs) (Unity GUID, Z. 158), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs) (Unity GUID, Z. 752), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs) (Unity GUID, Z. 686), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs) (Unity GUID, Z. 1490)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L7), [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset#L10)

### [Assets/_Project/Scenes/MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity)

Getrennte Desktop-Szene für Kamera und Playback

- Verweist auf [SampleSceneProfile.asset](Assets/Settings/SampleSceneProfile.asset) (Unity GUID, Z. 683), [EVA_Expressive.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_Expressive.overrideController) (Unity GUID, Z. 764), [EVA_FriendlyRelaxed.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_FriendlyRelaxed.overrideController) (Unity GUID, Z. 494), [EVA_NeutralProfessional.overrideController](Assets/_Project/Animations/Rocketbox/Controllers/EVA_NeutralProfessional.overrideController) (Unity GUID, Z. 762), [Female_Adult_15_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Adult_15/Models/Female_Adult_15_facial.fbx) (Unity GUID, Z. 647), [Female_Party_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Female_Party_01/Models/Female_Party_01_facial.fbx) (Unity GUID, Z. 124), [Male_Adult_04_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_04/Models/Male_Adult_04_facial.fbx) (Unity GUID, Z. 435), [Male_Adult_10_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_10/Models/Male_Adult_10_facial.fbx) (Unity GUID, Z. 129), [Male_Adult_16_facial.fbx](Assets/_Project/Avatars/Rocketbox/AppearanceOptions/Male_Adult_16/Models/Male_Adult_16_facial.fbx) (Unity GUID, Z. 544), [Female_Adult_01_facial.fbx](Assets/_Project/Avatars/Rocketbox/Female_Adult_01/Models/Female_Adult_01_facial.fbx) (Unity GUID, Z. 706), [EVA.prefab](Assets/_Project/Prefabs/EVA.prefab) (Unity GUID, Z. 701), [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs) (Unity GUID, Z. 756), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs) (Unity GUID, Z. 718), [EVABlinkController.cs](Assets/_Project/Scripts/Animation/EVABlinkController.cs) (Unity GUID, Z. 1277), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs) (Unity GUID, Z. 817), [EVARocketboxHeadAxes.cs](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs) (Unity GUID, Z. 531), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs) (Unity GUID, Z. 1297), [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs) (Unity GUID, Z. 838), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs) (Unity GUID, Z. 850), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs) (Unity GUID, Z. 1455), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs) (Unity GUID, Z. 892), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs) (Unity GUID, Z. 869), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs) (Unity GUID, Z. 1516)
- Referenziert von [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs#L8), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs#L15), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs#L26), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs#L13)
