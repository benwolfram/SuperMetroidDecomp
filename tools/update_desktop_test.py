"""TEST BRANCH ONLY (t3/update-desktop-test): RESTART TO UPDATE end to end on a real Windows or Linux machine.

Exports the game as 2.0.0 and 2.0.1, both trusting a key made for this run and asking a feed served here over HTTPS
(a certificate made for this run, which the builds trust); offers 2.0.1 there, signed; starts 2.0.0 with
--update-now (UpdateNowTest.cs), which downloads it and restarts to update; then checks the folder holds 2.0.1 and,
after a further start, nothing left over. Usage: update_desktop_test.py windows|linux  (GODOT names the editor).
"""

import hashlib
import http.server
import json
import os
import shutil
import ssl
import subprocess
import sys
import threading
import time
from functools import partial
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import release  # noqa: E402

ROOT = Path(__file__).resolve().parent.parent
GODOT_DIR = ROOT / "godot"
PROJECT = GODOT_DIR / "project.godot"
SOURCE = GODOT_DIR / "game/menus/ReleaseCheck.cs"
PORT = 8765
BASE = f"http://127.0.0.1:{PORT}"
SCENE = "res://game/menus/update_now_test.tscn"

SYSTEM = sys.argv[1]
EXE = {"windows": "SuperMetroidRebirth.exe", "linux": "SuperMetroidRebirth.x86_64"}[SYSTEM]
PRESET = {"windows": "Windows Desktop", "linux": "Linux"}[SYSTEM]
ARCHIVE = {"windows": "SuperMetroid-Rebirth-windows-x64.zip", "linux": "SuperMetroid-Rebirth-linux-x86_64.tar.gz"}[SYSTEM]
WORK = Path(os.environ.get("RUNNER_TEMP", "/tmp")) / "update-test"
GODOT = os.environ["GODOT"]

NOTES = "\n".join([
    "## What's Changed",
    "### New \U0001F389",
    *[f"* Change {i}: a “better” thing — [page](https://example.com/{i}) by @someone in https://github.com/x/y/pull/{i}" for i in range(1, 12)],
    "",
    "**Full Changelog**: https://github.com/x/y/compare/v2.0.0...v2.0.1",
])


def run(*args, **kwargs):
    print("+", " ".join(map(str, args)), flush=True)
    subprocess.run([str(a) for a in args], check=True, **kwargs)


def make_key():
    key = WORK / "release.pem"
    release.openssl("genrsa", "-out", str(key), "2048")
    public = release.openssl("pkey", "-in", str(key), "-pubout").decode().replace("\r", "").strip()
    text = SOURCE.read_text(encoding="utf-8")
    first = release.PUBLIC_KEY.search(text)
    text = text[:first.start()] + public.replace("\n", "\n        ") + text[first.end():]
    SOURCE.write_text(text, encoding="utf-8")
    return key.read_text(encoding="utf-8")


def make_certificate():
    config = WORK / "cert.cnf"
    config.write_text(
        "[req]\nprompt = no\ndistinguished_name = dn\nx509_extensions = ext\n"
        "[dn]\nCN = localhost\n"
        "[ext]\nsubjectAltName = DNS:localhost\nbasicConstraints = critical,CA:TRUE\n"
        "keyUsage = critical,digitalSignature,keyCertSign\nextendedKeyUsage = serverAuth\n",
        encoding="utf-8")
    cert, key = WORK / "cert.pem", WORK / "cert-key.pem"
    release.openssl("req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "2", "-config", str(config),
                    "-keyout", str(key), "-out", str(cert))
    return cert, key


def stamp(original, version, cert):
    PROJECT.write_text(original, encoding="utf-8")
    os.environ["REBIRTH_TEST_UPDATE_KEY"] = "1"
    release.stamp_version(PROJECT, version)
    text = PROJECT.read_text(encoding="utf-8")
    text = text.replace('run/main_scene=', f'run/main_scene="{SCENE}"\nrun/old_main_scene=', 1)
    if "update/releases" in text or "[rebirth]" in text:
        raise RuntimeError("The project already has a [rebirth] section; the feed setting would be written twice.")
    text += f'\n[rebirth]\n\nupdate/releases="{BASE}/releases.json"\n'
    text += f'\n[autoload]\n\nUpdateNowTest="*res://game/menus/UpdateNowTest.cs"\n'
    PROJECT.write_text(text, encoding="utf-8")


def export(version, out):
    out.mkdir(parents=True, exist_ok=True)
    run(GODOT, "--headless", "--path", GODOT_DIR, "--export-release", PRESET, out / EXE)
    if not (out / EXE).is_file():
        raise RuntimeError(f"The {version} export made no game.")


