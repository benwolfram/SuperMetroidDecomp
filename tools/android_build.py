"""Builds the Android game's APK on Linux or macOS (Windows untested), the one way every build of it is made: the
release's and a developer's test build (docs/android-build.md).

    python3 tools/android_build.py check
    python3 tools/android_build.py build <apk> [--package <id> --label <name>] [--debug-sign] [--install <adb serial>]

check     Says what a build needs and what of it is missing on this machine, each with how to get it.
build     Builds the game, imports the project, swaps the game's own engine into the Android build template, and exports
          the "Android" preset to <apk>, refusing an APK that holds no game. --package and --label build it as another
          app beside the game (a test build), the presets put back as they were. --debug-sign signs it with the
          Android SDK's debug key, made if there is none; --install puts it on the device of that serial and starts it.

Read from the environment: GODOT4_BIN (the Godot .NET editor), JAVA_HOME (a JDK 17), ANDROID_HOME (the Android SDK),
and ANDROID_NDK_ROOT (an NDK; without it, the SDK's newest). Godot's editor settings must name the same JDK and SDK
(export/android/java_sdk_path, export/android/android_sdk_path), as its Editor Settings screen sets them.
"""

import argparse
import os
import platform
import re
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
GODOT_PROJECT = ROOT / "godot"
PRESETS = GODOT_PROJECT / "export_presets.cfg"
TEMPLATE = GODOT_PROJECT / ".rebirth-engine" / "android_source.zip"
ENGINE = GODOT_PROJECT / ".godot" / "android-build" / "engine"
PRESET = "Android"
GAME_LIBRARY = "lib/arm64-v8a/libEngine.so"

sys.path.insert(0, str(ROOT / "tools"))
import release  # noqa: E402  (the release's own steps, shared rather than copied)


class Missing(Exception):
    """Something a build needs is not on this machine; the message says what, and how to get it."""


def ndk_host():
    # The NDK's prebuilt tools are named for the machine they run on. The macOS NDK's are universal, under darwin-x86_64.
    if os.name == "nt":
        return "windows-x86_64"
    return "darwin-x86_64" if sys.platform == "darwin" else "linux-x86_64"


def godot_version():
    # The Godot version the project is made with, as project.godot names it among its features (4.7).
    found = re.search(r'config/features=PackedStringArray\("(\d+\.\d+)"', (GODOT_PROJECT / "project.godot").read_text(encoding="utf-8"))
    if found is None:
        raise Missing("project.godot names no Godot version among its features.")
    return found.group(1)


def godot_data(godot):
    # Where the editor keeps its export templates and settings: beside it in self-contained mode (a _sc_ or ._sc_ file
    # beside the executable, or on macOS beside the .app), else the system's place for them.
    beside = godot.parent
    if sys.platform == "darwin" and beside.name == "MacOS" and beside.parent.name == "Contents":
        beside = beside.parent.parent.parent
    if (beside / "_sc_").exists() or (beside / "._sc_").exists():
        data = beside / "editor_data"
        return data, data
    if os.name == "nt":
        data = Path(os.environ["APPDATA"]) / "Godot"
        return data, data
    if sys.platform == "darwin":
        data = Path.home() / "Library" / "Application Support" / "Godot"
        return data, data
    share = Path(os.environ.get("XDG_DATA_HOME") or Path.home() / ".local" / "share") / "godot"
    config = Path(os.environ.get("XDG_CONFIG_HOME") or Path.home() / ".config") / "godot"
    return share, config


def template_folder(version):
    # Godot's --version (4.7.2.stable.mono.official.ed1daf0bf) names its export templates' folder by its first five parts.
    parts = version.strip().split(".")
    if len(parts) < 5 or parts[4] != "mono":
        raise Missing(f"GODOT4_BIN is not a Godot .NET editor: its version is {version.strip()!r}.")
    return ".".join(parts[:5])


def from_environment(name, what, how):
    value = os.environ.get(name)
    if not value:
        raise Missing(f"{name} is not set: it names {what}. {how}")
    path = Path(value).expanduser()
    if not path.exists():
        raise Missing(f"{name} names {path}, which does not exist: it names {what}. {how}")
    return path


