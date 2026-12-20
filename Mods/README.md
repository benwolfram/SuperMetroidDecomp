# The project's mods

This folder holds the mods the project makes itself, and this page holds the rules they are made by: for a mod here,
and for anything added to the game so that mods can reach it. [The manifesto](../docs/manifesto.md) (section 6) says
what a mod is and wins over this page. How to make one is in [How mods are made](../docs/making-mods.md),
[Making mods](../docs/modding.md) and [Adding to the game](../docs/modding-new-things.md); every function, file and
name a mod reaches is in [the reference](../docs/mod-api/README.md).

## This folder

- `mods.json` describes every mod here: its name, maker, description, tags and options.
- `<id>/Release/` is the mod: its files, each at the path of the asset it is laid over, and `options/<option>/` for
  each option's.
- `<id>/Tools/` and `<id>/Tests/` are what makes and checks it. Neither is installed.

Rules of the folder:

1. **A mod has no versions.** It is one folder, changed in place. Never add a folder for a version, or a version to
   `mods.json`.
2. **Its `revision` is not written by hand.** GitHub Actions raises it when a file under `Release/` changes on main,
   and the game offers the mod as an update by it.
3. **`mods.json` is read by games already released**, as it stands on main, and they refuse a key they do not know.
   A fact newer games need goes in the mod's own `needs.json`.
4. **A word a mod adds is given in every language the game has.**

## What a mod is held to

1. **A mod is held to less than the game is.** The player chooses to install it, and whoever makes it answers for its
   being whole. That is the reason a thing is put in a mod.
2. **The base game, with no mod on, is as it was.** What a mod needs changed in the game is held to the game's
   standards, and changes nothing and slows nothing until a mod uses it.
3. **What the game has beyond the cartridge is an option or a mod.** A new way for something to look, sound or play
   goes in a mod before it goes in the game.
4. **A feature moves whole.** When something is moved into a mod, all of its family goes with it, and the game's
   settings for it are removed. Parts a player may want apart are the mod's options, not mods of their own.
5. **A saved game holds nothing of mods.** It is played with the mods as the MODS page has them.

## How the game is opened to mods

These are the patterns. Something new for mods is built as one of them, or is a new pattern written here first.

### 1. The game is made of the parts a mod is made of

The definition, the placement, the ability, the decision and the moment. A thing the game does that a mod should be
able to do is built from those parts in the game itself, so that the mod's way and the game's way are one way. A thing
only mods use may be in the engine or the game, and is looked at harder for it, since playing the game does not show
whether it works.

### 2. Data first, then shaders, then code

- What data can say is said in data: it is shorter, and cannot hang or fail in play.
- What is drawn is a shader wherever it can be, for speed. A simulation is a shader pass that reads its own last
  frame, not a loop in code. Nothing is read back from the graphics card.
- Code, which is sandboxed Luau and nothing else, is for what neither can do. In a look it sets a shader's values and
  answers what happens; it does no work pixel by pixel.

### 3. Leave a function out and the game does as it does; give it and yours is done

A file of a mod's code returns a table of functions, and the game calls each by its name. This is the one way a mod
takes the game's place in anything:

- A function left out changes nothing.
- A function given is called in place of the game's own.
- An empty function is how a mod switches the game's own off.
- The function can have the game's own done, where it wants that and something more (`self:draw_base()`).
- Where two mods give the same function, the higher mod's is called.
- The game finds each function once, as the code is loaded, not each time it would call it.

**There is no second system of flags** that says what a mod takes over. If a mod should be able to replace something,
the game gives that thing a function by name; it does not add a setting, a list in data, or a switch.

Where the game asks depends on what its own node is:

- A node play needs (a liquid, which holds its level; a pickup; an enemy) is always there, and asks within its own
  drawing: `draw_<name>`.
- A node that is only looked at is never made when a mod gives its function, and the mod makes its own: `load_<name>`.

### 4. Things are replaced through their functions, not by their pictures

A mod may replace a picture's file, and that is all a picture's name is for. Nothing finds a thing by its picture's
folder or name to change how it is drawn. A thing that a mod should be able to draw anew knows what it is, by its
definition or data file, and offers a function.

### 5. Look and play are kept apart

- **A look sees, and cannot touch.** Everything it is handed is read-only. It runs outside the update, by a clock of
  its own that holds when play holds, and its chance is its own, never the game's. So it cannot change a recording,
  and stays on under TAS SYNC.
- **What changes play is a decision or a moment**, answered in data or code, and is set aside under TAS SYNC.
- **A mod that does both keeps them in separate options**, so that its look stays on when its play is set aside.
- **Sound, timing and the thing itself stay the game's** when a look draws the thing anew.

### 6. What only the game knows, it says by name

Where something happens that a mod could not work out by watching, the game says so: a moment, for what play may
follow; a signal or a cue, for what only a look follows. A mod does not find it out by reading positions or pictures
each update, and the game adds no event of one class for one effect.

### 7. A mod's code is kept apart

It reaches no files, no network, no clock, no other mod, and none of Godot's own nodes: only what the game offers it.
An error says which mod, file and line. Nothing stops code that never ends but the player, who is told which mod it
is.

## Graphics are mods

New graphics are made as mods, by the patterns above, and are not added to the core game. The part of the mod API
they are made with is the **look**: a folder of a mod, `looks/<name>/`, holding data, shaders and, where needed, code,
attached by its data to rooms, to things by their definition, to the HUD or to a screen. The game's own effects in
depth and the VISOR HUD are to be looks too, so that the game uses what mods use.

The look is planned and not yet built: [#5311](https://github.com/MrJackSpade/SuperMetroidDecomp/issues/5311) holds
the plan, and this section is brought up to date as it is built.

What stays in the game: what every look needs (the look's clock, the settings of the display such as SOFT FLASHES and
REDUCED MOTION, the lighting itself), whatever changes play, and the menus and the title.