def make_feed(new, feed, key_pem):
    feed.mkdir(parents=True, exist_ok=True)
    (new / "NEW-IN-2.0.1.txt").write_text("placed by the update\n", encoding="utf-8")
    files = [p for p in new.rglob("*") if p.is_file()]
    archive = feed / ARCHIVE
    (release.zip_folder if SYSTEM == "windows" else release.tar_folder)(new, archive, files)
    digest = hashlib.sha256(archive.read_bytes()).hexdigest()
    release.sign_update_manifest("v2.0.1", f"{digest}  {ARCHIVE}\n", feed, key_pem, SOURCE)
    asset = lambda name: {"name": name, "browser_download_url": f"{BASE}/{name}", "size": (feed / name).stat().st_size}
    releases = [
        {"tag_name": "v2.0.1", "html_url": "https://example.com/v2.0.1", "draft": False, "body": NOTES,
         "assets": [asset(release.UPDATE_MANIFEST), asset(release.UPDATE_MANIFEST + ".sig"), asset(ARCHIVE)]},
        {"tag_name": "v2.0.0", "html_url": "https://example.com/v2.0.0", "body": None, "assets": []},
    ]
    (feed / "releases.json").write_text(json.dumps(releases), encoding="utf-8")
    print((feed / release.UPDATE_MANIFEST).read_text(encoding="utf-8"), flush=True)


def serve(feed, cert, key):
    log = (WORK / "server.log").open("a", encoding="utf-8")

    class Handler(http.server.SimpleHTTPRequestHandler):
        def log_message(self, format, *args):
            log.write(f"{time.strftime('%H:%M:%S')} {format % args}\n")
            log.flush()

    server = http.server.ThreadingHTTPServer(("127.0.0.1", PORT), partial(Handler, directory=str(feed)))
    threading.Thread(target=server.serve_forever, daemon=True).start()


def start(game, wait):
    # The stamped main scene is empty, so nothing of the game, which wants assets, starts.
    # Godot does not pass --headless on to the game it restarts, so neither start is headless: Linux runs on a
    # virtual display (xvfb-run, in the workflow), and Windows runners have a desktop.
    process = subprocess.Popen([str(game / EXE), "--", "--update-now"], cwd=game)
    return process.wait(timeout=wait)


def log_lines(game):
    path = game / "update-now.log"
    return path.read_text(encoding="utf-8").splitlines() if path.exists() else []


def main():
    shutil.rmtree(WORK, ignore_errors=True)
    WORK.mkdir(parents=True)
    key_pem = make_key()
    cert, cert_key = make_certificate()
    original = PROJECT.read_text(encoding="utf-8")
    run("dotnet", "build", GODOT_DIR / "Engine.csproj", "--configuration", "Debug", "--nologo")
    stamp(original, "2.0.0", cert)
    run(GODOT, "--headless", "--path", GODOT_DIR, "--import")
    export("2.0.0", WORK / "out/2.0.0")
    stamp(original, "2.0.1", cert)
    export("2.0.1", WORK / "out/2.0.1")
    PROJECT.write_text(original, encoding="utf-8")

    feed = WORK / "feed"
    make_feed(WORK / "out/2.0.1", feed, key_pem)
    serve(feed, cert, cert_key)

    game = WORK / "game"
    shutil.copytree(WORK / "out/2.0.0", game)
    first = start(game, 600)
    print(f"2.0.0 ended with {first}", flush=True)
    # The new game is started by the old and ends by itself; it is waited for through its log.
    deadline = time.time() + (300 if first == 0 else 0)
    while time.time() < deadline:
        lines = log_lines(game)
        if any("version=2.0.1" in line for line in lines) and lines[-1].split(" ", 1)[-1].startswith("end"):
            break
        time.sleep(2)
    time.sleep(5)
    after_restart = sorted(p.name for p in game.iterdir())
    second = start(game, 300) if first == 0 else None
    print(f"third start ended with {second}", flush=True)
    left = sorted(p.name for p in game.iterdir())

    lines = log_lines(game)
    keep = Path(os.environ.get("GITHUB_WORKSPACE", WORK)) / "update-logs"
    keep.mkdir(exist_ok=True)
    logs = Path(os.environ.get("APPDATA", Path.home() / ".local/share")) / ("Godot" if SYSTEM == "windows" else "godot") / "app_userdata/Engine/logs"
    for path in [WORK / "server.log", game / "update-now.log", feed / release.UPDATE_MANIFEST, *logs.glob("*.log")]:
        if path.exists():
            shutil.copy(path, keep)
    print("\n".join(["--- update-now.log", *lines, "--- after the restart", *after_restart, "--- after a further start", *left,
                     "--- server", (WORK / "server.log").read_text(encoding="utf-8")]), flush=True)
    problems = []
    if not any("state=Found newer=2.0.1" in line for line in lines):
        problems.append("2.0.0 did not find 2.0.1")
    starts = [line for line in lines if " start version=" in line]
    if len(starts) < 3 or "version=2.0.1" not in starts[1] or "version=2.0.1" not in starts[2]:
        problems.append(f"the game did not start again as 2.0.1: {starts}")
    if sum("state=UpToDate" in line for line in lines) < 2:
        problems.append("2.0.1 did not find itself up to date twice")
    if "NEW-IN-2.0.1.txt" not in left:
        problems.append("the file new in 2.0.1 was not placed")
    if [name for name in left if name.endswith(".old") or name.startswith(".rebirth-update")]:
        problems.append(f"left over after a further start: {[n for n in left if n.endswith('.old') or n.startswith('.rebirth-update')]}")
    if first != 0 and SYSTEM == "linux":
        problems.append(f"2.0.0 ended with {first}")
    print("PASS" if not problems else "FAIL: " + "; ".join(problems), flush=True)
    sys.exit(1 if problems else 0)


if __name__ == "__main__":
    main()
