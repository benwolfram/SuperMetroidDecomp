# Data: controls

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## ControlSchemeData

A way to play with the controls that is a mod's code: which inputs it has, and the file of code that turns what they are doing into what the player wants. It is offered beside the game's own CLASSIC and MODERN by its file's name.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | What the player chooses it by: the name of some of the game's words, or the words themselves. |
| `for` | one of [SchemeFor](#schemefor) | What it is worked by. |
| `code` | text | The file of code that plays it, by its path in the mod: one in `controls/`, beside this. |
| `inputs` | an object, each name with a [SchemeInputData](#schemeinputdata) | Its inputs, each by its name, in the order the Mapping page lists them. One named as one of the game's own starts on the buttons the player has for that. A scheme that moves about the menus too has all of `menu_up`, `menu_down`, `menu_left`, `menu_right`, `confirm` and `cancel`. |
| `screen` | an object, each name with a [ScreenControlData](#screencontroldata); may be left out | For a touch screen, where each of its inputs is laid over play, by the input's name. |

## SchemeFor

What a control scheme is worked by.

| Word | What it is |
| --- | --- |
| `physical` | Keys and controllers: offered as a STYLE on the Controls page. |
| `touch` | A touch screen, with controls of the scheme's own laid over play: offered as a SCHEME on the Touch page. |

## SchemeInputData

One input of a control scheme.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | What the player knows it by: the name of some of the game's words, or the words themselves. |
| `kind` | one of [SchemeInputKind](#schemeinputkind); may be left out | What kind of input it is; a button where not given. |
| `buttons` | a list, each text; may be left out | The buttons it has until the player chooses others: a key, `key:X`; a controller's face button by where it lies, `face:0` at the bottom, 1 to the right, 2 to the left and 3 at the top; any other of its buttons by number, `pad:9`; an axis pushed one way, `axis:5+`. Not for a touch screen. |

## SchemeInputKind

What kind of thing an input of a control scheme is.

| Word | What it is |
| --- | --- |
| `button` | Held or not. |
| `stick` | Pulled some way from its middle, and so far: on a touch screen alone. |

## ScreenControlData

Where an input of a touch scheme is laid over play, until the player moves it.

| Value | Written as | What it is |
| --- | --- | --- |
| `corner` | one of [ScreenCorner](#screencorner) | Where on the display's edge it is placed from. |
| `at` | a [Point](shared.md#point) | How far its middle is from there, across and down or up, inward, in the game's pixels. |
| `size` | a whole number | How wide and tall it is, in the game's pixels. |

## ScreenCorner

Where on the display's edge a control laid over play is placed from.

| Word | What it is |
| --- | --- |
| `top_left` | The top left, below the strip. |
| `top_right` | The top right, below the strip. |
| `bottom_left` | The bottom left. |
| `bottom_right` | The bottom right. |
| `bottom_middle` | The middle of the bottom, from which across is rightward. |
