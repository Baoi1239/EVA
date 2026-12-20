"""Build the offline EVA code map from Git's file list and working-tree sources."""
import argparse
import ast
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile
from collections import defaultdict
from urllib.parse import quote

ROOT = Path(__file__).resolve().parents[1]
GUID = re.compile(r'\bguid:\s*([0-9a-f]{32})')
SOURCE = {'.cs', '.py', '.ps1', '.shader'}
BINARY = {'.tga', '.fbx'}
EXTENSIONS = SOURCE | BINARY | {
    '.unity', '.asset', '.mat', '.prefab', '.anim', '.controller', '.overrideController',
    '.inputactions', '.tex', '.cls', '.json'}
SPECIAL = {'requirements.txt', 'ProjectVersion.txt'}
START = '<!-- EVA:AUTO:START -->'
END = '<!-- EVA:AUTO:END -->'
ROLES = {
    'EVASystemLauncher': 'Start und Ende von Ollama und Sprachserver, Prozessbesitz und Zeitlimits',
    'BackendConnection': 'Sprach-WebSocket, Handshake, JSON- und Binärereignisse',
    'MicrophoneCapture': 'Mikrofon, Push-to-talk, PCM-Upload und Abbrechen',
    'StreamingAudioPlayer': 'Audiopuffer, Samplerate und Wiedergabe der Antwort',
    'EVAStateController': 'Idle, Listening, Thinking und Speaking aus Audio- und Serverereignissen',
    'EVASelectionMenu': 'Avatar, Stil, Sprache, Stimmprofil, Hörproben und gespeicherte Auswahl',
    'EVASelectionPreviewIcon': 'Symbole für Wiedergabe, Laden und Stopp der Hörprobe',
    'EVAInterfaceTheme': 'Gemeinsame Gestaltung der Gesprächsoberfläche',
    'EVALoadingOverlay': 'Ladezustand und Fehler beim Start',
    'EVAConversationDisplay': 'Gesprächsfenster, Sitzungen, Teiltexte und Antwortanzeige',
    'EVAStableTranscript': 'Stabilisiert Wörter über mehrere Erkennungsergebnisse',
    'EVAWordStream': 'Gibt den Text wortweise frei',
    'EVADesktopController': 'Bewegung, Maus und Bedienung am Desktop',
    'EVAControlSettings': 'Steuerungsmodus und Abmessungen der VR-Panels',
    'EVAVRController': 'OpenXR-Start, Controller, Fortbewegung und Drehung',
    'EVAVRPanelAnchor': 'Platzierung der Weltkoordinaten-Panels relativ zum Nutzer',
    'EVAVRPointer': 'VR-Zeiger und Interaktion mit dem Unity-EventSystem',
    'EVAVRPointer.shader': 'Shader für den VR-Zeiger',
    'EVAAnimationController': 'Aktiver Animator, Animationsstil und Zustandsübergänge',
    'EVAAppearanceController': 'Modellwechsel und Bindung von Animator und Gesicht',
    'EVABlinkController': 'Lidschlag und Blendshapes',
    'EVAGazeController': 'Blickrichtung und Körperdrehung zum Nutzer',
    'EVARocketboxHeadAxes': 'Lokale Vorwärts- und Hochachse des Kopfes',
    'EVATurnAnimationLibrary': 'Verweise auf Drehclips für die Avatarvarianten',
    'EVAVisemeController': 'Zeitliche Zuordnung von Visemen zur Sprachausgabe',
    'EVAPoseReceiver': 'Lokale Anmeldung, Pose-Empfang, Wiederverbindung und Snapshot',
    'EVAPoseContinuity': 'Zeitliche Plausibilität, Haltezeit und Wiedererkennung je Region',
    'EVAMirroringSnapshot': 'Pose, Regionsmaske und Zeitmessung pro akzeptiertem Frame',
    'EVAOneEuro': 'Adaptive Glättung für Vektoren und Quaternionen',
    'EVAUpperBodyMirroring': 'Kalibrierung, Arm-IK, Rumpf, Kopf und Handkontakt am Kopf',
    'EVALowerBodyMirroring': 'Beckenhöhe, Bein-IK und Standfußkontakt',
    'EVAHandMirroring': 'Handflächen, Handgelenke und Fingerknochen',
    'EVAMirroringDemoUI': 'Stärke, Glättung, Kalibrierung und Statusanzeigen',
    'EVAPoseDiagram': 'Landmarks, Skelett, Seitenansicht und Overlay',
    'EVAControlSetup': 'Editor-Menü für Desktop oder Meta Quest',
    'EVARocketboxAppearanceImporter': 'Importregeln für Rocketbox-Modelle',
    'EVAMirroringDemoBuilder': 'Demo aus Main anlegen und Szenenaufbau validieren',
    'EVAMirroringRigCheck': 'Aktives Avatar-Skelett im Editor prüfen',
    'EVAXRProjectSetup': 'OpenXR im Editor für Quest PC VR konfigurieren',
    'LowerPlaybackCheck': 'Referenztest für Beine, Standkontakt und Gelenkwinkel',
    'MirroringPlayCheck': 'Play-Modus mit Kamerafehler, 5 Hz, Handkalibrierung und Personenwechsel',
    'WristPlaybackCheck': 'Referenztest für die Handgelenkdrehung',
    'server': 'Sprachdienst mit Whisper, Ollama und Piper · Prompt, Verlauf, TTS und Viseme',
    'voice_config': 'Stimmprofile, Sprachen und Pfade für Piper-Dateien',
    'live_transcription': 'Teiltranskripte, Revisionen und laufende Erkennungsaufträge',
    'piper_compat': 'Phoneme auf das Vokabular der Stimme begrenzen',
    'cuda_runtime': 'CUDA-Bibliotheken unter Windows für Python verfügbar machen',
    'download_backend_models': 'Whisper-Modell und Piper-Stimmen bereitstellen',
    'verify_backend': 'Vorabprüfung für GPU, Pakete und Modellbestand',
    'pose_server': 'PoseService, Kamera, Handzuordnung, Referenzposen und JSONL-Replay',
    'pose_quality': 'Rumpfgeometrie und Ausreißer an den Gliedmaßen prüfen',
    'person_tracker': 'Zielperson per Handzeichen auswählen und wiedererkennen',
    'pose_preview': 'Geschützte Vorschau, Skelettzeichnung und PNG-Ausgabe',
    'test_hand_matcher': 'Tests der Handzuordnung',
    'test_person_tracker': 'Tests der Zielperson und der lokalen Vorschau',
    'test_pose_quality': 'Tests der Posequalität',
    'test_pose_service': 'Protokoll, Zugriff, Aufzeichnung, Replay und synthetischer Unity-Testdienst',
    'setup_eva': 'Windows-Installation beider Dienste koordinieren',
    'setup_backend': 'Python-Umgebung für Sprache, CUDA, Modelle und Ollama',
    'setup_mirroring': 'Python-Umgebung für MediaPipe und Pose- und Handmodelle',
    'build': 'Drei englische Handbücher mit pdfLaTeX erstellen',
    'Main.unity': 'Build-Szene für Gespräche am Desktop und in PC VR',
    'MirroringDemo.unity': 'Getrennte Desktop-Szene für Kamera und Playback',
    'EVA.prefab': 'Serialisierte Unity-Vorlage mit Verbindung und Mikrofon',
    'EditorBuildSettings.asset': 'Build-Szenen und Verweise auf Input und XR',
    'manifest.json': 'Direkte Unity-Abhängigkeiten einschließlich NativeWebSocket und OpenXR',
    'packages-lock.json': 'Aufgelöste Unity-Paketversionen',
    'requirements.txt': 'Versionsvorgaben für die jeweilige Python-Umgebung',
    'ProjectVersion.txt': 'Unity-Editorversion',
    'EVAControlSettings.asset': 'Gespeicherter Modus und Panelwerte',
    'EVATurnAnimations.asset': 'Zuordnung der Drehclips',
}


