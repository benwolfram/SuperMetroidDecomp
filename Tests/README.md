# Tests

Everything that checks the game and its tools, and everything those checks read. It is kept apart from the code that
ships, so that no build of the game carries a check, a recording or a fixture, and so that what judges the game is
in one place.

The game is judged by the recorded movies: each is played through the game, and the game must match the cartridge
frame by frame from the same inputs. The checks below confirm a change; the movies confirm that play still matches.

## What goes here

| Folder or file | What it holds |
| --- | --- |
| `Windows/` | The checks' Godot project on a computer: the engine, the game and the checks are folders of its `res://` (`res://engine_tests`, `res://game_tests`). The checks, the movies, the capture scenes and the recorder run in it. |
| `Android/` | The checks' Godot project on an Android device: the movie played on the device's own GPU and runtime (`android-movie.ps1`), compiling of the checks only what the movie needs. |
| `Engine/` | Checks of the shared engine (`../Engine`), and the runner that finds and runs every check (`TestRunner.cs`, `test_runner.tscn`). The checks are Godot C# classes, run in the editor's build of the checks' project. |
| `Game/` | Checks of the game itself (`../Game/game`), the movies' player (`movies/`), the recorder (`tools/recorder`), and the scenes that take screenshots of the game for a visual change (`fx_shots.tscn`, `shot_sheet.tscn`, `blast_sheet.tscn`). |
| `Diagnostic/` | Checks of the diagnostic (`../Diagnostic`): its frame summary and what its launcher says to it. |
| `Tools/` | Programs that make, convert and check test data, and the checks that read the project's sources as text. Each has its own notes. |
| `TestFixtures/` | What the checks read: the recorded movies that judge the game (`replay-traces/`, one folder each), captures of the cartridge, the movies they came from, and an example mod. |
| `GlitchDemos/` | Recorded movies of glitch techniques, the sources of some of the movies in `TestFixtures`. |
| `NativeCaptures/` | What the native capture tools recorded of the cartridge running a movie, before it was converted into a movie's trace. |
| `InputRecordings/`, `DebugStates/`, `Saves/` | Recorded inputs, saved states and save slots used while testing. |
| `TestTemp/`, `Out/` | The output of checks, probes and local builds. Neither is kept in Git. |
| `check.ps1` | Builds the checks' project, has Godot import it where that is due, and runs the checks. |
| `movie.ps1`, `android-movie.ps1` | Play a recorded movie through the game, on the computer or on an Android device. |
| `record.ps1` | Renders the attract sequence, or a movie, as a video through the recorder. |
| `check-editor-types.ps1` | Checks the types the editor's scenes name. |

## Why it is its own folder

A check is never part of the game. Keeping every check, recording and fixture here means the game's own folders hold
only what is played, a build of the game cannot pick one up by accident, and anyone looking for how a part of the game
is confirmed finds it in one place.
