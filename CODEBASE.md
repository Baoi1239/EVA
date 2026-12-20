# EVA · Wegweiser durch die Codebasis

[Interaktiver Dateigraph](codebase.html) · [Durchsuchbarer Abhängigkeitsindex](CODEBASE-INDEX.md) · [Installation](README.md) · [Kamera und Kalibrierung](Mirroring/README.md)

Alle Pfade gelten ab der EVA-Wurzel. Die Dateinamen der Tabelle lassen sich im Index oder im Graphen suchen. Beginne links und prüfe vor Änderungen die Gegenstellen rechts.

<!-- EVA:AUTO:START -->
## Aktueller Quellstand

189 Dateien · 61 Quell- und Skriptdateien · 302 Verweise · Stand 266d53b5ea43

- **Audio (2)** · [MicrophoneCapture.cs](Assets/_Project/Scripts/Audio/MicrophoneCapture.cs), [StreamingAudioPlayer.cs](Assets/_Project/Scripts/Audio/StreamingAudioPlayer.cs)
- **Avatar (7)** · [EVAAnimationController.cs](Assets/_Project/Scripts/Animation/EVAAnimationController.cs), [EVAAppearanceController.cs](Assets/_Project/Scripts/Animation/EVAAppearanceController.cs), [EVABlinkController.cs](Assets/_Project/Scripts/Animation/EVABlinkController.cs), [EVAGazeController.cs](Assets/_Project/Scripts/Animation/EVAGazeController.cs), [EVARocketboxHeadAxes.cs](Assets/_Project/Scripts/Animation/EVARocketboxHeadAxes.cs), [EVATurnAnimationLibrary.cs](Assets/_Project/Scripts/Animation/EVATurnAnimationLibrary.cs), [EVAVisemeController.cs](Assets/_Project/Scripts/Animation/EVAVisemeController.cs)
- **Gespräch & UI (12)** · [EVAControlSettings.cs](Assets/_Project/Scripts/EVAControlSettings.cs), [EVAConversationDisplay.cs](Assets/_Project/Scripts/EVAConversationDisplay.cs), [EVADesktopController.cs](Assets/_Project/Scripts/EVADesktopController.cs), [EVAInterfaceTheme.cs](Assets/_Project/Scripts/EVAInterfaceTheme.cs), [EVALoadingOverlay.cs](Assets/_Project/Scripts/EVALoadingOverlay.cs), [EVASelectionMenu.cs](Assets/_Project/Scripts/EVASelectionMenu.cs), [EVASelectionPreviewIcon.cs](Assets/_Project/Scripts/EVASelectionPreviewIcon.cs), [EVAStableTranscript.cs](Assets/_Project/Scripts/EVAStableTranscript.cs), [EVASystemLauncher.cs](Assets/_Project/Scripts/EVASystemLauncher.cs), [EVAWordStream.cs](Assets/_Project/Scripts/EVAWordStream.cs), [BackendConnection.cs](Assets/_Project/Scripts/Networking/BackendConnection.cs), [EVAStateController.cs](Assets/_Project/Scripts/State/EVAStateController.cs)
- **Handbücher (1)** · [build.ps1](Documentation_EN/build.ps1)
- **Kameradienst (5)** · [person_tracker.py](Mirroring/person_tracker.py), [pose_preview.py](Mirroring/pose_preview.py), [pose_quality.py](Mirroring/pose_quality.py), [pose_server.py](Mirroring/pose_server.py), [setup_mirroring.ps1](Mirroring/setup_mirroring.ps1)
- **PC VR (4)** · [EVAVRController.cs](Assets/_Project/Scripts/VR/EVAVRController.cs), [EVAVRPanelAnchor.cs](Assets/_Project/Scripts/VR/EVAVRPanelAnchor.cs), [EVAVRPointer.cs](Assets/_Project/Scripts/VR/EVAVRPointer.cs), [EVAVRPointer.shader](Assets/_Project/Scripts/VR/EVAVRPointer.shader)
- **Projekt & Setup (1)** · [setup_eva.ps1](setup_eva.ps1)
- **Spiegelung (9)** · [EVAHandMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAHandMirroring.cs), [EVALowerBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVALowerBodyMirroring.cs), [EVAMirroringDemoUI.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringDemoUI.cs), [EVAMirroringSnapshot.cs](Assets/_Project/Scripts/Mirroring/EVAMirroringSnapshot.cs), [EVAOneEuro.cs](Assets/_Project/Scripts/Mirroring/EVAOneEuro.cs), [EVAPoseContinuity.cs](Assets/_Project/Scripts/Mirroring/EVAPoseContinuity.cs), [EVAPoseDiagram.cs](Assets/_Project/Scripts/Mirroring/EVAPoseDiagram.cs), [EVAPoseReceiver.cs](Assets/_Project/Scripts/Mirroring/EVAPoseReceiver.cs), [EVAUpperBodyMirroring.cs](Assets/_Project/Scripts/Mirroring/EVAUpperBodyMirroring.cs)
- **Sprachdienst (8)** · [cuda_runtime.py](Backend/cuda_runtime.py), [download_backend_models.py](Backend/download_backend_models.py), [live_transcription.py](Backend/live_transcription.py), [piper_compat.py](Backend/piper_compat.py), [server.py](Backend/server.py), [setup_backend.ps1](Backend/setup_backend.ps1), [verify_backend.py](Backend/verify_backend.py), [voice_config.py](Backend/voice_config.py)
- **Tracking-Tests (4)** · [test_hand_matcher.py](Mirroring/test_hand_matcher.py), [test_person_tracker.py](Mirroring/test_person_tracker.py), [test_pose_quality.py](Mirroring/test_pose_quality.py), [test_pose_service.py](Mirroring/test_pose_service.py)
- **Unity-Editor (8)** · [EVAControlSetup.cs](Assets/Editor/EVAControlSetup.cs), [EVARocketboxAppearanceImporter.cs](Assets/Editor/EVARocketboxAppearanceImporter.cs), [EVAMirroringDemoBuilder.cs](Assets/_Project/Editor/EVAMirroringDemoBuilder.cs), [EVAMirroringRigCheck.cs](Assets/_Project/Editor/EVAMirroringRigCheck.cs), [EVAXRProjectSetup.cs](Assets/_Project/Editor/EVAXRProjectSetup.cs), [LowerPlaybackCheck.cs](Assets/_Project/Editor/LowerPlaybackCheck.cs), [MirroringPlayCheck.cs](Assets/_Project/Editor/MirroringPlayCheck.cs), [WristPlaybackCheck.cs](Assets/_Project/Editor/WristPlaybackCheck.cs)

