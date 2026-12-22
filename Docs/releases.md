# Tagged application releases

The project is worked on in a private repository, `MrJackSpade/SuperMetroidDecomp-Private`, and released from the
public one, `MrJackSpade/SuperMetroidDecomp`. A tag such as `v1.0.0` or `v1.1.0-unstable.1` pushed to the private
repository runs `.github/workflows/public-sync.yml` (`Tools/public-sync.cs`), which releases nothing itself:
- **What it publishes:** one commit, `<tag> sync`, of the tag's files, on the public branch named as the branch the tag
  is on in the private repository: the branch whose own line of commits (its first parents) holds the tagged commit,
  main where main's does, as a branch cut from main holds main's line up to where it was cut. The commit goes on top of that public branch, so it carries every change since the branch was last
  synced. A public branch not there yet is started from the public commit of the nearest earlier tag, or from the
  public main.
- **What it keeps:** the public repository's own `.github/workflows`, its main's on every branch, in place of the private
  one's: a branch started from an older tag's commit would otherwise release by that tag's workflows. The release
  workflow, with its Discord announcement, lives there alone, and the public repository's `discord-sync.yml` mirrors
  its own issues (its state on the public `discord-sync` branch), and its `private-mirror.yml` copies each of them,
  with its edits, comments, state and deletion, into the private repository and nothing back (its state on the public
  `private-mirror` branch; the copy's body starts with the public issue, as `MrJackSpade/SuperMetroidDecomp#N`); the private repository's workflows, this one and its
  `discord-sync.yml` among them, are never published.
- **What releases it:** the same tag, pushed onto the public commit. The public repository's
  `.github/workflows/release.yml` runs on it, as below.
- **How it gets in:** a deploy key of the public repository with write access, its private half the private
  repository's `PUBLIC_DEPLOY_KEY` secret in the `restricted` environment. It pushes the tag's Git LFS files first, the
  test fixtures among them.

The release workflow builds the tagged source, stages the download in a draft GitHub
Release, and publishes it only after the build and asset checks pass. Tags with a
suffix become prereleases. Ordinary branch pushes and pull requests do not publish.

A release tag is pushed from the release's own branch (`release/vX.Y.Z`), never on a commit of main; only an unstable build's
tag (`vX.Y.Z-unstable.N`, the test tag) is tagged on main. A tag is a full version or an unstable build's and nothing else
(the owner's rule, 2026-12-14), but for a branch that is neither main nor a release's, which may have a tag that is no version (2026-12-21); of those, `public-sync.yml` publishes `lb-unstable` alone, as version `0.0.0-lb-unstable`: `.githooks/pre-push` refuses pushing any other, and `Agents/Tools/require-tag-name.cs` making one. `.githooks/pre-push` refuses a release tag on a commit of main (one made on main, on its first-parent line; a release branch's commits merged back into main stay the branch's), and
`Agents/Tools/require-release-tag-push.cs` refuses making a tag on GitHub by any route but a push (`gh release create`,
`gh api` on tags). The owner's rule, 2026-12-10: "I want to start blocking pushing version tags to main because in
every instance I said to push from the branch", and "-test tags on main should still be allowed".
A release tag is pushed only once its release branch is merged back into main and main is pushed: `.githooks/pre-push`
refuses one whose commit main on the remote does not reach (main as last fetched, or as the same push leaves it). The
owner's rule, 2026-12-10: "Can you make the hook refuse to accept a tag push until the branch has been merged back
into main cleanly?" and "I'm trying to enforce a workflow here".

Every tag carries its release notes as its message: a summary, for players, of the changes on its branch since the last tag
there (`git tag -a --cleanup=whitespace -F FILE TAG`; git otherwise drops the lines that begin with `#`).
`.githooks/pre-push` refuses a tag without them, a full version's or an unstable build's. The sync gives the public tag the
same message, and the public release's text begins with it, which RecompLauncher shows as the version's notes.

Downloads are Rebirth for Windows (`SuperMetroid-Rebirth-windows-x64.zip`), for Linux
(`SuperMetroid-Rebirth-linux-x86_64.tar.gz`, a tar so that its two programs keep their leave to run, #4708, and
`SuperMetroid-Rebirth-linux-x86_64.AppImage`, #4966, each for ARM64 too, `-linux-arm64`, #4810) and
for Android (`SuperMetroid-Rebirth-android-arm64.apk`, and beside it the frame-time diagnostic, an app of its own,
`SuperMetroid-Rebirth-android-diagnostic.apk`, #4942), and `SHA256SUMS.txt`. None contains a ROM or extracted
game resources. Players supply their ROM at first launch.

The diagnostics are Godot projects of their own beside the game (Diagnostic/README.md): the Windows one,
`SuperMetroidRebirthDemos.exe` with `data_WindowsDiagnostic_windows_x86_64`, exported from `Diagnostic/Windows` and started
by its launcher, `SuperMetroidRebirthDiagnostic.exe`, beside the game; and the Android one, exported from
`Diagnostic/Android` on the game's own Android engine, as every Android export here is (`Tools/export-android.ps1`
for the repository's local builds).

The APK carries no debug symbols or documentation (#4816). The release keeps the compiled game's symbols as an asset
of their own, `SuperMetroid-Rebirth-android-arm64-symbols.dbg.gz`, to name the frames of an Android crash report:
`libEngine.so` as shipped is stripped, and a report gives only addresses.
- **What keeps them out of the APK:** `Engine.csproj` has the Android build's publish carry no symbols
  (`CopyOutputSymbolsToPublishDirectory`) and no documentation of the game or its references
  (`PublishDocumentationFiles`, `AllowedReferenceRelatedFileExtensions`). The compiler still writes the symbols, as
  `Engine.so.dbg` beside its output.
- **What the release checks:** `Tools/Release` refuses an APK that holds any `.dbg`, `.pdb` or `.xml` among the files
  the game's .NET build publishes. It also refuses a symbol asset that is not a compressed ELF file.

The Windows zip carries no symbols either, and the release keeps them the same way (#4950):
`SuperMetroid-Rebirth-windows-x64-symbols.pdb.gz`, the compiled game's `Engine.pdb`, which the Windows export writes
beside its output. It names `Engine.dll`'s frames, the game's own, in a Windows crash report or a frame-time
diagnostic's trace (#4907), which otherwise give only addresses. `Tools/Release` refuses a Windows symbol asset that is
not a compressed PDB. Both are packaged by `Tools/Release package-symbols <build> <file> <folder>`, its table `SYMBOLS`
naming each build's asset; a build's symbols are added there.
- **Which preset is stamped:** only the preset named `Android` gets the release's version. The movie's
  `Android Movie` preset (#4815) is never released.
- **An unstable build is an app of its own:** a `vX.Y.Z-unstable.N` tag's Android game is stamped with its own package,
  `org.supermetroid.rebirth.unstable`, the name `Rebirth Unstable`, and the icon in blue
  (`godot/game/icon/launcher_192_unstable.png`, `adaptive_foreground_432_unstable.png`: the same design, its hues turned
  half way round), so that a player has it beside the full release; its log is kept in its own folder
  (`Tools/Release stamp-android`, `stamp-version`).

Packaging checks: `dotnet test Tests/Tools/ReleaseTests` checks what
each build must carry and that no archive holds private game data or signing material.

A tag push runs it and publishes. Started by hand (`workflow_dispatch`) it builds the same
artifacts and publishes nothing: they are left on the run, for trying a build before it is
tagged. Pushes to `main` that change what a build fetches (a project file, our GodotSharp
packages, `Tools/Release`, the workflow), and a weekly run, build it too and publish nothing: they
keep its caches (NuGet's packages, the Godot download, the .NET SDK) filled on `main`, which runs
of every tag read. A cache saved by a tag's run is read only by that tag's runs, so before these,
every release fetched everything afresh. Their builds are kept for a day. It is the one workflow that builds anything. The private repository's others sync tags (`public-sync.yml`), mirror its pull requests' tickets, and no other
issue, to Discord (`discord-sync.yml`), open a ticket for a pull request (`pull-request-ticket.yml`) and ask for a report's
files (`missing-files-reply.yml`). Tag builds require the persistent signing secrets.

Every build's game is compiled ahead of time (NativeAOT), Windows, Linux and Android alike (#4778, #4865): Godot loads
the game's own native library in place of a .NET runtime, and `Tools/Release` refuses a desktop build that carries one.
The Windows game is compiled on a Windows runner and the Linux game on a Linux one, as NativeAOT compiles only for the
system it runs on. The desktop asset maker is compiled ahead of time too.

The Windows and Linux builds run on our own export templates, below.
Our fork's branches are named for what each builds: `rebirth-4.7.2-windows-template`, `rebirth-4.7.2-linux-template`,
`rebirth-4.7.2-android-engine` and `rebirth-4.7.2-editor` (`rebirth-4.7.2-godotsharp` built the C# packages before the
editor's branch did), and its release tags `rebirth-<Godot version>-windows-template-<n>`, `-linux-template-<n>`,
`-android-engine-<n>`, `-android-gradle-<n>` and `-editor-<n>`. Releases made before the names were (`rebirth-desktop-4.7.2-<n>`,
`rebirth-4.7.2-profile-<n>`, `rebirth-gradle-4.7.2-<n>`) keep their old names.
(For a while #4796 also ran the Android game on a patched engine, for a crash on the Retroid Pocket Classic that
turned out to be the device's GPU hanging on one of our shaders, not Godot.)

### The Windows game's export template (#4864)

**What it is.** Godot's C# Windows release template, x86_64, built from the branch `rebirth-4.7.2-windows-template` of our
fork, MrJackSpade/godot: Godot's `4.7.2-stable` with four changes. A native file dialog is modal to the window that
opened it. Godot showed it over a hidden window owned by no window of the game's, so the game's window stayed enabled and in
front, and the dialog could open unseen behind it. And godot's OpenGL 2D renderer gave a material's textures the units its own textures used: on a GPU with 16, a RetroArch pass of nine pictures or more read Godot's default normal and specular maps in place of two of its own (#4918, #4919). Godot's own canvas textures now have the lowest units and a material's follow them. And its SDL lets go of a removed controller: it counted a removed joystick's buttons with a `Uint8` as it let them go, which never ended for a joystick of 256 or more, and the game froze for good as an 8BitDo pad went to sleep (#4754; SDL's own fix, #15304, came in SDL 3.4.4, and Godot 4.7.2 carries 3.2.28). And its integer stretch, keeping the aspect, works out the letterboxed size in whole numbers: in floats it could fall short of a whole width or height and lose a scale that fits, so a 1604x720 screen showed the game at 2x with black bars where 3x fits (#5341). It is built as Godot builds its official one, with every renderer
the official one carries: OpenGL, Direct3D 11 through ANGLE, Vulkan and Direct3D 12, which the game's RENDERER offers
(#4875). Godot's build leaves out quietly a driver whose files it does not find (v1.4.0's template had neither ANGLE
nor Direct3D 12), so the workflow fetches each as Godot's own CI does, and a fetch that fails fails the build.

**Where it is built.** A pushed `rebirth-<Godot version>-windows-template-<n>` tag runs the fork's `rebirth_desktop_templates.yml`, which builds
it on a Windows runner and publishes it with its SHA-256 as the tag's release.

**How the game uses it.** `Tools/WindowsTemplate/release.txt` names the release, and
`fetch-template windows` fetches it into `godot/.rebirth-engine` and checks it against
`tools/windows-template/template.sha256`. The Windows preset names that file as its release template
(`custom_template/release` in `export_presets.cfg`), so a Windows export without it fails: it is never built on
Godot's own template. Its debug template names a file the fork does not publish, so a debug export fails too. A new template: tag the fork, then name the
release in `release.txt` and put its sum in `template.sha256`.

**Each branch names its own releases.** The release workflow and its tools are the public repository's main's, run for
every branch, but the fork's releases a branch builds on are named in the branch, each in `release.txt` beside the sums it
is checked against (the desktop templates', the Android engine's and the Gradle dependencies'), and the editor is the
release the branch's packages were built with (`Godot.NET.Sdk/<Godot version>-rebirth.<n>` is
`rebirth-<Godot version>-editor-<n>`). So moving main to new builds leaves every release branch on the builds it was
made with. The tools once named the releases themselves, and moving main to new ones failed every release branch whose
sums were of the old (#5341).

### The Linux AppImage (#4966)

**What it is.** The same files as the machine's tar, packed as an AppImage: one file to download and run, whatever the
distribution. `Tools/Release package-rebirth-appimage-<machine>` makes it: the AppImage project's own runtime
(`APPIMAGE_RUNTIME_RELEASE`, checked against `tools/appimage/runtime.sha256`) with a SquashFS of the files after it.

**How it runs.** An AppImage is mounted where nothing can be written, and the game keeps its assets, saves, options, mods
and renderer in its own folder. So its `AppRun` (`tools/appimage/AppRun`) lays the game out in the folder
`SuperMetroidRebirth` beside the AppImage, once for each build (told by a hash of its files, `build`), and runs it from
there: the game itself knows nothing of AppImages. Where the AppImage lies in a folder that cannot be written, that folder
is in the player's home instead, `~/.local/share/SuperMetroidRebirth` (`$XDG_DATA_HOME`, #5076). A newer AppImage lays its
programs over the old ones and leaves the player's files.

**What checks it.** The Linux job runs each AppImage once (`--appimage-extract-and-run`, as a runner has no FUSE), and the
game laid out of it says its version.

### The Linux build for ARM64 (#4810)

The Linux job builds for x86_64 and for ARM64, each on a runner of its own kind, as the game is compiled ahead of time only
for the machine it is compiled on. Both run on our own template, below; the ARM64 one is the preset `Linux ARM64`, whose
pictures are in the formats ARM's graphics chips have, as Android's are.

### The Linux game's export template (#4946)

**What it is.** Godot's C# Linux release template, for x86_64 and for ARM64, built from the branch `rebirth-4.7.2-linux-template` of our
fork: the Windows template's branch, so it carries the same SDL fix (#4754) and stretch fix (#5341), with a workflow of its own. Godot reads
controllers through SDL on Linux as on Windows, and the official template froze the same way. It is built against
glibc 2.28, as Godot's official one is, in the manylinux 2.28 image, so it runs wherever the official one does (the
game compiled ahead of time asks for the runner's newer glibc in any case, #4708).

**Where it is built.** A pushed `rebirth-<Godot version>-linux-template-<n>` tag runs the fork's `rebirth_linux_template.yml`,
which builds it in that image and publishes it with its SHA-256, and the glibc it needs, as the tag's release.

**How the game uses it.** As the Windows one: `release.txt` in each machine's folder names its release, `fetch-template linux`
(x86_64) and `fetch-template linux-arm64` fetch it into `godot/.rebirth-engine` and check it against
`tools/linux-template/template.sha256` and `tools/linux-arm64-template/template.sha256`, and each Linux preset names its
file as its release template; its debug template names a file the fork does not publish.

### The Android build's Gradle dependencies

**What it is.** One archive of every dependency Godot's Gradle build fetches for the Android export, with Gradle's own
distribution. The release builds offline from it, and never asks Maven Central. Fetched afresh each time, a few hundred
small files from a runner's shared address, they met Maven Central's rate limit (429) and failed v1.4.0's first build.

**Where it is made.** The fork's `rebirth_android_gradle.yml`, run by hand with the game's commit and a release name
(`rebirth-<Godot version>-android-gradle-<n>`), runs the game's release export from an empty Gradle home on the runner image the
release uses, and publishes what Gradle fetched (`caches/modules-2`, `wrapper/dists`) as `android-gradle.tar.gz`, with
its SHA-256. Gradle's daemon log is followed into that job as it runs, so a download waited out shows as it happens.

**How the game uses it.** `Tools/AndroidGradle/release.txt` names the release, and
`install-android-gradle` fetches it, checks it against `tools/android-gradle/gradle.sha256`, unpacks it into the Gradle
home and puts an init script there that runs every build offline. A dependency the archive lacks fails the build at once,
naming it. A new Godot release, a change of the Android preset that needs other dependencies, or a missing one: run the
workflow again, then name the new release in `release.txt` and put its sum in `gradle.sha256`.

### The Android game's engine (#4818)

**What it is.** The Android game runs on our own build of Godot's engine. It is Godot's C# Android release template,
built from Godot's own release with a build profile, which leaves out the classes and build options the game does not
use, and seven changes to Godot's code, below.

**Where it is built.**
- The branch `rebirth-4.7.2-android-engine` of our fork, MrJackSpade/godot, holds Godot's `4.7.2-stable`, the profile
  (`rebirth.gdbuild`) and the workflow `rebirth_android_engine.yml`. Godot's own CI is not carried there.
- A pushed `rebirth-<Godot version>-android-engine-<n>` tag builds the template as Godot builds its official one, with `build_profile=rebirth.gdbuild`.
  The branch's seven changes to Godot's code:
  - The C# module refuses a call of a method the engine was built without, saying so, where it would have followed
    a null pointer. Our GodotSharp looks such a method up as none, since the game's bindings are made from Godot's
    whole API.
  - Godot's OpenGL 2D renderer gave a material's textures the units its own textures used: on a GPU with 16, a RetroArch pass of nine pictures or more read Godot's default normal and specular maps in place of two of its own (#4918, #4919). Godot's own canvas textures now have the lowest units and a material's follow them.
  - A lost OpenGL context is reported, where it crashed the game (#4934). The Retroid Pocket Classic's Adreno A12,
    drawing the heaviest RetroArch filters (artcnn's `c4f32`, nnedi3's `nns32` and `nns64` at 4x), drops the context
    and everything in it and says so in nothing: no GL error, no EGL error, and no reset even in a context made to
    report one (`EGL_EXT_create_context_robustness`, tried and left out for that). Every call then does nothing, and
    the 2D renderer copied into the null pointer of its next buffer map. OpenGL refuses a map only with an error, so
    the 2D renderer now takes a map refused with none as the context lost: the rendering server draws nothing more and
    emits `context_lost` once, as the frame ends. The game hears it on Android (`GameLoop`), sets aside the preset
    whose filter was drawn (`UndrawablePresets`) and starts again.
  - On a PowerVR card the 2D renderer copies its buffers of items and lights with `glBufferSubData`, where it maps them
    with no synchronization on every other (#4898). It was tried for a Moto G56 (PowerVR BXM-8-256), which shows whole
    pictures of some frames before again, and did not cure that.
  - On a PowerVR Rogue or BXM-8-256 card Vulkan compiles one shader or pipeline at a time (#4898). Their driver's compiler
    crashes when it is called on several threads at once, as Godot calls it. It is Godot's own fix
    (godotengine/godot#123614), which 4.8 has and no 4.7 release does: moving to 4.8 leaves it out of ours.
  - Integer stretch works out the letterboxed size in whole numbers, as the desktop templates' does (#5341).
  - A controller's vibration is felt on the controller (#5245). Godot recorded `start_joy_vibration` and nothing on
    Android read it, so no controller rumbled. Each update a joypad's request is passed to its own vibrators
    (`InputDevice`'s, two of them taking the strong and the weak magnitudes as SDL's rumble does), and a joypad's info
    (`Input.get_joy_info`) says whether it is a controller of its own or the device's built-in controls (`external`,
    which Android says from 10 on; before, every one is taken as its own). The game shakes the device for its built-in
    controls and for touch.
- The tag's release holds the stripped engine, its symbols, `libc++_shared.so`, the classes of Godot's Java library built
  from the branch (`classes.jar`, #5245), the profile and their SHA-256 sums.

**How the game uses it.**
- `Tools/AndroidEngine/release.txt` names the release, which `prepare-android-template` and
  `Tools/AndroidEngine/BuildTemplate.cs` fetch.
- It checks each file against `tools/android-engine/engine.sha256`, and requires the release's profile to be
  byte for byte the repository's `tools/android-engine/rebirth.gdbuild`.
- It then swaps the two libraries and the Java library's classes into a copy of the export templates'
  `android_source.zip` (its `godot-lib.template_release.aar`), so the engine and the Java it calls are of one branch,
  written to `godot/.rebirth-engine/android_source.zip`. The Android presets name that file as their source template
  (`gradle_build/android_source_template` in `export_presets.cfg`); Godot installs the build template from it and
  refuses to export from a build template installed from anything else, so an Android export without it fails: it
  is never built on Godot's own engine.
- It also makes the game's activity `singleTask` in that copy's `src/main/AndroidManifest.xml`, in place of
  Godot's `singleInstancePerTask`. A launcher that asks for another task even when the game's is open (the AYN
  Thor's) otherwise starts a second copy; Godot runs one engine a process, so the app force quits instead of coming
  back.
- The release workflow does this before its Android export, and `godot/android-movie.ps1` before the movie's, so the
  movie plays on the engine players get. The installed templates are not touched.

**The APK compresses its native libraries** (`gradle_build/compress_native_libraries` in `export_presets.cfg`,
#4823): the game's and the engine's libraries are stored deflated, 126 MB of APK down to 48 MB, and Android unpacks
them as it installs. The installed game takes that much more room on the device, which a download from GitHub, not a
store's split APKs, is worth.

**The profile.** `tools/android-engine/BuildProfile.cs` writes it. It does what the Godot editor's "Detect from
Project" does, step for step, from the project:
- the classes the project's scenes, resources and imported files use;
- the classes the Android build's compiled game names (its `Engine.dll`), which the editor leaves to its
  "force detect" field;
- Godot's always-needed classes and the classes they depend on, with every class's parents;
- the build options decided from those classes and the project's settings, and those of the renderers the player may
  choose in the game (`ChosenInPlay`, #4898): Vulkan, by Godot's Mobile renderer and by Forward+, besides OpenGL;
- Godot's modules the game does not use (`ModulesLeftOut`, #4823), which the editor does not decide. It refuses to
  write the profile if the game uses a class of one, if the project holds a file of one's format that it does not
  import, or if an import needs one. What the game reads at run time from outside the project (mods' pictures, a
  RetroArch preset's) it cannot see: the image loaders those may need, BMP, TGA and JPEG, stay.

It holds the editor's tables for Godot 4.7.2 and refuses another Godot. Run it after an Android export:

```text
dotnet run tools/android-engine/BuildProfile.cs -- godot godot/.godot/mono/temp/obj/ExportRelease/linux-bionic-arm64/Engine.dll <GodotSharp.dll the game builds against> tools/android-engine/rebirth.gdbuild
```

**When the game starts using a class the profile leaves out**, the Android game fails when it reaches that class, and
only there. To take it in:
1. Write the profile again.
2. Commit it to the fork's branch and push a new `rebirth-4.7.2-android-engine-N` tag.
3. Name that release in `Tools/AndroidEngine/release.txt`, and put its sums in `engine.sha256`.

**Moving to a new Godot release** means a new branch from that release, the editor's tables in `BuildProfile.cs`
compared with its `editor_build_profile.cpp`, and the template folder `GODOT_TEMPLATES`.

### Our Godot editor and its C# packages

The repository's Godot projects (the game, `Game`; its checks, `Tests/Windows` and `Tests/Android`; the diagnostics,
`Diagnostic/Windows` and `Diagnostic/Android`) are built, checked, imported and exported with our own build of Godot's C# editor, never the
official one. Each holds the folders it shares with the others at the top of its `res://`: `filesystem/resource_folders`
in its `project.godot` names each folder (`"engine": "../Engine"`), which Godot's editor does not have. In our editor,
and in a game it runs from its folders, a `res://` path in one of them is a file of that folder; the editor scans,
imports and exports them as the project's own, and listing `res://` gives each as a folder. An exported game reads its
pack, which holds the files at their `res://` paths already, so the export templates have no part in it.

**What it is.** The branch `rebirth-4.7.2-editor` of our fork, MrJackSpade/godot: the Linux template's branch (so the
desktop templates' fixes, which a game the editor runs shows as the released one does), the three C# fixes below, the
resource folders, and `Godot.NET.Sdk` reading the setting, so that a script compiled from one of the folders is given its
`res://` path there.

Godot's C# library, GodotSharp, carries three fixes:
- **#4807, pinned pointers.** Godot's calls into the engine took a pointer to a struct inside a managed object
  (a `StringName`'s, an `Array`'s) without pinning it, and a finalizer frees such structs through those calls. A GC
  that moved the object meanwhile let the engine write into its old place and corrupt the GC heap: the Android game,
  compiled ahead of time, crashed within minutes of the attract demos. Mono pins what the stack points at, so the bug
  does not show there. The fix is one commit to `UnmanagedCallbacksGenerator.cs`.
- **#4817, a script's native class named without reflection.** Godot found a script's native class by reading the
  private static `NativeName` of the bindings' class it derives from, by reflection. Once the Android build stopped
  rooting GodotSharp whole, that field's metadata was trimmed, and no script had a native class.
  `GodotObject.InternalGetClassNativeBaseName` now takes the class's `GodotClassName` or, without one, its C# name,
  which is the engine's for all 994 generated classes.
- **#4818, methods the engine lacks.** A class's methods are all looked up as it is first used, and the lookup threw
  for any the engine does not have. The Android game's engine, built with a build profile, leaves out some methods
  of classes it keeps (a `Viewport`'s physics picking, without physics), so such a class could not be used at all.
  A method the engine lacks is now looked up as none. The engine (on its own branch, below) refuses a call of it,
  saying so, if one is ever made.

**Where it is built.** A pushed `rebirth-<Godot version>-editor-<n>` tag runs the fork's `rebirth_editor.yml`, which
builds the editor for Windows x86_64 and Linux x86_64 and ARM64, the machines the game's releases are exported on, each
with its C# assemblies, and Godot's four C# packages (`Godot.NET.Sdk`, `Godot.SourceGenerators`, `GodotSharp`,
`GodotSharpEditor`) at the version `<Godot version>-rebirth.<n>`, and publishes them as the tag's release with their
SHA-256. The numbers go on from the GodotSharp packages built before the editor was (`4.7.2-rebirth.1` to `.4`): the
first editor tag was `rebirth-4.7.2-editor-5`, and the one in use is `rebirth-4.7.2-editor-7`, which carries the desktop templates' stretch fix (#5341), and whose Linux editors are built on
the oldest runners, as the game's Linux releases are, an editor running only on its glibc or a later one. A changed
package always takes a new version, as NuGet caches a version
once. Godot's own version stays `4.7.2.stable`, by which the editor finds its export templates.

**Where it is used.** The packages are in `Game/packages`, which the repository's `NuGet.config` names as a package
source, and every Godot project names the SDK at that version (`Godot.NET.Sdk/4.7.2-rebirth.7`) and its own
`TargetFramework`: the editor rewrites a project file whose SDK is not its own or that names no target framework
itself. The editor goes where `GODOT4_BIN` names it, at user scope. A new editor: tag the fork, put the release's
packages in `Game/packages` in place of the last ones, name their version in the projects, and install the editor. The
release workflow takes the editor the projects' SDK names (`release.py layout`).

**Moving to a new Godot release** means a new branch from that release with these changes, and a tag of that version.

## One-time GitHub configuration

The private repository's `restricted` environment holds `PUBLIC_DEPLOY_KEY`, the private half of the public
repository's write deploy key. The public repository holds the variable `RELEASE_CODE_BASE` and, in its `restricted`
environment, the secrets below.

Repository Actions secrets:

- `ANDROID_KEYSTORE_BASE64`: base64 bytes of the existing compatible Android keystore.
- `ANDROID_KEY_ALIAS`, `ANDROID_KEY_PASSWORD`, `ANDROID_STORE_PASSWORD`: signing identity.
- `DISCORD_RELEASES_WEBHOOK_URL`: webhook created in the Discord **releases** channel.
- `DISCORD_TEST_RELEASES_WEBHOOK_URL`: webhook created in the Discord **test releases** channel.

Repository Actions variables `DISCORD_RELEASES_CHANNEL_ID` and `DISCORD_TEST_RELEASES_CHANNEL_ID`
identify those channels. A full release (`v1.2.0`) is announced in the releases channel; a test
release, any tag with a pre-release suffix (`v2.0.0-unstable.2`; earlier test builds were `-test.N`), in the test releases channel.
The notifier additionally verifies server `1547270817312809112` before sending.
Keep the keystore backed up privately. The workflow decodes it into a temporary file,
passes passwords using MSBuild's `env:` mechanism, and deletes its temporary copy in
`finally`. No secret belongs in a workflow file, Git commit, release asset, or log.

This workflow does not submit the APK to an app store.
Android version codes are the workflow's run number plus the public repository's variable `RELEASE_CODE_BASE`
(reruns retain the same code). It is 229: the private repository's last release run was 228, its code 229, and the
public repository's runs are counted from 1. Recreating the workflow resets the run counter: raise the variable above
the last released code before shipping another update.

## Discord delivery and retries

The announcement runs in the publishing job after release publication. It disables
mentions/link embeds, and waits for Discord's message receipt. It names the version and links the release.
Missing configuration or a failed send makes the job fail visibly while keeping the
already-published GitHub release available.

The release body keeps a hidden `discord-release` JSON comment recording the send intent
and then the confirmed message ID. Rerunning a completed release updates that message
instead of posting another one. Published binaries are not overwritten on a rerun.
If the receipt remains `pending`, delivery is uncertain and automatic retries stop:

1. Inspect the release's channel for the exact tagged release link.
2. If it arrived, edit the hidden receipt to `status: "sent"` and add its
   `message_id`, retaining the `webhook_id` and `run_id` fields.
3. Only after confirming no message arrived, remove that pending comment and rerun.

Do not delete a sent receipt or replace the webhook to bypass reconciliation. A webhook
cannot make sending to Discord and saving the GitHub receipt one atomic transaction.

Actions permissions are read-only for builds; only the publishing job receives
`contents: write`. Credentials are scoped to their signing/notification steps, and official
actions are pinned to commit SHAs. Anyone allowed to push release tags can execute release
code with these credentials; restrict release-tag creation to trusted maintainers.

References: [GitHub tag triggers](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows),
[Android signing properties](https://learn.microsoft.com/en-us/dotnet/maui/android/deployment/publish-cli?view=net-maui-10.0),
and [Discord webhook receipts](https://docs.discord.com/developers/resources/webhook).