def group(p):
    if p.startswith('Backend/'):
        return 'Sprachdienst'
    if p.startswith('Mirroring/'):
        return 'Tracking-Tests' if '/test_' in p else 'Kameradienst'
    if p.startswith('Documentation_EN/'):
        return 'Handbücher'
    if '/Editor/' in p:
        return 'Unity-Editor'
    if '/Scripts/' in p:
        for folder, name in [('Mirroring', 'Spiegelung'), ('Animation', 'Avatar'),
                             ('VR', 'PC VR'), ('Audio', 'Audio')]:
            if f'/{folder}/' in p:
                return name
        return 'Gespräch & UI'
    if '/Scenes/' in p or '/Prefabs/' in p or '/Resources/' in p:
        return 'Szenen & Ressourcen'
    if '/Animations/' in p or '/Avatars/' in p:
        return 'Modelle & Animationen'
    return 'Projekt & Setup'


def inventory():
    entries = subprocess.check_output(
        ['git', 'ls-files', '-tz', '--cached', '--others', '--exclude-standard'], cwd=ROOT)
    files = {}
    for entry in sorted(entries.decode().strip('\0').split('\0'), key=lambda s: s[2:]):
        flag, p = entry[:1], entry[2:]
        path = ROOT / p
        if p.startswith(('tools/', 'Documentation_EN/reference/', 'Documentation_EN/.vscode/')):
            continue
        if path.suffix not in EXTENSIONS and path.name not in SPECIAL:
            continue
        if flag == '?' and (p == 'Assets/Main.unity' or
                (path.suffix == '.json' and not p.startswith(('Assets/', 'Packages/', 'ProjectSettings/')))):
            continue
        if not path.is_file() or path.is_symlink() or not path.resolve().is_relative_to(ROOT):
            continue
        description = ROLES.get(path.name) or (ROLES.get(path.stem) if path.suffix in SOURCE else None)
        files[p] = dict(group=group(p), role=description or path.stem.replace('_', ' '),
                        code=path.suffix in SOURCE, symbols={})
    return files