<!-- EVA:AUTO:END -->

## Wo ändere ich was?

| Aufgabe | Einstieg | Zusammenhänge und Prüfung |
| --- | --- | --- |
| Start, Ladebildschirm, Prozessende | EVASystemLauncher.cs, EVALoadingOverlay.cs | BackendConnection.cs und server.py. Zweimal Play starten und stoppen, bis server.ready und Menü erscheinen. Bereits laufende Dienste müssen erhalten bleiben. |
| Sprachprotokoll und Verbindungsfehler | BackendConnection.cs, server.py | handle_connection und HandleMessage gemeinsam prüfen. JSON, Binärdaten, Protokollversion und Meldungen bei Abbruch mit MicrophoneCapture.cs abgleichen. |
| Mikrofon, Push-to-talk und Unterbrechung | MicrophoneCapture.cs | StreamingAudioPlayer.cs, EVAStateController.cs und server.py. B bzw. rechte A-Taste halten, loslassen und eine laufende Antwort unterbrechen. Auch die serialisierten Werte in Main.unity prüfen. |
| Spracherkennung und Live-Transkript | live_transcription.py, server.py | transcribe_source, EVAStableTranscript.cs und EVAConversationDisplay.cs. Teiltexte, Revision, finale Fassung und schnellen Sitzungswechsel testen. |
| Persönlichkeit, Prompt und Gedächtnis | server.py | SYSTEM_PROMPT, build_language_locked_user_message, trim_conversation_history und stream_ollama_response. Folgefrage in beiden Sprachen prüfen. Der Animationsstil ändert nur die Bewegung. |
| Sprache, Stimmen und Hörprobe | voice_config.py, EVASelectionMenu.cs | server.py, MicrophoneCapture.cs, download_backend_models.py und verify_backend.py. Vorschau abbrechen, Stimme wählen, Gespräch starten und Samplerate pro Profil prüfen. |
| Sprachsynthese, Audiopuffer und Lippen | server.py, StreamingAudioPlayer.cs, EVAVisemeController.cs | synthesize_phrase, build_viseme_timeline und piper_compat.py. Langsame und schnelle Stimmen mit Pausen sowie Ende und Abbruch der Wiedergabe prüfen. |
| Auswahlmenü, Farben und Symbole | EVASelectionMenu.cs, EVAInterfaceTheme.cs | EVASelectionPreviewIcon.cs, EVALoadingOverlay.cs und EVAConversationDisplay.cs. Auswahl speichern, Menü erneut öffnen und sowohl Maus als auch VR prüfen. |
| Textfenster, Wortanzeige und Untertitel | EVAConversationDisplay.cs, EVAWordStream.cs | EVAStableTranscript.cs und EVAVRPanelAnchor.cs. T bzw. linkes X, Verschieben, Skalieren und das letzte Wort nach Abschluss prüfen. |
| Desktop, Kamerafahrt und Steuerungsmodus | EVADesktopController.cs, EVAControlSettings.cs | EVAControlSetup.cs und EVAControlSettings.asset. Modus vor Play wählen, Bewegung und Maussperre in Start, Menü und Gespräch prüfen. |
| Quest, OpenXR und VR-Panels | EVAVRController.cs, EVAVRPanelAnchor.cs, EVAVRPointer.cs | EVAXRProjectSetup.cs, EVAControlSettings.asset, EVAVRPointer.mat und EVAVRPointer.shader. Link starten, Menü bedienen, drehen und mit Y neu platzieren. |
| Avatar wechseln oder ergänzen | EVAAppearanceController.cs, EVARocketboxAppearanceImporter.cs | AppearanceNames, Indexgrenzen und Referenzen in Main.unity, EVASelectionMenu.cs und EVAAnimationController.cs prüfen. Gesicht, Blinzeln, Lippen und Skelett nach jedem Wechsel kontrollieren. |
| Gesprächszustände, Gesten und Stile | EVAStateController.cs, EVAAnimationController.cs | EVA_BaseAnimator.controller und die drei Override-Controller. Idle, Listening, Thinking und Speaking samt Abbruch durchlaufen. |
| Blick, Kopf, Drehung und Blinzeln | EVAGazeController.cs, EVABlinkController.cs | EVARocketboxHeadAxes.cs, EVATurnAnimationLibrary.cs und EVATurnAnimations.asset. Seitenwechsel und Kopfhaltung mit mehreren Modellen in Main.unity testen. |
| Kamera, Zielperson und Vorschau | pose_server.py, person_tracker.py, pose_preview.py | CaptureWorker, Handzeichen, kurz verdeckte Hüfte, Mehrdeutigkeit und Neuwahl mit test_person_tracker.py prüfen. Bei --preview nur den aktuellen Terminal-Link verwenden und Zugriffe ohne Sitzung prüfen. |
| Posequalität, Verzögerung und Ausfälle | pose_quality.py, EVAPoseContinuity.cs | EVAPoseReceiver.cs und EVAMirroringSnapshot.cs. test_pose_quality.py, LowerPlaybackCheck.cs und MirroringPlayCheck.cs verwenden. 150 ms Anzeige und 250 ms Messabstand getrennt prüfen. |
| Pose-Protokoll, Replay und Zeitstempel | pose_server.py, EVAPoseReceiver.cs | PoseService, PlaybackWorker und JsonlReplayWorker mit test_pose_service.py prüfen. Lokale Anmeldung, start/stop, getrennte Aufnahmen, Streaming, Sequenz und Wiederverbindung testen. |
| Play-Modus mit langsamer Kamera | MirroringPlayCheck.cs, test_pose_service.py | Synthetischen Testdienst mit --unity-fixture starten. EVAMirroringDemoUI.cs, EVAPoseReceiver.cs und alle drei Bewegungssteuerungen bei Ausfall, manuellem Neustart, 5 Hz, verdeckter Hüfte und Personenwechsel prüfen. |
| Spiegelrichtung, Arme, Rumpf und Kopf | EVAUpperBodyMirroring.cs | EVAOneEuro.cs und EVAPoseDiagram.cs. Nach Kalibrierung rechten Arm heben, EVAs linken Arm und beide Skelettansichten vergleichen. |
| Hüfte, Beine, Fußkontakt und Knie | EVALowerBodyMirroring.cs | EVAUpperBodyMirroring.cs und LowerPlaybackCheck.cs. Stand kalibrieren, Kniebeuge und Knieheben bei 0, 50 und 100 Prozent prüfen. |
| Hände, Finger und Handgelenke | EVAHandMirroring.cs, pose_server.py | HandMatcher, EVAOneEuro.cs, test_hand_matcher.py und WristPlaybackCheck.cs. Hand öffnen, drehen, verdecken und wieder zeigen. |
| Demo, Regler und Skelettansicht | EVAMirroringDemoUI.cs, EVAPoseDiagram.cs | MirroringDemo.unity, EVAMirroringDemoBuilder.cs und EVAMirroringRigCheck.cs. Neu kalibrieren, Stärke und Glättung variieren, Overlay und Seitenansicht vergleichen. |
| Installation, GPU, Modelle und Pakete | setup_eva.ps1, setup_backend.ps1, setup_mirroring.ps1 | cuda_runtime.py, download_backend_models.py, verify_backend.py und beide requirements.txt prüfen. Unity-Pakete in Packages/manifest.json. Getrennte Python-Umgebungen beibehalten. |
| Unity-Build, Szenen und Grafik | EditorBuildSettings.asset, ProjectSettings.asset | ProjectVersion.txt, GraphicsSettings.asset und QualitySettings.asset. Build-Szene und URP-Verweise kontrollieren. Im Windows-Player den vorbereiteten Backend-Ordner neben der EXE prüfen. |
| Handbuch, Kurzreferenz und Setup-PDF | build.ps1, main.tex, setup_guide.tex, cheat_sheet.tex | Quellen unter Documentation_EN/sections und preamble.tex pflegen. Der Build erzeugt alle drei PDFs neu. |

