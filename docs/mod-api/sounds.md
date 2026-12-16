# Data: sounds

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## MusicLoopsData

Which pieces of music loop.

| Value | Written as | What it is |
| --- | --- | --- |
| `pieces` | an object, each name with true or false | Whether each piece loops, by the piece. |

## MusicSetsData

The cartridge's sets of music.

| Value | Written as | What it is |
| --- | --- | --- |
| `loaded_at_start` | text | The set loaded at power-on. |
| `themes` | an object, each name with text | The theme each set plays, by the set. |

## MusicSoundEffectsData

The pieces of music that sound as sound effects do.

| Value | Written as | What it is |
| --- | --- | --- |
| `songs` | a list, each text | The pieces. |

## MusicVersionsData

The sets of music that hold a version of each piece of their own.

| Value | Written as | What it is |
| --- | --- | --- |
| `tracks` | an object, each name with a list, each text | The sets with a version of each piece, by the piece. |

## SoundHearingData

How the cartridge's sound libraries hear the sounds asked of them.

| Value | Written as | What it is |
| --- | --- | --- |
| `holding` | an object, each name with a whole number | How many updates each sound holds its library, by the sound. |
| `holding_while_sounding` | a list, each text | The sounds that hold their library while they sound. |
| `heard_over_holds` | a list, each text | The sounds heard over a hold. |
| `entering_low_health` | a list, each text | The sounds that put their library in low-health mode. |
| `clearing_low_health` | a list, each text | The sounds that take their library out of low-health mode. |
| `heard_through_low_health` | a list, each text | The sounds heard through low-health mode. |

## SoundVersionsData

The sets of music that hold a version of each sound of their own.

| Value | Written as | What it is |
| --- | --- | --- |
| `sounds` | an object, each name with a list, each text | The sets with a version of each sound, by the sound. |