def analyze(files, warnings):
    sources = {}
    identifiers, guids = {}, {}
    # Preserve line numbers when ignoring comments and string literals in C#.
    ignore = re.compile(r'//[^\n]*|/\*.*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"', re.S)
    for p, info in files.items():
        path = ROOT / p
        meta = Path(str(path) + '.meta')
        if meta.exists():
            match = GUID.search(meta.read_text(encoding='utf-8-sig'))
            if match:
                guids[match[1]] = p
        if path.suffix in BINARY:
            continue
        text = path.read_text(encoding='utf-8-sig')
        info['revision'] = hashlib.sha256(text.encode()).hexdigest()[:12]
        sources[p] = text
        if p.endswith('.cs'):
            clean = ignore.sub(lambda m: '\n' * m[0].count('\n'), text)
            for i, line in enumerate(clean.splitlines(), 1):
                decl = re.match(r'^(?:(?:public|internal|static|abstract|sealed|readonly|partial) )*(?:class|struct|enum|interface) (\w+)', line)
                method = re.match(r'\s*(?:public|internal|private|protected) [\w<>\[\].,? ]+? (\w+)\s*\(', line)
                if decl:
                    identifiers[decl[1]] = p
                if decl or method:
                    info['symbols'].setdefault((decl or method)[1], i)
        elif p.endswith('.py'):
            for n in ast.walk(ast.parse(text)):
                if isinstance(n, (ast.ClassDef, ast.FunctionDef, ast.AsyncFunctionDef)):
                    info['symbols'].setdefault(n.name, n.lineno)
        elif p.endswith('.ps1'):
            for i, line in enumerate(text.splitlines(), 1):
                if m := re.match(r'function\s+([\w-]+)', line, re.I):
                    info['symbols'][m[1]] = i

    edges = {}
    def connect(a, b, label, line):
        if a != b and b in files:
            edges.setdefault((a, b), (label, line))

    for p, text in sources.items():
        path = Path(p)
        if p.endswith('.py'):
            imports = [n for n in ast.walk(ast.parse(text)) if isinstance(n, (ast.ImportFrom, ast.Import))]
            for n in sorted(imports, key=lambda x: x.lineno):
                for name in ([n.module] if isinstance(n, ast.ImportFrom) else [x.name for x in n.names]):
                    connect(p, path.with_name(f'{name}.py').as_posix(), 'Import', n.lineno)
        if p.endswith('.cs'):
            clean = ignore.sub(lambda m: '\n' * m[0].count('\n'), text)
            for i, line in enumerate(clean.splitlines(), 1):
                for name in re.findall(r'\b\w+\b', line):
                    if name in identifiers:
                        connect(p, identifiers[name], 'Typ · ' + name, i)
        for i, line in enumerate(text.splitlines(), 1):
            for guid in GUID.findall(line):
                connect(p, guids.get(guid), 'Unity GUID', i)
            if p.endswith('.cs'):
                for resource in re.findall(r'Resources\.Load<\w+>\("([^"]+)"\)', line):
                    for suffix in ['.asset', '.mat']:
                        connect(p, 'Assets/_Project/Resources/' + resource + suffix, 'Resources.Load', i)
                for scene in re.findall(r'"(Assets/[^"]+\.unity)"', line):
                    connect(p, scene, 'Szenenpfad', i)
            if p.endswith('.tex'):
                for cmd, name in re.findall(r'\\(input|include|documentclass)\{([^}]+)\}', line.split('%')[0]):
                    ext = '.cls' if cmd == 'documentclass' else '.tex'
                    connect(p, 'Documentation_EN/' + name.removesuffix(ext) + ext, cmd, i)

    # Explicit cross-process and setup links. Require a matching source line.
    scripts = 'Assets/_Project/Scripts/'
    for a, b, key, label in [
        (scripts+'EVASystemLauncher.cs', 'Backend/server.py', '"server.py"', 'Prozessstart'),
        (scripts+'Networking/BackendConnection.cs', 'Backend/server.py', '8765', 'WebSocket · 8765'),
        (scripts+'Mirroring/EVAPoseReceiver.cs', 'Mirroring/pose_server.py', '8766', 'WebSocket · 8766'),
        ('Assets/_Project/Editor/MirroringPlayCheck.cs', 'Mirroring/test_pose_service.py',
         '-poseTestPort', 'Play-Test · lokaler WebSocket'),
        ('setup_eva.ps1', 'Backend/setup_backend.ps1', 'setup_backend.ps1', 'Aufruf'),
        ('setup_eva.ps1', 'Mirroring/setup_mirroring.ps1', 'setup_mirroring.ps1', 'Aufruf'),
        ('Backend/setup_backend.ps1', 'Backend/download_backend_models.py', 'download_backend_models.py', 'Aufruf'),
        ('Backend/setup_backend.ps1', 'Backend/verify_backend.py', 'verify_backend.py', 'Aufruf'),
        *[(f'{d}/setup_{d.lower()}.ps1', f'{d}/requirements.txt', 'requirements.txt', 'Pakete')
          for d in ('Backend', 'Mirroring')],
        *[('Documentation_EN/build.ps1', f'Documentation_EN/{x}.tex', f"'{x}'", 'pdfLaTeX')
          for x in ('main', 'setup_guide', 'cheat_sheet')],
    ]:
        if b not in files or key not in sources.get(a, ''):
            warnings.append(f'Verbindung prüfen · {a} → {b} ({key})')
            continue
        connect(a, b, label, sources[a].split(key, 1)[0].count('\n') + 1)
    return [[a, b, *edges[a, b]] for a, b in sorted(edges)]


