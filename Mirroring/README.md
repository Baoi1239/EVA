# EVA in Unity spiegeln

Die Szene `Assets/_Project/Scenes/MirroringDemo.unity` spiegelt Kopf, Rumpf, Arme, Hände, Finger, Becken, Beine und Füße auf EVA. Rechts und links beziehen sich auf den jeweiligen Körper: Hebst du deinen rechten Arm, hebt EVA **ihren linken Arm**, im Game-Fenster auf der rechten Bildseite.

## Start mit Webcam

1. Öffne PowerShell im Projektordner `EVA\Mirroring`. Führe beim ersten Start und nach dem Update auf die Handerweiterung `.\setup_mirroring.ps1` aus; es lädt zusätzlich das Handmodell (Python 3.11, Windows x64).
2. Starte den lokalen Pose-Dienst und lasse das Terminal geöffnet.

   ```powershell
   .\.venv\Scripts\python.exe .\pose_server.py
   ```

3. Öffne in Unity 6000.3.12f1 die Szene `Assets/_Project/Scenes/MirroringDemo.unity`, wechsle zum **Game**-Fenster und drücke **Play**. Stelle dich frontal vor die Kamera. Für die Ganzkörperdemo müssen Kopf, beide Handgelenke und beide Füße einschließlich der Fußspitzen im Bild liegen.
4. Halte eine Hand eine Sekunde über der eigenen Schulter und senke sie anschließend. Bleibe für die Kalibrierung kurz aufrecht mit lockeren Armen stehen, bis unter dem Regler **EVA · Arm L · Arm R · Rumpf · Kopf** steht. Hebe dann die Arme einzeln und gemeinsam. Die Liste unter dem Regler zeigt die aktuell erkannten Regionen auf **EVAs** Seite.
5. Vergleiche dieselbe Bewegung bei **0 %** (Grundanimation), **50 %** (halbe Stärke) und **100 %** (volle berechnete Drehung). Der Regler gilt für alle Körperregionen. Jeder Start beginnt bei **70 %**.
6. Verdecke ein Handgelenk bei sichtbaren Schultern und sichtbarem Gesicht. Der zugehörige Arm blendet zur Grundanimation, die übrigen sichtbaren Regionen folgen weiter. Bei erneut sichtbarem Handgelenk setzt die Bewegung weich ein. Für eine neue Referenzhaltung drücke **Neu kalibrieren**.

Für die Beine bleibe nach der Oberkörperkalibrierung eine weitere Sekunde aufrecht und ruhig stehen. Sobald links und rechts **Bein + Fuß** erscheint, gehe in die Hocke, hebe ein Knie und rolle einen Fuß ab. Prüfe beim rechten Knieheben EVAs linken Fuß und den gegenüberliegenden Standfuß. **Neu kalibrieren** erfasst die Standhöhe erneut.

Für die Hände öffne und schließe beide Hände, strecke einzelne Finger aus und drehe die Handflächen. Die Finger brauchen im Bild genügend Platz und Licht; halte sie getrennt vom Körper. Ihre Erkennung beginnt unabhängig von der einsekündigen Körperkalibrierung. Fehlen einzelne Handmessungen bei weiter erkanntem Körper, hält EVA die letzte Handgelenkdrehung bis zu 120 ms. Bei längerem Ausfall blendet die Hand zur Grundanimation zurück. Die gemessene Handfläche gibt die räumliche Ausrichtung vor. EVA berücksichtigt dabei die Drehung, die der Unterarm bereits ausgeführt hat. Bei einem großen Richtungssprung wartet EVA auf eine zweite passende Messung. Die Handgelenkdrehung folgt mit höchstens 360° pro Sekunde. **Neu kalibrieren** startet auch die Erkennung der Handhaltung neu.

