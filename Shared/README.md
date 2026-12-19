# Shared

The code the game shares with the programs beside it: the asset extractor (`../Extractor`), the map maker
(`../Mods/randomizer/Tools/MapMaker`) and the tools that check the project. Nothing here references Godot or the game, so each of those
programs builds and runs on .NET alone, and reads and writes the game's files exactly as the game does.

## What goes here

| Folder | What it holds |
| --- | --- |
| `Core/` | Exact numbers the game computes with (`Shared/`), the classes of the game's data files (`Values/`, laid out as the engine and the game are), and how those files are read and written (`Json/`). |
| `Randomizer/` | The randomizer's logic: which items and doors a world can have, and whether a world can be finished. The game runs it, and the map maker judges its maps by it. |
| `Scripting/` | What runs the code a mod carries: Luau, behind a boundary another language could stand behind too. `native/` holds Luau's C++ source, the game's bridge to it, and the program that compiles them (`build.cs`). |
| `Generators/` | The source generators the projects run as they compile: `Json/` writes the readers and writers of the data files, `Mods/` joins mods' code to the game and writes the reference of what mods reach, and `Shaders/` lists every shader the game draws with. |

`Directory.Build.props` gives every project here the same settings: the latest C#, nullable references, documentation
comments, and warnings treated as errors.

## Why it is its own folder

The game, the extractor and the tools must agree on every number and every file. Keeping what they share in projects
of its own, free of Godot, is what lets all of them use one copy of it rather than each keeping their own.

A project's folder is its namespace with its parts in reverse order, without the product's name (`Rebirth.Json.Generator`
is `Generators/Json`), and every generator is in `Generators/`.