## Zwei Szenen, ein Avatar

**Gespräch** · [Main.unity](Assets/_Project/Scenes/Main.unity) ist die aktivierte Build-Szene. Die ebenfalls lokal vorkommende Datei `Assets/Main.unity` ist kein Einstiegspunkt. Unity 6000.3.12f1 lädt Modus und Panelwerte aus [EVAControlSettings.asset](Assets/_Project/Resources/EVAControlSettings.asset). Manche Komponenten entstehen erst nach dem Laden über `RuntimeInitializeOnLoadMethod`, etwa Desktop- oder VR-Steuerung. Bei einem fehlenden UI-Element auch die Startbedingungen im Skript prüfen.

1. Der Launcher startet oder übernimmt Ollama auf Port 11434 und [Backend/server.py](Backend/server.py) auf Port 8765. Der Unity-Client wertet `server.ready` aus. Ein offener Port allein reicht nicht aus.
2. Die Aufnahme hält Sprache und Stimmprofil für den aktuellen Durchgang fest. Auf `audio.start` folgen PCM16 und `audio.end`. Live-Teiltexte sind vorläufig. Erst die finale Erkennung führt zur Antwort.
3. Whisper erkennt Sprache, Ollama liefert Text, Piper erzeugt Audio. `llm.token` speist die Wortanzeige. `tts.audio.start` enthält Metadaten für die Wiedergabe und Lippenbewegung. Die Hörprobe hat einen eigenen Nachrichtenweg über `voice.preview`.
4. Der State Controller verbindet Aufnahme, Serverereignisse und Wiedergabe mit dem Animator. Modelle liegen unter [Avatars](Assets/_Project/Avatars/Rocketbox), Clips und Controller unter [Animations](Assets/_Project/Animations/Rocketbox). Bei Problemen mit einem Modell die Bindungen des aktiven Animators und die zugehörigen .meta-GUIDs prüfen.