Der zweite Regler **Glättung** lässt sich zwischen 0 und 250 ms einstellen. Er startet bei 100 ms. Kleine Werte reagieren schneller, große Werte dämpfen unruhige Kamerapunkte stärker. Die Angabe beschreibt die Zeitkonstante des Filters. Zum Vergleichen dieselbe Bewegung bei gleicher Spiegelungsstärke wiederholen.

Beim Beenden von Play gibt der Dienst die Kamera frei. Mit **Strg+C** beendest du den Python-Dienst.

### Zielperson und Entwicklungsvorschau

Bei mehreren erkannten Personen bleibt EVA nach dem Handzeichen bei der ausgewählten Person. Ist die Zuordnung unklar, pausiert die Nachahmung. Nach mehr als einer Sekunde ohne sichere Zuordnung muss eine Person erneut die Hand heben.

Für die Vorschau starte den Dienst mit `--preview` und öffne nach **Play** in Unity [die lokale Posevorschau](http://127.0.0.1:8766/preview). Das Bild zeigt die erkannten Skelette und markiert die Zielperson grün. **Standbild speichern** lädt den gerade angezeigten Frame als PNG herunter. Du kannst die Vorschau während des Mirrorings schließen und wieder öffnen. EVA verwendet für Aufnahme und Vorschau dieselbe Webcam. Personal Space verwendet weiterhin die Nutzerposition in seiner Unity-Szene.

## Landmarks, Skelett und Tiefe ansehen

Im Game-Fenster zeigt das Feld oben rechts links die empfangenen MediaPipe-Punkte mit türkisen Verbindungen, einschließlich der 21 Punkte pro erkannter Hand. Ein Körperpunkt erscheint, sobald seine Sichtbarkeit und Präsenz jeweils mindestens 0,5 erreichen. Rechts zeigt das orange Skelett die aktuellen Gelenkpositionen von EVA nach der Animation, einschließlich ihrer Finger. Beide Ansichten sind um die Hüfte zentriert. Mit **Gelenke auf EVA zeigen** blendest du die Gelenke in der Perspektive der Szenenkamera direkt auf dem sichtbaren Modell ein. Für den Winkelvergleich stelle die Stärke auf **100 %**.

Klicke auf **zur Seitenansicht wechseln** und strecke einen leicht seitlich gehaltenen Arm langsam in Richtung Kamera. Nach rechts im Diagramm bedeutet nach vorne. Beobachte zuerst, ob sich dein Handgelenk relativ zur Schulter im türkisen Skelett bewegt, dann vergleiche EVA. Ein unruhiges Eingangssignal lässt sich in der Avatarbewegung durch Glättung dämpfen. Bleibt die geschätzte Bewegung schon am Eingang zu klein, stelle das Handy stabil auf und halte Schulter, Ellbogen und Handgelenk auch beim Vorstrecken getrennt sichtbar. Ein leicht schräger Arm ist dafür leichter zu beobachten als eine Hand direkt vor dem Ellbogen.

MediaPipe schätzt die räumlichen Punkte aus einem Kamerabild relativ zur Hüftmitte. Für eine unabhängige Tiefenmessung wären zum Beispiel eine Tiefenkamera oder zwei synchronisierte und kalibrierte Kameras mit gemeinsamer Auswertung erforderlich. [MediaPipe Pose Landmarker](https://developers.google.com/edge/mediapipe/solutions/vision/pose_landmarker?tab=Python)

## Vorführung ohne Kamera

Starte im selben Ordner den Dienst mit Referenzdaten und öffne dieselbe Szene. Pro Port kann ein Dienst laufen.

```powershell
.\.venv\Scripts\python.exe .\pose_server.py --playback
```

Die Folge läuft über den regulären WebSocket und wiederholt sich etwa alle 76 Sekunden.

| Abschnitt | Was im Game-Fenster zu sehen ist |
| --- | --- |
| Referenz und Arme | Neutrale Haltung, dann EVAs linker Arm, ihr rechter Arm und beide Arme oben |
| Rumpf | Drehung, Vorbeugen und seitliches Neigen. Die Referenzbeine stehen dabei ruhig. |
| Kopf | Kopfdrehen, Nicken und seitliches Neigen bei ruhigem Rumpf |
| Kombination | Beide Arme oben, Rumpf gedreht und Kopf zusätzlich nach vorne geneigt |
| Teilweiser Ausfall | Wenn Schulter und Ellbogen denselben Messpunkt haben, blendet EVAs linker Arm aus. Danach kehrt der Arm zurück und die Gesichtspunkte fallen aus. |
| Unterbrechung | 1,5 Sekunden Sendepause. Danach folgen beide Arme wieder. |
| Langsames Heben | Ein gestreckter Arm steigt bis zur Schulterhöhe. Danach folgen abwechselnde kleine Tiefenabweichungen und ein einzelner größerer Ausreißer. |
| Hände und Finger | Beide Hände offen, beide Fäuste, Zeigefinger ausgestreckt, einzelne Finger und Handflächendrehung. Danach fällt nur eine Hand aus und kehrt zurück. |
| Gelenkwinkel | Gestreckte Arme und Beine, dann beide Ellbogen 22° und beide Knie 18° gebeugt. Anschließend beugt EVA nur den linken Ellbogen um 70°. |
| Unterkörper | Stand, Kniebeuge, rechtes und linkes Knieheben, Fußdrehung, Abrollen, gemeinsame Hüft- und Schulterdrehung, verdeckte Fußspitze, verdecktes Bein und Rückkehr. |

## Wie die Bewegung entsteht

Der Python-Dienst verarbeitet die Webcam lokal mit MediaPipe Pose Landmarker auf der CPU. Ein Client verbindet sich mit `ws://127.0.0.1:8766`. Unity sendet beim Öffnen `{"type":"start","cameraIndex":0}`. Mit `{"type":"stop"}` quittiert der Dienst `idle` und der Empfänger verwirft die letzte Pose. Bei erneutem Start auf derselben Verbindung läuft die Sequenznummer weiter.

Eine Pose liefert `schemaVersion: 1`, `coordinateSpace: "mediapipe_world_m"`, `sequence`, `sourceTimestampMs`, `valid` und bei erfolgreicher Erkennung 33 Weltpunkte in Metern mit `x`, `y`, `z`, `visibility` und `presence`. Optional enthält `hands` bis zu zwei Einträge mit `side` (`left` oder `right` der Person) und je 21 Hand-Weltpunkten in Metern. Deren Ursprung liegt im Zentrum der jeweiligen Hand; sie werden deshalb nicht als absolute Körperpunkte verwendet. Pose- und Handmodell verarbeiten dasselbe Kamerabild. Handgelenke in Bildkoordinaten ordnen die erkannten Hände den Pose-Armen zu. Der bisherige Oberkörper-Empfänger kann das zusätzliche Feld ignorieren. Übertragen werden ausschließlich Landmark-Daten und Statusmeldungen.

| EVA-Bereich | Pose-Landmarks | Anwendung im Rocketbox-Skelett |
| --- | --- | --- |
| Arme | Schultern 11/12, Ellbogen 13/14, Handgelenke 15/16 | Die gemessenen Segmentrichtungen und EVAs eigene Knochenlängen bestimmen Handziel und Ellbogenrichtung für die Zwei-Knochen-IK. Die Schlüsselbeine heben sich bei hohen Armpositionen mit. |
| Unterkörper | Hüften 23/24, Knie 25/26, Knöchel 27/28, Fersen 29/30, Fußspitzen 31/32 | Die gemittelten Beinrichtungen im ruhigen Stand bestimmen mit EVAs Beinlängen die Anfangshaltung. Der Standfuß führt die Beckenhöhe. Zwei-Knochen-IK führt die Beine. Bodennähe und Geschwindigkeit steuern den Standkontakt. |
| Rumpf | Schultern 11/12, Hüften 23/24 | Schulterlinie und Richtung von der Hüftmitte zur Schultermitte bestimmen die Rumpfdrehung auf `Spine1` und `Spine2` (40/60 %). |
| Kopf | Nase 0, Ohren 7/8 | Ohrachse und Richtung zur Nase bestimmen die zusätzliche Drehung von Hals und Kopf (30/70 %) relativ zum Rumpf. |
| Hände und Finger | Je Hand: Handgelenk 0, Daumen 1–4, Zeigefinger 5–8, Mittel- 9–12, Ring- 13–16 und kleiner Finger 17–20 | Die Handfläche folgt der gemessenen Ausrichtung im kalibrierten Körperkoordinatensystem, jeder Finger den drei Rocketbox-Fingerknochen. |

Nach der Animator-Grundpose legt Unity zuerst die Beckenbewegung, dann die verbleibende Rumpfdrehung und danach die verbleibende Kopf- und Armbewegung auf das aktive Skelett. Die automatische Blicksteuerung ist in der Demo deaktiviert. Eine Region fällt aus, wenn ein benötigter Punkt weniger als 0,5 Konfidenz hat oder seine Richtung geometrisch unbrauchbar ist. Das Gewicht fährt über die volle Skala in 0,3 Sekunden zurück. Bei Verlust der gesamten Pose oder bei Sendestille hält Unity das letzte gültige Bewegungsziel bis 150 ms nach dessen Empfang und blendet dann zur Grundanimation. Bei der Wiedererkennung verlangt Unity mindestens drei zusammenhängende plausible Frames über mindestens 100 ms. Die Körperkalibrierung bleibt erhalten. Das Sprachbackend wird für die Demo nicht benötigt.

Der Kameradienst prüft, ob mindestens drei von vier Schulter- und Hüftpunkten zuverlässig im Bild liegen und die räumliche Rumpfgeometrie plausibel ist. Lokal verzerrte Arm- oder Beinsegmente werden maskiert. Einen ungewöhnlich großen Sprung von Hand- oder Fußgelenk bei fast stillstehendem Ellbogen oder Knie bestätigt ein weiterer Messpunkt.

## Gelenkwinkel und Avatarbindung am 2. Dezember 2026

**Playback.** Der Unity-Batchtest prüfte alle sechs aktiven Rocketbox-Varianten mit 0, 50 und 100 % Stärke, zwei Startphasen der Idle-Animation und drei vorgegebenen Arm- und Beinhaltungen. Nach dem Einschwingen betrug der größte absolute Fehler bei voller Stärke 0,101° an den Ellbogen- und Kniegelenken der sichtbaren Skins. Bei 0 % blieb die Grundhaltung erhalten. Bei 50 % lag die Beugung zwischen Grundhaltung und voller Spiegelung (Prüftoleranz 0,5°). Die horizontale Fußdrift im ruhigen Stand blieb über zwei Sekunden bei allen Varianten unter 1 mm. Beim ursprünglichen EVA-Modell senkte sich das Becken in der Kniebeuge um 15,0 cm. Beide Füße blieben auf Standhöhe. Die Gelenkeinblendung stimmte an Schultern, Ellbogen, Handgelenken, Hüften, Knien und Knöcheln bis auf weniger als einen Bildpunkt mit der Kameraprojektion der Skin-Knochen überein.

**DroidCam.** Zwei Standaufnahmen lieferten 255 von 305 und 281 von 284 gültigen Pose-Frames. In der ersten Aufnahme waren beide Beine einschließlich Füßen höchstens 0,52 s durchgehend erkannt. Die zweite Aufnahme ermöglichte auch die Standkalibrierung. Die Tabelle vergleicht die aufgezeichneten 3D-Landmarks mit den Gelenken des ursprünglichen EVA-Modells beim Abspielen in Unity mit 100 % Stärke und 100 ms Glättung. Die Seiten beziehen sich auf EVA.

| Gelenk | Ausgewertete Frames | Absoluter Fehler, Median | 95. Perzentil |
| --- | ---: | ---: | ---: |
| Ellbogen links | 241 | 1,5° | 11,7° |
| Ellbogen rechts | 241 | 1,8° | 9,7° |
| Knie links | 111 | 5,9° | 18,5° |
| Knie rechts | 111 | 7,2° | 20,0° |

Die Aufnahme misst die Übertragung von MediaPipe auf EVA. Eine unabhängige Messung der tatsächlichen Körperwinkel lag für diesen Standtest nicht vor.

## Stand vom 26. November 2026

Im Unity-Batchtest mit Referenzposen am aktiven Demo-Skelett sank das Becken bei 0/50/100 % um 0/7,9/15,7 cm. Beim rechten Knieheben stieg EVAs linker Fuß um 0/16,7/33,4 cm. Bei voller Stärke blieb die horizontale Standfußdrift über zwei Sekunden unter 1 mm. Bei vorgegebenen 25° gemeinsamer Drehung drehte sich der Brustkorb um 25°. Fußdrehung, Abrollen, Teilverlust und Wiedererkennung wurden ebenfalls geprüft. Alle sechs Avatar-Dateien enthalten die benötigten Knochen. Der Kameratest auf Index 0 lieferte in 40 Sekunden 813 ausgewertete Frames ohne gültige Körperpose. Die Live-Abnahme mit einer Person steht aus.

Für eine Wiederholung der Knochenmessung im Ordner `Mirroring` die Referenzposen exportieren und Unity im Batchmodus mit `-executeMethod LowerPlaybackCheck.Run -lowerPoseFixtures <absoluter JSON-Pfad>` starten:

```powershell
.\.venv\Scripts\python.exe -c "import json,tempfile,pathlib; from pose_server import PlaybackWorker; p=pathlib.Path(tempfile.gettempdir())/'lower-playback.json'; p.write_text(json.dumps(dict(frames=[dict(landmarks=row[0]) for row in PlaybackWorker.sequence()[-10:]],angleFrames=[dict(landmarks=pose) for pose in PlaybackWorker.angle_poses()]))); print(p)"
```

Die Erweiterung für Hände und Finger ist in der Desktop-Demo implementiert. Das Handmodell wurde in der lokalen Python-Umgebung geladen. Der WebSocket-Test empfing 33 Körperpunkte sowie zweimal 21 Handpunkte und bestätigte `stop`. Im Unity-Play-Modus folgten beide Hände; zwischen 0 und 100 % Spiegelungsstärke änderte sich ein Fingergelenk um bis zu 37,9°. Beim simulierten Ausfall einer Hand blieben beide Arme weiterhin verfolgt. Alle sechs Rocketbox-Modelle enthalten die verwendeten Fingerknochen. Die optische Abnahme mit DroidCam sowie Bildrate und Ende-zu-Ende-Verzögerung mit aktivem Handtracking stehen noch aus.

## Stand vom 19. November 2026

Bao hat den Empfang aller vier Regionen und die Spiegelrichtung mit DroidCam beim vorherigen Stand bestätigt. Der persönliche Vergleich der neuen Gelenksteuerung und die Messung der gesamten Verzögerung vom Handybild bis zur Avatarbewegung stehen aus.

## Frühere Abnahme am 18. November 2026

- **Referenzdaten in Unity:** Alle 15 Abschnitte der Folge bei 0, 50 und 100 % über den lokalen WebSocket geprüft. Gemessen wurden die Drehungen am aktiven Skelett sowie die Seite der gehobenen Hand im Kamerabild. Bei 35° Rumpfdrehung ergaben sich 0°, 17,5° und 35°. Bei der kombinierten Pose kam bei voller Stärke ein eigenständiges Nicken von 20° hinzu. Nach einer Sendepause und nach `stop`/`start` folgte EVA wieder.
- **Webcam:** Das Pose-Modell wurde geladen. OpenCV konnte keine Kamera an Index 0, 1 oder 2 öffnen. Der Test mit einer Person vor der Kamera steht aus.
