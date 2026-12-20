"""Local Windows watcher for the EVA code map. Uses only Python's standard library."""
import argparse
from datetime import datetime
import msvcrt
import os
from pathlib import Path
import subprocess
import sys
import time

ROOT = Path(__file__).resolve().parents[1]
STATE = ROOT / '.codex-build' / 'codebase'
STATUS = STATE / 'status.txt'
STOP = STATE / 'stop'
LOCK = STATE / 'watch.lock'
GENERATOR = ROOT / 'tools' / 'codebase.py'
SKIP = {'.git', '.codex-build', '.codex', '.venv', 'venv', '__pycache__', 'node_modules',
        'library', 'logs', 'temp', 'obj', 'usersettings', 'build', 'builds', '.vs', '.idea'}
SKIP_PATHS = {'Backend/models', 'Backend/voices', 'Backend/recordings', 'Mirroring/models',
              'Documentation_EN/reference', 'Documentation_EN/.vscode'}
OUTPUTS = {'codebase.html', 'CODEBASE-INDEX.md', 'codebase-version.js'}


def snapshot():
    """Use cached directory-entry metadata on Windows. Do not traverse reparse points."""
    result = {}
    def scan(directory, prefix):
        with os.scandir(directory) as entries:
            for entry in entries:
                name = entry.name
                rel = prefix + name
                if name.lower() in SKIP or rel in SKIP_PATHS or rel in OUTPUTS:
                    continue
                stat = entry.stat(follow_symlinks=False)
                if stat.st_file_attributes & 0x400:  # Junction or symlink
                    continue
                if entry.is_dir(follow_symlinks=False):
                    scan(entry.path, rel + '/')
                elif rel == 'CODEBASE.md':
                    # The automatic block is written by the generator itself.
                    text = Path(entry.path).read_bytes()
                    head, start, tail = text.partition(b'<!-- EVA:AUTO:START -->')
                    _, end, rest = tail.partition(b'<!-- EVA:AUTO:END -->')
                    result[rel] = head + start + end + rest if start and end else text
                elif not name.endswith(('.tmp', '.log', '.pyc', '~')):
                    result[rel] = (stat.st_mtime_ns, stat.st_size)
    scan(ROOT, '')
    for name in OUTPUTS:
        result[name] = (ROOT / name).is_file()
    return result


def acquire(handle):
    handle.seek(0)
    try:
        msvcrt.locking(handle.fileno(), msvcrt.LK_NBLCK, 1)
        return True
    except OSError:
        return False


def running():
    with LOCK.open('a+b') as handle:
        return not acquire(handle)


def report(message):
    stamp = datetime.now().isoformat(timespec='seconds')
    STATUS.write_text(f'{stamp} · PID {os.getpid()} · {message}\n', encoding='utf-8')


def watch():
    with LOCK.open('a+b') as lock:
        if not acquire(lock):
            return
        STOP.unlink(missing_ok=True)
        report('Start')
        previous, deadline = None, 0
        while not STOP.exists() and ROOT.is_dir():
            try:
                current = snapshot()
                if current != previous:
                    previous = current
                    deadline = time.monotonic() + 0.65
                elif deadline and time.monotonic() >= deadline:
                    result = subprocess.run(
                        [sys.executable, '-I', '-B', '-X', 'utf8', str(GENERATOR)], cwd=ROOT,
                        creationflags=subprocess.CREATE_NO_WINDOW, timeout=60, capture_output=True,
                        text=True, encoding='utf-8', errors='replace')
                    if result.returncode:
                        report('Fehler · ' + (result.stderr or result.stdout)[-1400:].strip())
                        deadline = time.monotonic() + 30
                    else:
                        report('OK · ' + result.stdout.strip())
                        deadline = 0
                        for name in OUTPUTS:
                            previous[name] = (ROOT / name).is_file()
            except (OSError, subprocess.TimeoutExpired) as exc:
                report(f'Fehler · {exc}')
                previous = None
                time.sleep(2)
            time.sleep(0.8)
        STOP.unlink(missing_ok=True)
        report('Beendet')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group()
    for flag in ('start', 'stop', 'status'):
        mode.add_argument('--' + flag, action='store_true')
    args = parser.parse_args()
    STATE.mkdir(parents=True, exist_ok=True)
    if args.start and not running():
        subprocess.Popen([sys.executable, '-I', '-B', str(Path(__file__).resolve())],
                         stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL,
                         creationflags=subprocess.CREATE_NO_WINDOW, cwd=ROOT)
        for _ in range(50):
            if running():
                break
            time.sleep(.1)
        else:
            sys.exit('Start fehlgeschlagen.')
    elif args.stop and running():
        STOP.touch()
        for _ in range(100):
            if not running():
                break
            time.sleep(.1)
        else:
            sys.exit('Stopp angefordert. Laufende Aktualisierung abwarten.')
    elif not (args.start or args.stop or args.status):
        watch()
        return
    print('Aktiv' if running() else 'Inaktiv')
    if STATUS.exists():
        print(STATUS.read_text(encoding='utf-8').strip())


if __name__ == '__main__':
    main()
