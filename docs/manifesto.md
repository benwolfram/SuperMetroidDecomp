# The manifesto

Super Metroid: Rebirth is Super Metroid written new in Godot: the same game, frame for frame, in a program designed the
way a Godot game is designed today. This document explains what the project is trying to be and the principles its design
follows. Start here if you want to understand the project, or to change it.

[The architecture guide](godot-architecture.md) says how the game is built by these principles, and
[the type system](godot-types.md) says what each kind of thing in it is and where it belongs. Where they disagree with this
document, this one is right and they need correcting.

## 1. What matters, in order

1. **The game plays as the cartridge does.** (Section 4.)
2. **The code is clean, and designed as a Godot game.** (Section 3.)
3. **It looks and sounds as the cartridge does,** or better where the player chooses so.

Where two of these conflict, the higher wins. When it is not clear that a change touches play at all, favour the cleaner
design: a recorded movie will find a break in play, and nothing will find a bad design.

Two things hold throughout:

- **It can be changed by people who did not write it.** Its assets are open files, its values are data, and a mod changes
  the game by the same means the game itself is made of. (Section 6.)
- **It is fast everywhere it ships.** Windows, Linux and Android, each compiled ahead of time to native code.

## 2. The layers

| Layer | Where | What it is |
| --- | --- | --- |
| Shared core | `core/` | What the game and the asset maker both need and Godot has no part in: exact numbers, the classes of the data files and how they are read, the randomizer's logic. |
| Engine | `godot/engine/` | Every system another game of this kind would want unchanged: the loop, rooms, collision, the base of each kind of thing, menus, mods. Nothing in it is Super Metroid's. |
| Game | `godot/game/` | Super Metroid: Samus, each enemy, boss, object, room and screen, as thin classes on the engine's. |
| Assets | made from the player's ROM | Pictures, sounds, layouts, words and values, in plain formats. Never distributed. |
| Mods | the player's own | Laid over the assets. |

- The engine knows nothing of the game. The test for what belongs in it: **would a different metroidvania built on it want
  this, unchanged?** If not, it is the game's.
- The engine holds nothing that nothing uses. A base, a setting or a default that neither the game nor a mod reaches is
  removed.
- The asset maker (`extractor/`) is a separate program that reads the ROM. The Android game alone carries it inside, since a
  handheld has no computer beside it to make the assets on.
- Behaviour and structure are code. Anything that can be data is data: art, sound, layouts, numbers and words.

## 3. Design

- **Design it as a Godot developer would today,** one who knew exactly how the game should play and had never seen the
  original's code. If something would not be built that way, it is not built that way here.
- The original's code, and the C# port this project began as, say **what happens** in the game. They are never a reason for
  **how it is organised**.
- **A thing does its own work.** What is particular to one enemy, item or object is in it. What several share is a part each
  of them holds, or a base they share; a shared base is the engine's if another game would want it.
- **The game's state has one owner.** An enemy, a boss, a room, the world: each holds its own, and everything else asks it to
  change. None of it is global. What is outside the game, such as the controller last pressed, is global, as there is only
  one computer.
- **The order of an update is fixed and written down.** One thing tells another by calling it, at a known point in that
  order, never by leaving a message to be handled later.
- **Code asks what a thing can do, not what it is.** A question about Samus, a piece of equipment or an enemy is asked of an
  interface or an ability named for the question.
- **An error stops where it happens** and says what is wrong. Nothing is swallowed, guessed at or quietly replaced.
- Code that is risky to change is restructured until it is not, and then changed.

## 4. Plays the same

- From the same inputs the game gives the same results on every update, from power-on to the ending: places and speeds,
  energy and ammunition, what is hit, hurt, killed, spawned and collected, chance, rooms and progress.
- How it gets there is free. What the program keeps inside, and the order it works in, may differ wherever nothing a player
  can observe does.
- **Recorded movies judge it.** Whole playthroughs are played through the game from their recorded inputs, and each must
  agree with the cartridge on every update to its end. They compare what can be observed, not the cartridge's own workings.
  ([How](smv-gameplay-parity.md).)
- A known difference in play is a defect, never an accepted end state.
- Two things are left out on purpose: the hardware's slowdown, and glitches that cannot be reproduced without the whole of
  the cartridge's memory. A glitch whose effects can be bounded is reproduced.
- What the project adds beyond the cartridge is an option or a mod, and the cartridge's way of playing is always there to
  choose. **TAS SYNC** holds play to it.

## 5. Quirks

The original is full of odd behaviour that players know and use.

- A quirk a player can observe is kept, in the one thing it belongs to, with a comment saying what it reproduces.
- A quirk of this game that touches what the engine owns goes in the game's compatibility layer (`game/compatibility/`):
  the engine offers a narrow, named place to supply something else, and the compatibility layer supplies it.
- A quirk no player can observe is not carried over.

## 6. Mods

A mod is files laid over the game's own ([Making mods](modding.md)). It changes what is there, its pictures, music, words,
filters and values, and it adds to it ([Adding to the game](modding-new-things.md)), by these principles:

- **The game is made of the parts a mod is made of.** Those parts are the **definition** (the data file that says what a thing is), the
  **placement** (what stands where in a room), the **ability** (what a piece of equipment grants), the **decision** (a named
  question with a default answer) and the **moment** (a named point in the update where something has happened).
- **Mods are for building in what the game has not.** Something may be added for mods that the game itself does not use. It
  is looked at far harder than what the game uses, since playing the game does not show whether it works.
- **A mod is held to less than the game is.** A player chooses to install it, and whoever makes it answers for its being
  complete and working, those in this repository (`Mods/`) among them. That is why a thing is put in a mod. It holds for as
  long as the mod leaves the base game as it was: what is changed in the base game for a mod is held to the game's
  standards.
- **Data first.** What data can do is done in data. Code is for what it cannot.
- **A mod's code is kept apart** from the player's files, the network, the system and other mods, and reaches the game only
  through what the game offers it.
- **An error in a mod** says which mod, file and line.
- **A saved game holds nothing of mods.** It is played with them as the player has them now.
- With no mod on, none of this changes the game or slows it down.

A room is a data file too, which Godot opens and saves as a scene, for the game's own rooms and a mod's alike.

## 7. Documents

- A document says how the project is now. What was planned, tried or decided on the way is in the tickets and the history.
- A change that makes a document wrong corrects it in the same change.
- A document does not repeat what the code says about itself. How a class works is in its own comments.