def tasks(files, guide, warnings):
    result = []
    section = guide.split('## Wo ändere ich was?', 1)[1].split('\n## ', 1)[0]
    for line in section.splitlines():
        if line.startswith('| ') and not line.startswith(('| Aufgabe ', '| ---')):
            title, start, check = [s.strip() for s in line.strip('|').split('|')]
            targets = []
            for name in start.split(', '):
                matches = [p for p in files if Path(p).name == name]
                if not matches:
                    warnings.append(f'Einstieg fehlt · {name} ({title})')
                targets.extend(matches)
            if targets:
                result.append([title, targets, check])
    return result


def markdown(files, edges, revision, warnings):
    outgoing, incoming = defaultdict(list), defaultdict(list)
    for a, b, label, line in edges:
        outgoing[a].append(f'[{Path(b).name}]({quote(b)}) ({label}, Z. {line})')
        incoming[b].append(f'[{Path(a).name}]({quote(a)}#L{line})')
    rows = ['# EVA · Abhängigkeitsindex', '',
            '[Aufgaben und Tests](CODEBASE.md) · [Graph](codebase.html) · Erstellt mit tools/codebase.py',
            '', f'{len(files)} Dateien, davon {sum(x["code"] for x in files.values())} Quell- und Skriptdateien. '
            f'{len(edges)} gerichtete Verweise. Pro Dateipaar steht die erste Fundstelle in der verweisenden Datei. '
            'Bei Aufrufen über Dienste zeigt der Pfeil vom Client zum Dienst. '
            'Unity-GUIDs belegen eine gespeicherte Referenz, auch bei deaktivierten Komponenten.', '']
    rows += [f'Stand · {revision}', ''] + [f'- {w}' for w in warnings] + ['']
    previous = None
    for p in sorted(files, key=lambda p: (not files[p]['code'], files[p]['group'], p)):
        info = files[p]
        section = (info['code'], info['group'])
        if previous != section:
            rows += ['## ' + section[1] + (' · Code' if section[0] else ' · Projektdateien'), '']
            previous = section
        rows += [f'### [{p}]({quote(p)})', '', info['role'], '']
        if info['code']:
            rows.append('- Quellstand · ' + info['revision'])
        if info['symbols']:
            rows.append('- Symbole · ' + ', '.join(
                f'[{symbol}]({quote(p)}#L{line})' for symbol, line in info['symbols'].items()))
        if outgoing[p]:
            rows.append('- Verweist auf ' + ', '.join(outgoing[p]))
        if incoming[p]:
            rows.append('- Referenziert von ' + ', '.join(incoming[p]))
        if info['code'] or incoming[p] or outgoing[p]:
            rows.append('')
    return '\n'.join(rows)