class Machine:
    """Everything a build reads from this machine, each found or refused with how to get it."""

    def __init__(self):
        self.godot = from_environment("GODOT4_BIN", f"the Godot {godot_version()} .NET editor's executable",
                                      "Download Godot .NET from godotengine.org and point GODOT4_BIN at its executable "
                                      "(on macOS, Godot_mono.app/Contents/MacOS/Godot).")
        self.java = from_environment("JAVA_HOME", "a JDK 17", "Install a JDK 17 (Temurin) and point JAVA_HOME at its home folder.")
        self.sdk = from_environment("ANDROID_HOME", "the Android SDK",
                                    "Install the Android command-line tools and point ANDROID_HOME at the SDK folder.")
        if os.environ.get("ANDROID_NDK_ROOT"):
            self.ndk = from_environment("ANDROID_NDK_ROOT", "an Android NDK", "")
        else:
            ndks = sorted((self.sdk / "ndk").glob("*"), key=lambda p: [int(n) if n.isdigit() else 0 for n in re.split(r"[.-]", p.name)])
            if not ndks:
                raise Missing(f"The Android SDK at {self.sdk} has no NDK. Install one: sdkmanager \"ndk;29.0.14206865\".")
            self.ndk = ndks[-1]
        self.ndk_bin = self.ndk / "toolchains" / "llvm" / "prebuilt" / ndk_host() / "bin"
        if not (self.ndk_bin / ("clang.exe" if os.name == "nt" else "clang")).exists():
            raise Missing(f"The NDK at {self.ndk} has no clang for this machine under {self.ndk_bin}.")
        if shutil.which("dotnet") is None:
            raise Missing("dotnet is not on the PATH. Install the .NET 10 SDK.")
        if shutil.which("pwsh") is None:
            raise Missing("pwsh (PowerShell 7) is not on the PATH: every build of the game writes the mod reference with it. "
                          "Install it (macOS: `brew install --cask powershell`, or unpack PowerShell's release archive).")
        if shutil.which("gh") is None:
            raise Missing("gh (GitHub's command line) is not on the PATH: the game's Android engine is fetched with it. "
                          "Install it and sign in with `gh auth login`.")
        self.data, config = godot_data(self.godot)
        # The templates of this editor's own version (4.7.2.stable.mono), as its --version names it.
        templates = self.data / "export_templates" / template_folder(subprocess.run(
            [str(self.godot), "--version"], capture_output=True, text=True, check=True).stdout)
        self.godot_template = templates / "android_source.zip"
        if not self.godot_template.is_file():
            raise Missing(f"No {self.godot_template}: this editor's .NET export templates are not installed. Install them "
                          "from the editor (Editor > Manage Export Templates).")
        settings = config / f"editor_settings-{godot_version()}.tres"
        text = settings.read_text(encoding="utf-8") if settings.is_file() else ""
        for key, wanted in (("export/android/java_sdk_path", self.java), ("export/android/android_sdk_path", self.sdk)):
            named = re.search(rf'(?m)^{re.escape(key)} = "([^"]+)"', text)
            if named is None or Path(named.group(1)).expanduser().resolve() != wanted.resolve():
                raise Missing(f"Godot's editor settings ({settings}) set {key} to {named.group(1) if named else 'nothing'}, "
                              f"not {wanted}: the export would build with another JDK or SDK than the rest of the build. "
                              "Set it in the editor's Editor Settings > Export > Android.")

    def environment(self):
        # The .NET build Godot starts links the game with the NDK's clang, found on the PATH, and runs the Luau build.
        env = dict(os.environ, JAVA_HOME=str(self.java), ANDROID_HOME=str(self.sdk), ANDROID_NDK_ROOT=str(self.ndk))
        env["PATH"] = str(self.ndk_bin) + os.pathsep + env["PATH"]
        return env


def run(args, env, what):
    print(f"== {what}", flush=True)
    if subprocess.run([str(a) for a in args], env=env, cwd=ROOT).returncode:
        raise RuntimeError(f"{what} failed (see above).")


def renamed(text, package, label):
    # The presets with the "Android" preset's package and app name changed: a test build installed beside the game.
    named = re.search(rf'(?m)^\[preset\.(\d+)\]\n(?:(?!\[)[^\n]*\n)*?name="{PRESET}"\n', text)
    if named is None:
        raise ValueError(f'The export presets have no preset named "{PRESET}".')
    options = re.search(rf"(?ms)^\[preset\.{named.group(1)}\.options\]\n.*?(?=^\[|\Z)", text)
    section = options.group(0)
    for key, value in (("package/unique_name", package), ("package/name", label)):
        if '"' in value or "\\" in value:
            raise ValueError(f'{key} cannot hold " or \\: {value}')
        section, count = re.subn(rf"(?m)^{re.escape(key)}=.*$", f'{key}="{value}"', section)
        if count != 1:
            raise ValueError(f'The "{PRESET}" preset sets {key} {count} times; exactly once is expected.')
    return text[:options.start()] + section + text[options.end():]


def debug_sign(machine, unsigned, signed):
    # Signed with the Android SDK's own debug key, made as the SDK makes it when there is none.
    keystore = Path.home() / ".android" / "debug.keystore"
    if not keystore.exists():
        keystore.parent.mkdir(parents=True, exist_ok=True)
        run([machine.java / "bin" / ("keytool.exe" if os.name == "nt" else "keytool"), "-genkeypair", "-keystore", keystore,
             "-storepass", "android", "-alias", "androiddebugkey", "-keypass", "android", "-keyalg", "RSA", "-keysize", "2048",
             "-validity", "10000", "-dname", "CN=Android Debug,O=Android,C=US"], machine.environment(), "make the debug key")
    aligned = signed.with_name(signed.stem + ".aligned.apk")
    os.environ["ANDROID_HOME"] = str(machine.sdk)
    try:
        release.run_tool(release.android_tool("zipalign"), "-f", "-p", "4", str(unsigned), str(aligned))
        release.run_tool(release.android_tool("apksigner"), "sign", "--ks", str(keystore), "--ks-key-alias", "androiddebugkey",
                         "--ks-pass", "pass:android", "--key-pass", "pass:android", "--out", str(signed), str(aligned))
    finally:
        aligned.unlink(missing_ok=True)