**Spiegelung** · [MirroringDemo.unity](Assets/_Project/Scenes/MirroringDemo.unity) läuft separat im Desktop-Modus. Der Builder legt die Szene nur an, wenn sie fehlt. Eine Änderung am Builder aktualisiert eine bestehende Szene daher nicht automatisch.

1. [Mirroring/pose_server.py](Mirroring/pose_server.py) liefert auf dem lokalen Port 8766 Kamera-, Replay- oder Referenzdaten. Unity liest den Schlüssel aus `%LOCALAPPDATA%\EVA\Mirroring\pose-8766.token`. Die optionale Browser-Vorschau hat einen separaten Sitzungslink. MediaPipe verarbeitet die Kamera lokal auf der CPU. Der Sprachdienst wird dafür nicht gebraucht.
2. Der Empfänger prüft Frames mit 33 Körperpunkten und optional 21 Punkten je Hand. Die Regionsmaske gibt Schultern und Hüften auch für das jeweilige sichtbare Gliedmaß frei. Bei Kamerafehlern gibt es bis zu drei automatische Wiederholungen, danach **Erneut starten**. Aufnahme- und Replayfehler erfordern direkt einen manuellen Neustart.
3. Die Ausführungsreihenfolge ist Unterkörper (195), Oberkörper (200), Hände (210). Das Diagramm kann bereits Handpunkte zeigen, bevor die Oberkörperkalibrierung die Fingerbewegung freigibt. Das gemeinsame Skelett kommt vom Animation Controller. In der Demo ist die automatische Blicksteuerung deaktiviert.

