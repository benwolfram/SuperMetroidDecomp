# Mods

**English** · [Español](mods.es.md)

A mod changes what the game shows, plays or uses: its pictures, music, sounds, words, filters, or the values its play
is made of. Mods are found, installed, switched on and off, updated and uninstalled on the **MODS** page of the
title screen. They are kept in the game's own data, so an update of the game, and the assets being made again from your
ROM, leave them as they are.

## The MODS page

On the title screen, choose **MODS**. The page reads what the repositories offer as it opens. Its rows,
**INSTALLED**, **BROWSE** and **REPOSITORIES**, each show at the right how many they hold, and INSTALLED shows ↑ and
how many while updates wait. Under a rule, the page says what the chosen row holds. **A OPEN** opens a row and
**SEL IMPORT** imports a file (below).

The pages under MODS stand in the pause screen's options frame. The path from MODS is at the top, as
MODS > INSTALLED; where it is too long it loses its start, not its end. A mod's page has the mod's name large under
the path. The chosen row stands on a band, with its value at the right, and under a rule the page says what that row
does. On a wide display a mod's picture and its version, maker and update stand at the right of the rows,
on INSTALLED and BROWSE for the mod under the cursor; on a narrow one they stand under the name on the mod's own page.
A mod with more than one picture has a strip over the picture's foot: L, which of how many, and R. L and R turn its
pictures there, in the lists and on its page. No page has a BACK row: **B BACK** in the corner goes back.

- **INSTALLED** lists the mods you have installed, A to Z, each with its version and **ON** or **OFF**. Where a newer
  version is offered, ↑ and that version stand in place of the version, lit. **X SWITCH** switches the mod under the
  cursor on or off, and **SEL IMPORT** imports a file, as on MODS. Where two mods change the same thing, the one
  installed first wins. Choose one for its page:
  - **SWITCHED ON** switches it on or off. Switching it on switches on each mod it needs that is off, so two mods that
    need each other go on together. A mod is held at OFF while a mod it needs is not installed, is installed at a
    version it does not take, or is off and cannot go on itself (it is not made for your game's version, its code is
    for another, or it cannot be beside a mod that is on or would go on with it), and while it is not made for your
    game's version; the page says which, however deep (a mod it needs that needs a mod not installed names that one),
    and why, and the game does not load it while it is held.
  - Each of its options, if it has any, by the name the mod gives it, switches that part of the mod on or off on its
    own. With the cursor on an option, the page says what it does. While the mod is switched off or set aside its
    options are grey and do not change, and the page says why.
  - A page of the mod's own, if it has any, opens by the name the mod gives it.
  - **NEEDS**, one row for each mod it needs, with the versions it takes, dim while that mod is installed at one of
    them and on; choose it for that mod's page.
  - **DETAILS** shows its details as a table over its description. Up and down scroll the description.
  - **PICTURES**, for a mod with preview pictures, shows them over the whole screen, from the one L
    and R turned to. Confirm, tap, R, or press or swipe left and right for the next, L or a tap on the corner's L for the one before; the corner
    says which of how many it is. Cancel or **B BACK** goes back, to the picture shown last. Where its pictures could not be downloaded, the
    page says **NO PICTURE** and stays.
  - **X UPDATE**, a button in the corner, lit, stands there for a mod from a repository while a newer version made for
    your game is offered, and installs it. A mod from a file has **X READ AGAIN** in its place, which takes its
    files as they are now, for whoever is making it.
  - **Y UNINSTALL**, the other button, asks **YES** or **NO** first: **A CONFIRM** takes the mod away, **B CANCEL**
    keeps it.
- **BROWSE** lists every mod the repositories offer, A to Z: the game's own repository, always, and those you add.
  Each shows its version, **INSTALLED**, or ↑ and a newer version, lit. A mod with no version made for your game shows
  **NOT FOR** and your game's version, lit, and its details say which game versions it is made for; it has no
  **X INSTALL**. Choose one for its **DETAILS** and
  **PICTURES**, and **X INSTALL** it, **X UPDATE** it to a newer version, or **Y UNINSTALL** it. Its page lists its options, grey: they are set on its page in
  INSTALLED once it is installed. Two rows over the
  list narrow it:
  - **TAG** keeps the mods with one tag. Left and right, or choosing it, go to the next tag or the one before; after
    the last comes **ALL**; the corner shows **◀▶ CHANGE** there.
  - **FIND** keeps the mods whose name, maker, description or a tag holds the words typed. Choose it and type: the words
    show on the row and the list narrows as you type. Enter keeps them; Escape, cancel on a controller, or a tap off
    the row puts back what was found before. A tap on the row brings back a touch screen's keyboard. ADD is typed the
    same way.