def install(machine, apk, serial, package):
    adb = machine.sdk / "platform-tools" / ("adb.exe" if os.name == "nt" else "adb")
    adb = adb if adb.exists() else shutil.which("adb")
    if adb is None:
        raise Missing("No adb: install the SDK's platform-tools (sdkmanager platform-tools).")
    run([adb, "-s", serial, "install", "-r", apk], machine.environment(), f"install on {serial}")
    run([adb, "-s", serial, "shell", "monkey", "-p", package, "-c", "android.intent.category.LAUNCHER", "1"],
        machine.environment(), f"start {package}")


def build(apk, package, label, sign, serial):
    machine = Machine()
    env = machine.environment()
    apk = Path(apk).resolve()
    apk.parent.mkdir(parents=True, exist_ok=True)
    unsigned = apk.with_name(apk.stem + ".unsigned.apk") if sign else apk
    unsigned.unlink(missing_ok=True)

    # As the release does: the game built and the project imported, so the export starts from the code as it is now. This
    # build is for this machine, by its own compilers: the NDK's are put first on the PATH for the export alone.
    run(["dotnet", "build", GODOT_PROJECT / "Engine.csproj", "--configuration", "Debug", "--nologo"], os.environ, "build the game")
    run([machine.godot, "--headless", "--path", GODOT_PROJECT, "--import"], os.environ, "import the project")
    # The Android game runs on our own build of Godot's engine (#4818); Godot refuses to export without the template
    # that carries it, with only "template not found".
    print("== put the game's engine in the Android build template", flush=True)
    release.prepare_android_template(machine.godot_template, ENGINE, TEMPLATE)

    # The game compiled ahead of time for Android and linked by the NDK's clang, here rather than by Godot's export, which
    # then finds it built. On macOS the build Godot starts links with Apple's clang whatever the PATH holds
    # ("cannot open crtbegin_so.o").
    run(["dotnet", "publish", GODOT_PROJECT / "Engine.csproj", "--configuration", "ExportRelease", "--runtime", "linux-bionic-arm64",
         "-p:GodotTargetPlatform=android", "--nologo"], env, "compile the game for Android")

    original = PRESETS.read_text(encoding="utf-8")
    try:
        if package:
            PRESETS.write_text(renamed(original, package, label), encoding="utf-8")
        run([machine.godot, "--headless", "--path", GODOT_PROJECT, "--install-android-build-template", "--export-release", PRESET, unsigned],
            env, f'export the "{PRESET}" preset')
    finally:
        PRESETS.write_text(original, encoding="utf-8")

    # Godot ends an export well even when the game's .NET build failed, with an APK that holds no game.
    if not unsigned.is_file():
        raise RuntimeError(f"The export made no APK at {unsigned}.")
    with zipfile.ZipFile(unsigned) as exported:
        if GAME_LIBRARY not in exported.namelist():
            raise RuntimeError(f"The export holds no game ({GAME_LIBRARY}): its .NET build failed. Godot's build log is "
                               f"msbuild_log.txt under {machine.data / 'mono' / 'build_logs'}.")
    if sign:
        debug_sign(machine, unsigned, apk)
        unsigned.unlink()
    print(f"Built {apk} ({apk.stat().st_size:,} bytes)", flush=True)
    if serial:
        install(machine, apk, serial, package or release_package(original))


def release_package(presets):
    named = re.search(rf'(?m)^\[preset\.(\d+)\]\n(?:(?!\[)[^\n]*\n)*?name="{PRESET}"\n', presets)
    options = re.search(rf"(?ms)^\[preset\.{named.group(1)}\.options\]\n.*?(?=^\[|\Z)", presets).group(0)
    return re.search(r'(?m)^package/unique_name="([^"]+)"', options).group(1)


def check():
    try:
        machine = Machine()
    except Missing as missing:
        print(f"Not ready to build for Android: {missing}")
        return 1
    print(f"Ready to build for Android on {platform.system()}:\n  Godot   {machine.godot}\n  JDK     {machine.java}\n"
          f"  SDK     {machine.sdk}\n  NDK     {machine.ndk}\n  template {machine.godot_template}")
    return 0


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("check")
    built = commands.add_parser("build")
    built.add_argument("apk")
    built.add_argument("--package", help="build as another app beside the game, of this package id")
    built.add_argument("--label", help="that app's name, as the launcher shows it")
    built.add_argument("--debug-sign", action="store_true", help="sign with the Android SDK's debug key")
    built.add_argument("--install", metavar="SERIAL", help="install on the device of this adb serial and start it")
    args = parser.parse_args()
    if args.command == "check":
        return check()
    if bool(args.package) != bool(args.label):
        parser.error("--package and --label go together.")
    if args.install and not args.debug_sign:
        parser.error("--install needs --debug-sign: Android installs only a signed APK.")
    try:
        build(args.apk, args.package, args.label, args.debug_sign, args.install)
    except Missing as missing:
        print(f"Not ready to build for Android: {missing}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