## Lokal prüfen

Ab EVA-Wurzel in PowerShell mit den jeweils eingerichteten Umgebungen ausführen. Für Installation und Hardware gelten [README](README.md) und [Backend-Setup](Backend/BACKEND_SETUP.md).

```powershell
# GPU, Abhängigkeiten und lokale Sprachmodelle
.\Backend\.venv\Scripts\python.exe Backend\verify_backend.py

# Automatische Tests des Pose-Dienstes
.\Mirroring\.venv\Scripts\python.exe -m unittest discover -s Mirroring -p "test_*.py" -v

# Separater Pose-Dienst für den Unity-Test ohne Webcam
.\Mirroring\.venv\Scripts\python.exe Mirroring\pose_server.py --playback
```

Der letzte Befehl läuft bis Strg+C. In Unity die passende Szene öffnen und Play starten. Für die echte Kamera den Dienst ohne `--playback` starten. Unity-Prüfungen sind u. a. `EVAMirroringDemoBuilder.ValidateForBatch`, `WristPlaybackCheck.Run` und `LowerPlaybackCheck.Run` mit der [beschriebenen JSON-Datei](Mirroring/README.md). Sprachtests mit Mikrofon, vollständiger Wiedergabe und Abbruch sowie VR am Headset gesondert durchführen.

Im vorliegenden Stand fehlen die in BACKEND_SETUP.md erwähnten `Backend/test_*.py` und `Backend/hardware_report.ps1`. Das vorhandene Preflight-Skript prüft die Umgebung. Es ersetzt keinen Gesprächstest. Die Versionslisten unter Documentation_EN/reference dokumentieren einen früheren Stand. Für die Installation gelten die Anforderungen in Backend und Mirroring.

Der zusätzliche [Play-Test](Assets/_Project/Editor/MirroringPlayCheck.cs) verbindet die echte Demo mit dem [synthetischen Testdienst](Mirroring/test_pose_service.py). Er benötigt einen isolierten Port und beendet den Editor selbst. Die [Testanleitung](Mirroring/README.md#automatische-prüfungen-ohne-kamera) beschreibt beide Befehle.

## Automatische Aktualisierung

Der lokale [Dateiwächter](tools/watch_codebase.py) prüft den Arbeitsbaum nach dem Speichern. Nach einer kurzen Ruhezeit erstellt er den Dateigraphen, die Versionsdatei für die Browseransicht, den Abhängigkeitsindex und den markierten Abschnitt dieses Wegweisers. Nur der Bereich zwischen den beiden EVA:AUTO-Kommentaren wird ersetzt. Aufgaben, Rollen und explizite Verbindungen über Prozessgrenzen bleiben redaktionell gepflegt. Fehlende Einstiegspunkte oder veraltete Verbindungen erscheinen als Prüfhinweise.

Ab der EVA-Wurzel mit Git und Python 3.11 unter Windows stehen folgende Befehle zur Verfügung.

| Befehl | Wirkung |
| --- | --- |
| `python tools/watch_codebase.py --status` | Status und letzte Meldung anzeigen |
| `python tools/watch_codebase.py --start` | Lokal im Hintergrund starten |
| `python tools/watch_codebase.py --stop` | Laufenden Wächter dieses Projekts beenden |
| `python tools/codebase.py --check` | Stand ohne Schreiben prüfen |
| `python tools/codebase.py` | Einmalig neu erzeugen |

Die Analyse nutzt die aktuellen Inhalte versionierter Dateien sowie neue, von Git nicht ignorierte Quell- und Projektdateien. Unity-Metadaten dienen der Auflösung von Referenzen. Lokale Umgebungen, Caches, Logs, KI-Modelle, die lokalen Werkzeuge unter tools und fremder Paketquellcode sind ausgenommen. Die lokale Kopie Assets/Main.unity bleibt bis zur Versionierung ausgeklammert. Der Graph zeigt statische Verweise und ausgewählte Laufzeitverbindungen. Reflexion, dynamische Objektwahl, aktive Komponenten und indirekte Ereignisketten lassen sich daraus allein nicht bestimmen.

Bei unvollständigem Python-Code bleibt der letzte gültige Stand erhalten. Nach dem nächsten Speichern versucht der Wächter es erneut. Bei einem Konflikt in einer Ausgabedatei zuerst den Git-Konflikt auflösen. Der Wächter führt weder git add noch einen Commit aus.
