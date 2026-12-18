# Diagnostic

The frame-time diagnostic: builds of its own, not the game, that measure how the game runs on a player's own machine,
with their settings, renderer and mods, and pack what they measured into a report the player can send. Each plays the
title's demos unattended and times every frame.

## What goes here

| Folder | What it holds |
| --- | --- |
| `Windows/` | The Windows diagnostic's Godot project, `SuperMetroidRebirthDemos.exe`: its own build of the game, which plays the demos and reads the assets of the game it is shipped beside. Its export carries, of the game's things' scenes, only those the demos use (`Shared/addons/demo_export`). |
| `Diagnostic/` | The Windows diagnostic's launcher, `SuperMetroidRebirthDiagnostic.exe`, a .NET program shipped beside the game. It asks once for an administrator's rights, which Windows' CPU recorder needs, starts the diagnostic's build, records the CPU while it plays, cuts the recording down to the build's own threads, and packs the frame times and the recording into parts small enough to send. |
| `Android/` | The Android diagnostic's Godot project, an app of its own beside the game. Android lets no app read another's files, so it makes its own assets from the ROM the player chooses, as the game does, and asks for the folder of the player's files, which holds their options and mods. It records the device while the demos play and saves its report where the player chooses. |
| `Shared/` | What both diagnostic builds share: their start of the game's loop, the timing of every frame and its summary, what the game shows around play in them (no title: the demos straight through), the plugin their exports leave out what no demo uses with, and the part of the game they compile (`Diagnostic.props`). |
| `Zpaq/` | The zpaq compressor's library and the bridge to it, which the Windows launcher packs its report with. It is compiled as the launcher builds. |

## Why it is its own folder

The diagnostic is a tool for working out a player's problem, not part of the game: none of it appears in the game's
menus, the game holds none of its code, and a player who never runs it never meets it. Each diagnostic is a build of
its own, which compiles of the game only what playing the demos needs, and gives its own part where it differs from the
game, as partial classes of the game's.