def update_guide(guide, files, edges, revision, warnings):
    if guide.count(START) != 1 or guide.count(END) != 1 or guide.index(START) > guide.index(END):
        raise ValueError('EVA:AUTO-Markierungen in CODEBASE.md prüfen')
    groups = defaultdict(list)
    for path, info in files.items():
        if info['code']:
            groups[info['group']].append(path)
    lines = [START, '## Aktueller Quellstand', '',
             f'{len(files)} Dateien · {sum(map(len, groups.values()))} Quell- und Skriptdateien · '
             f'{len(edges)} Verweise · Stand {revision}', '']
    if warnings:
        lines += ['**Bitte prüfen**', ''] + ['- ' + w for w in warnings] + ['']
    for group_name, paths in sorted(groups.items()):
        links = ', '.join(f'[{Path(p).name}]({quote(p)})' for p in paths)
        lines.append(f'- **{group_name} ({len(paths)})** · {links}')
    lines += ['', END]
    return guide.split(START)[0] + '\n'.join(lines) + guide.split(END)[1]


def read_output(path):
    return path.read_bytes().decode('utf-8') if path.exists() else ''


def publish(outputs, originals, check):
    stale = []
    for path, value in outputs.items():
        if re.search(r'^(<<<<<<< |=======\s*$|>>>>>>> )', originals[path], re.M):
            raise ValueError('Git-Konflikt in ' + path.name)
        if originals[path].replace('\r\n', '\n') != value.replace('\r\n', '\n'):
            stale.append(path)
    if check:
        if stale:
            sys.exit('Bitte python tools/codebase.py ausführen · ' + ', '.join(p.name for p in stale))
        return
    for path in stale:
        with tempfile.NamedTemporaryFile(dir=ROOT, delete=False) as tmp:
            tmp.write(outputs[path].encode('utf-8'))
        try:
            if read_output(path) != originals[path]:
                raise RuntimeError('Gleichzeitige Bearbeitung · ' + path.name)
            os.replace(tmp.name, path)
        finally:
            Path(tmp.name).unlink(missing_ok=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    html, index, manual, version = [ROOT / f for f in (
        'codebase.html', 'CODEBASE-INDEX.md', 'CODEBASE.md', 'codebase-version.js')]
    originals = {p: read_output(p) for p in (html, index, manual, version)}
    guide = originals[manual]
    files = inventory()
    warnings = []
    edges = analyze(files, warnings)
    data = dict(files=files, edges=edges, tasks=tasks(files, guide, warnings), warnings=warnings)
    template = (ROOT / 'tools/codebase.template.html').read_text(encoding='utf-8')
    if template.count('/*DATA*/') != 1:
        raise ValueError('HTML-Vorlage unvollständig')
    revision = hashlib.sha256((template + json.dumps(data)).encode()).hexdigest()[:12]
    data['revision'] = revision
    payload = json.dumps(data, ensure_ascii=False, separators=(',', ':')).replace('<', r'\u003c')
    # Publish the browser notification last, after all views have been replaced.
    outputs = {manual: update_guide(guide, files, edges, revision, warnings),
               index: markdown(files, edges, revision, warnings),
               html: template.replace('/*DATA*/', payload),
               version: f'window.evaCodeRevision = "{revision}";\n'}
    publish(outputs, originals, args.check)
    print(f'{len(files)} Dateien, {len(edges)} Verweise, {len(data["tasks"])} Aufgaben, '
          f'{len(warnings)} Hinweise, Stand {revision}')


if __name__ == '__main__':
    main()
