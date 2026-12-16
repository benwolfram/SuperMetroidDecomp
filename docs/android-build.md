# Building the Android game

One script builds the Android APK: `tools/android_build.py`. The release runs it on Linux and a developer runs it on
Linux or macOS for a test build, so the release and a local build take the same steps. Windows paths are handled but
no Windows build has been made with it yet.

## What a machine needs

| Tool | Read from | Notes |
| --- | --- | --- |
| Godot 4.7 .NET editor | `GODOT4_BIN` | On macOS, `Godot_mono.app/Contents/MacOS/Godot` |
| Godot's .NET export templates | the editor's data folder | Editor > Manage Export Templates |
| JDK 17 | `JAVA_HOME` | Temurin |
| Android SDK | `ANDROID_HOME` | With `platform-tools` and `build-tools` |
| Android NDK | `ANDROID_NDK_ROOT`, else the SDK's newest | `sdkmanager "ndk;29.0.14206865"` |
| .NET 10 SDK | `PATH` | |
| PowerShell 7 (`pwsh`) | `PATH` | Every game build writes the mod reference with it |
| GitHub CLI (`gh`), signed in | `PATH` | Fetches our Android engine (#4818) |

Godot's Editor Settings > Export > Android must name the same JDK and SDK.

`python3 tools/android_build.py check` says what is missing and how to get it. Run it first.

## Building

```sh
python3 tools/android_build.py build out/test.apk --package org.supermetroid.rebirth.test --label "Rebirth Test" --debug-sign --install <adb serial>
```

- `--package` and `--label` build a second app that installs beside the real game. The presets are put back afterwards.
- `--debug-sign` signs with the SDK's debug key. `--install` installs it on that device and starts it.
- Without `--package`, the build has the real game's id. Installed over a release build, it fails: the keys differ.

The script refuses an APK without `lib/arm64-v8a/libEngine.so`. Godot reports success even when the game's .NET build
failed, and that APK opens to a black screen.

## Traps

- **macOS:** the NDK's prebuilt tools are under `darwin-x86_64` (universal), and the desktop build links Luau with
  Apple's clang. The script keeps the NDK off the `PATH` for the desktop build: with NDK clang first, the desktop build
  fails with "'cstdio' file not found".
- **Godot's self-contained mode** (a `._sc_` file beside `Godot_mono.app`) keeps templates and settings in
  `editor_data/` beside the editor, not in Application Support. The script looks in both places.
- **"cannot open crtbegin_so.o"** at the export's link step (macOS): the .NET build Godot's export starts links with
  Apple's clang whatever the `PATH` holds. The script compiles the game for Android itself first (`dotnet publish -r
  linux-bionic-arm64`, NDK on the `PATH`), and Godot's export finds it built.
- **"Custom Android source template not found"** means `godot/.rebirth-engine/android_source.zip` is missing. The
  script makes it each build; a bare Godot export skips that step.