- **REPOSITORIES** lists the repositories, each with how many mods it offers, or **NOT FOUND**, lit, where GitHub has
  nothing there, as one that moved or has no list of mods yet; its mods are not offered, and the other repositories' still are.
  **ADD** asks for a GitHub repository, typed on the row, as `owner/repository` (a `https://github.com/...` address works too). **A REMOVE** on one you added asks **YES** or
  **NO** first, with **A CONFIRM** and **B CANCEL**. The mods you installed from it stay.
- **SEL IMPORT**, a button in the corner of MODS and INSTALLED, opens your system's file chooser. Choose a mod's archive (`.zip`); a RetroArch shader pack's zip as you
  downloaded it, or a single shader (`.slang`, `.glsl`), which the game installs as a mod of its own
  ([RetroArch shader filters](retroarch-shaders.md)); or a
  SpriteSomething sprite sheet (`.png`), which the game makes into a sprite set and installs as a mod of its own
  ([Samus sprite sets](samus-sprites.md)); or an MSU-1 music pack, as its zip or as any one of its tracks (`.pcm`), which
  brings the rest of its folder ([Custom music](custom-music.md)).

A mod's **DETAILS** give its version and maker, the game versions it is made for, the repository it is from, its
tags, the mods it needs and those it cannot run beside, whether it changes play, and what it does.

A mod installed under the same id as one already installed takes its place, keeping whether it is switched
on. While a mod is downloaded or installed, the bottom left says WORKING..., then what was done. If a mod cannot be
installed, it says why there in a few words, lit (NOT FOUND, CHECK THE CONNECTION, COULD NOT DOWNLOAD...), the whole of
it in the log, and what was installed stays as it was. Going back while it downloads stops the download and installs
nothing; while its files are written, which takes a moment, the corner shows no BACK. A mod offered's pictures
are downloaded only where the page shows them: on its page, and on BROWSE at the right on a wide display.

## How mods are laid over the game

Every file the game reads is looked for in the mods that are switched on, from the top of the list down, and then in
the game's own assets.

- **A file** (a picture, a sound, a piece of music) is read from the first mod that has it.
- **A data file** (`.json`) is read value by value: each value comes from the first mod whose copy of the file gives
  it, and a value no mod gives comes from the game's own. A mod changes only the values it names, however deep in the
  file they lie. A value a mod gives as `null` is `null`: the mods below it, and the game's own, are not asked for it.

A mod's options that are on are laid over the mod's own files, an option higher in the mod's list over those below
it.

## Saved games

A saved game holds nothing of your mods. It is played with them as the MODS page has them now: what you switch, update or uninstall
there is so in every game. A game saved in a room that only a mod gives needs that mod on.

## When a mod is wrong

If something in a mod is wrong, play stops as the game comes to it, on a screen that says which mod, which file and what. **TITLE**
goes to the title and **MODS** to the mod's page. Its maker will want to know what the screen says. A mod set aside as
wrong shows **SET ASIDE**, lit, in place of its ON or OFF, and FAILED and why under its picture.

A mod may have code. It cannot reach your files, the network or other mods. If it goes on without end, the game says so, and
Escape, a controller's Start or a touch on the screen stops it.

## TAS SYNC

With **TAS SYNC** on, play is held to the original game's, frame for frame. A mod that may change play is set aside
then. A mod's own files, and each of its options, are judged apart: a part is only look or sound when every file in it
is one of these, and only those parts stay on under TAS SYNC:

- pictures (`.png`);
- sounds and music (`.ogg`), and your own music tracks (`.pcm`, `.wav`);
- a sound's list of layers (`.layers.json`);
- languages (`languages/`);
- filters (`filters/`);
- Samus's colours (`samus/colours.json`), which a sprite set gives;
- the pictures' names (`pictures.json`);
- control schemes (`controls/`), though TAS SYNC plays by CLASSIC.

A mod's details say CHANGES PLAY of a mod with any part that holds anything else.

## Game versions

A mod says which game versions it is made for as NuGet writes a range of versions:

| Range | Game versions |
| --- | --- |
| `1.5.0` | 1.5.0 and every later one |
| `[1.5.0, 2.0.0)` | from 1.5.0, up to but not 2.0.0 |
| `[1.5.0, 2.0.0]` | from 1.5.0 to 2.0.0 |
| `(, 2.0.0]` | up to 2.0.0 |
| `[1.5.0]` | 1.5.0 alone |

A square bracket takes its end in, and a round one leaves it out. A test version comes before its release, so
`1.5.0-test.3` is before `1.5.0`: write `1.5.0-test` to take in 1.5.0's test versions too. **BROWSE** offers each mod at
its newest version made for your game, or marks it **NOT FOR** your game where none is, and **IMPORT** installs only a mod made for it. A game you built yourself has no
version, and takes every mod.

## Making mods

How to make a mod, give it options, tags and previews, and publish it: [Making mods](modding.md).
