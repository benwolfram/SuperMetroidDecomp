# Data: world

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## BackdropBandData

A band of a banded backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The row it begins at. |
| `drift` | a [Pixels](shared.md#pixels) | How far it drifts each update. |

## BackdropBandsData

The bands of a banded backdrop, from the top down.

| Value | Written as | What it is |
| --- | --- | --- |
| `bands` | a list, each a [BackdropBandData](#backdropbanddata) | Its bands, from the top down. |
| `to` | a whole number | The row its last band ends at. |

## BackdropWaveStepsData

The steps of a wave through a backdrop's colours.

| Value | Written as | What it is |
| --- | --- | --- |
| `offsets` | a list, each a whole number | The offsets of its table. |
| `updates` | a whole number | How many updates each step lasts. |
| `down` | true or false | Whether it runs down. |
| `below_surface` | true or false | Whether it is shown below the surface. |
| `moves_down` | true or false | Whether it moves down. |
| `shown_at_start` | a whole number | The step shown at its start. |

## BlockContact

What a block does to something touching it.

| Word | What it is |
| --- | --- |
| `nothing` | Nothing. |
| `hurts` | It does ongoing damage, as a spike does. |
| `carries` | It carries what stands on it sideways, as a conveyor does. |
| `pulls_down` | It pulls what is in it downward, as sand does. |
| `latch` | It can be latched onto. |
| `latch_once` | It can be latched onto once, and then breaks. |

## BlockEasingData

What eases a block's contact, and how.

| Value | Written as | What it is |
| --- | --- | --- |
| `by` | a list, each text | The equipment that eases it. |
| `contact_speed` | a [Pixels](shared.md#pixels) | Its contact speed eased. |
| `moving_contact_speed` | a [Pixels](shared.md#pixels) | Its moving contact speed eased. |
| `rise_limit` | a [Pixels](shared.md#pixels) | Its rise limit eased. |

## BlockPicturesData

The pictures of a block.

| Value | Written as | What it is |
| --- | --- | --- |
| `intact` | text; may be left out | Its picture intact. |
| `intact_parts` | a list, each text; may be left out | The pictures of its parts intact, for a block drawn in parts. |
| `hidden` | text; may be left out | Its picture hidden. |

## BlockTypeData

A kind of block: what it is, what breaks it, and what touching it does.

| Value | Written as | What it is |
| --- | --- | --- |
| `solid` | true or false | Whether it is solid. |
| `broken_by` | a list, each text; may be left out | The kinds of hit that break it. |
| `breaks_when_stood_on` | true or false; may be left out | Whether it breaks when stood on. |
| `held_by_room_object` | true or false; may be left out | Whether a room object holds it. |
| `acts_by_room_object` | true or false; may be left out | Whether it acts through a room object. |
| `stood_on_updates` | a whole number; may be left out | How many updates it is stood on before it breaks. |
| `latched_updates` | a whole number; may be left out | How many updates it holds latched. |
| `regrows_after` | a whole number; may be left out | How many updates pass before it regrows; it does not when not given. |
| `blocks_while_crumbling` | true or false; may be left out | Whether it blocks while it crumbles. |
| `records` | text; may be left out | What its breaking records. |
| `hidden_until` | a list, each text; may be left out | The kinds of hit that reveal it. |
| `revealed_by_sight` | true or false; may be left out | Whether sight reveals it. |
| `contact` | one of [BlockContact](#blockcontact); may be left out | What touching it does; nothing when not given. |
| `contact_damage_hundredths` | a whole number; may be left out | The damage touching it does, in hundredths. |
| `contact_hit` | a whole number; may be left out | The hit touching it gives. |
| `spares_body_powers` | true or false; may be left out | Whether its contact spares the powers of the body. |
| `hurts_only_under` | text; may be left out | What its hurt is felt only under. |
| `contact_speed` | a [Pixels](shared.md#pixels); may be left out | The speed its contact gives. |
| `carries_only_level` | true or false; may be left out | Whether it carries only what is level on it. |
| `moving_contact_speed` | a [Pixels](shared.md#pixels); may be left out | The speed its contact gives one moving; its contact speed when not given. |
| `rise_limit` | a [Pixels](shared.md#pixels); may be left out | The limit of the rise it allows. |
| `standing_limit` | a [Pixels](shared.md#pixels); may be left out | The limit of its hold on one standing. |
| `holds_up` | true or false; may be left out | Whether it holds up. |
| `stops_vertical_speed` | true or false; may be left out | Whether it stops speed up and down. |
| `stops_body_powers` | a list, each text; may be left out | The powers of the body it stops. |
| `feet_only` | true or false; may be left out | Whether it pulls by the feet only. |
| `stops_momentum` | true or false; may be left out | Whether it stops momentum. |
| `eased` | a [BlockEasingData](#blockeasingdata); may be left out | What eases its contact, and how. |
| `pictures` | a [BlockPicturesData](#blockpicturesdata); may be left out | Its pictures. |
| `hides_again` | true or false; may be left out | Whether it hides again as it comes back. |
| `stays_solid` | true or false; may be left out | Whether it stays solid as it breaks. |
| `breaking` | a [TimelineData](shared.md#timelinedata); may be left out | Its breaking. |
| `regrowing` | a [TimelineData](shared.md#timelinedata); may be left out | Its regrowing. |
| `break_sound` | text; may be left out | The sound of its breaking. |
| `break_sound_by_kind` | an object, each name with text; may be left out | The sound of its breaking by each kind of hit, in place of its plain one. |

## DoorLitData

The colours a set of graphics keeps lit through a door's transition.

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | a list, each text | Those kept lit, each six hexadecimal digits and, after a stroke, a region. |
| `lit_between_common_rooms` | a list, each text | Those kept lit between rooms that show their tiles through it. |

## DoorLockData

What stands at a locked door: the cap that closes behind whoever comes in by it, and what lets it go.

| Value | Written as | What it is |
| --- | --- | --- |
| `cap` | text | The data file of the cap, in place of the scene's: a grey door's, which looks held shut while it is. |
| `held_shut_until` | text | The fact that, once recorded, no longer holds it shut: it opens to a hit as its data says. |
| `remembered_as` | text | What its opening is remembered by: once opened, it is set up afterwards as a plain door any hit opens. Empty for one shut again, and held by its fact, on each visit. |

## DoorLocksData

The doors held shut until something has happened, in place of what their rooms put at them. The game's own holds none: every door's cap is its room's.

| Value | Written as | What it is |
| --- | --- | --- |
| `locks` | an object, each name with an object, each name with a [DoorLockData](#doorlockdata) | The locked doors, by the file of their room, as rooms/tourian/big_boy.room, and then by the name of the exit in that room. |

## DoorPassageData

The pace of the passage through every door: how far its scroll moves the view an update, and how many parts its fades out and in change the colours in. What it plays as is the cartridge's, at whatever pace this gives.

| Value | Written as | What it is |
| --- | --- | --- |
| `scroll_step` | a whole number | How far the view moves on each update of the scroll, in pixels: the cartridge's 4 ($80:AE9D). It divides 32, so that the scroll's steps fill a screen across and the play area down. The scroll takes as many updates as that many steps make, and Samus is carried through the doorway that much faster, each door's own step being written for the cartridge's 4. |
| `fade_parts` | a whole number | The parts a door's fade out and its fade in change the colours in: the cartridge's 12 ($82:D962). A fade takes a step an update through its parts and one more, and completes on the update after. |

## DripBlockData

A block of the room's tiles drawn over the water's drips.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `picture` | text | Its picture. |

## DripsData

Where a room's water drips hang, and the blocks drawn over them.

| Value | Written as | What it is |
| --- | --- | --- |
| `drips` | a list, each a list, each a whole number | Where each drip hangs, across and down. |
| `blocks` | a list, each a [DripBlockData](#dripblockdata) | The blocks drawn over them. |

## DustScatterData

Where dust is thrown about a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | How wide the box it is thrown in is. |
| `height` | a whole number | How tall the box it is thrown in is. |
| `middle_x` | a whole number | How far across the box's middle lies from the place. |
| `middle_y` | a whole number | How far down the box's middle lies from the place. |

## EquipmentData

A piece of equipment: what it lets the player do.

| Value | Written as | What it is |
| --- | --- | --- |
| `grants` | an object, each name with true or false | Each ability it grants, by name, as true: a mod laid over the file adds one, or takes one away by giving it as false. |

## EquipmentListData

What each piece of a game's equipment lets the player do.

| Value | Written as | What it is |
| --- | --- | --- |
| `equipment` | an object, each name with a [EquipmentData](#equipmentdata) | Each piece of equipment, by its name. |

## ItemInShellData

How an item held in a shell is heard as it is collected, where that differs from its kind's own.

| Value | Written as | What it is |
| --- | --- | --- |
| `sound` | text; may be left out | Its sound; its kind's own when not given. |
| `fanfare` | text; may be left out | Its fanfare; its kind's own when not given. |

## ItemTypeData

A kind of item: what it grants, and how it is shown and announced.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | text; may be left out | The scene a thing placed by this file is made from (definition data); none for values no thing is placed by. |
| `name` | text | Its name. |
| `grants_equipment` | text; may be left out | The equipment it grants. |
| `expands` | text; may be left out | The amount whose capacity it raises. |
| `expands_by` | a whole number; may be left out | How far it raises the capacity. |
| `adds` | a whole number; may be left out | How much of the amount it gives; what it raises the capacity by when not given. |
| `fills` | true or false; may be left out | Whether it fills the amount. |
| `switches_off` | a list, each text; may be left out | The equipment it switches off. |
| `message` | text; may be left out | The message it shows. |
| `picture` | text; may be left out | Its picture. |
| `timeline` | text; may be left out | Its timeline. |
| `fanfare` | text; may be left out | Its fanfare. |
| `message_hold_updates` | a whole number; may be left out | How many updates its message is held. |
| `sound` | text; may be left out | Its sound. |
| `in_shell` | a [ItemInShellData](#iteminshelldata); may be left out | How it is heard when held in a shell; as anywhere else when not given. |
| `struck_by` | a list, each text; may be left out | The kinds of hit that strike it. |

## LiquidTypeData

A kind of liquid: how it slows and harms, and how it is drawn.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name. |
| `speed_times` | a whole number; may be left out | What speed in it is multiplied by; 1 when not given. |
| `speed_over` | a whole number; may be left out | What speed in it is divided by; 1 when not given. |
| `slowing_cancelled_by` | a list, each text; may be left out | The equipment that cancels its slowing. |
| `damage_hundredths` | a whole number; may be left out | The damage it does each update, in hundredths. |
| `damage_cancelled_by` | a list, each text; may be left out | The equipment that cancels its damage. |
| `surface` | a [TimelineData](shared.md#timelinedata); may be left out | Its surface. |
| `body` | a [TimelineData](shared.md#timelinedata); may be left out | Its body. |
| `blend` | one of [OverlayBlend](#overlayblend); may be left out | How it is blended; mixed when not given. |
| `drift` | a [Pixels](shared.md#pixels); may be left out | How far it drifts each update. |
| `splash` | text; may be left out | The effect of a splash into it. |
| `splash_sound` | text; may be left out | The sound of a splash into it. |
| `splash_out_sound` | text; may be left out | The sound of a splash out of it. |

## ModManifestData

A mod's manifest, `mod.json` at the top of its archive or folder: what the mod is, who made it, the game versions it is made for, where newer versions of it are found, the options the player switches in it, and the tags and preview pictures it is shown with.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text | What the mod is known by: lower-case letters, figures, '-' and '_'. A mod installed under an id already installed takes that one's place. |
| `name` | text | Its name, as the MODS page shows it. |
| `version` | text | Its version. |
| `author` | text; may be left out | Who made it; none for a mod that does not say. |
| `description` | text; may be left out | What it does, as the MODS page shows it among its details; none for a mod that does not say. |
| `game_versions` | text | The game versions it is made for, a range written as NuGet writes one: `1.5.0` that version and every later one, `[1.5.0, 2.0.0)` from the one up to but not the other, `[1.5.0]` that one alone. |
| `api` | a whole number; may be left out | The version of what the game offers mods' code that the mod's code is written for; null for a mod with no code. |
| `requires` | an object, each name with text; may be left out | The mods it needs switched on beside it, each by its id with the versions of it that serve, a range written as game versions is; none for a mod that needs none. |
| `conflicts` | a list, each text; may be left out | The mods, by their ids, it cannot be switched on beside; none for a mod that has none. |
| `source` | text; may be left out | The GitHub repository whose `Mods` folder holds it, `owner/repository`, which it is updated from; none for a mod with no source to update from. The game writes it for a mod it installs from a repository. |
| `options` | a list, each a [ModOptionData](#modoptiondata); may be left out | The parts of it the player switches on and off on their own (mod option data), in the order the mod's page lists them: an option higher in the list is laid over those below it. None for a mod that has none. |
| `tags` | a list, each text; may be left out | The words it is found by, as the MODS page shows them and as its search and its TAG go by; none for a mod that gives none. |
| `previews` | a list, each text; may be left out | Its preview pictures, in the order the MODS page shows them, each by its path in the mod: a PNG no larger than the game's standard screen. None for a mod that gives none. |

## ModNeedsData

What a version of a repository's mod needs to be played with, `needs.json` in the version's folder: what its manifest says of it once it is installed. None for a version that needs nothing.

| Value | Written as | What it is |
| --- | --- | --- |
| `api` | a whole number; may be left out | The version of what the game offers mods' code that its code is written for (api). |
| `requires` | an object, each name with text; may be left out | The mods it needs switched on beside it (requires). |
| `conflicts` | a list, each text; may be left out | The mods it cannot be beside (conflicts). |

## ModOptionData

An option of a mod: a part of it the player switches on and off on its own, on the mod's page of the MODS page. Its files lie in the mod's folder `options/<id>/`, laid out as the mod's own are, and are laid over the game only while the mod and the option are both on.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text | What the option is known by, which names its folder: lower-case letters, figures, '-' and '_'. |
| `name` | text | Its name, as the mod's page shows it. |
| `description` | text; may be left out | What it does, as the mod's page shows it with the cursor on it; none for an option that does not say. |
| `on` | true or false | Whether it is on when the mod is installed, until the player switches it. |

## ModRepositoryData

A repository's version manifest, `Mods/mods.json`: each mod it holds, by its id, with the versions of it the repository holds and the game versions each is made for. A version's files are in `Mods/<id>/<version>/`. Games released before version 2.1.0 read it too, and refuse a name they do not know: none is ever added here. What a version needs beside it is in its own folder (mod needs data).

| Value | Written as | What it is |
| --- | --- | --- |
| `mods` | an object, each name with a [RepositoryModData](#repositorymoddata) | Each mod, by its id. |

## MovingBackdropData

The pictures a backdrop moves through, in turn.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | Its pictures, in turn. |
| `updates` | a whole number | How many updates each shows. |

## OverlayBlend

How a layer drawn over what lies behind it mixes with it.

| Word | What it is |
| --- | --- |
| `mix` | Drawn over it. |
| `add` | Added to it. |
| `subtract` | Taken from it. |

## OverlayLookData

How a layer over a room looks: its pictures, how it drifts, and how it is blended.

| Value | Written as | What it is |
| --- | --- | --- |
| `timeline` | a [TimelineData](shared.md#timelinedata) | Its pictures, in turn. |
| `drift` | a [FinePoint](shared.md#finepoint) | How far it drifts each update. |
| `follows_room` | a [Pixels](shared.md#pixels) | How far it follows the room for each pixel the view moves. |
| `blend` | one of [OverlayBlend](#overlayblend) | How it is blended. |
| `behind` | true or false | Whether it lies behind the room. |
| `winds` | a list, each a [Pixels](shared.md#pixels); may be left out | The winds that may blow it across, one drawn by chance; their number a power of two. |
| `winds_from` | a whole number; may be left out | The bit of the last number drawn the wind is read from. |

## PickupTypeData

A kind of pickup: what it adds to, how much, and how long it lasts.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name. |
| `adds_to` | text | The amount it adds to. |
| `then_to` | text; may be left out | The amount it adds to once the first is full. |
| `quantity` | a whole number | How much it adds. |
| `lasts_updates` | a whole number | How many updates it lasts. |
| `size` | a whole number; may be left out | How big it is; 8 when not given. |
| `picture` | text; may be left out | Its picture. |
| `timeline` | text; may be left out | Its timeline. |
| `sound` | text; may be left out | The sound of picking it up. |

## PictureNameData

A name of a picture: the file that holds what it shows, how that is turned, and its size; or the parts it is drawn from, in place of a file.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text; may be left out | The id of the file, as sixteen hexadecimal digits; none for a picture drawn from parts. |
| `turn` | a whole number; may be left out | The turn that makes what it shows from the file, as the number of its flags; none for one drawn from parts. |
| `size` | a list, each a whole number | Its width and height in the game's pixels. |
| `parts` | a list, each a [PicturePartData](#picturepartdata); may be left out | The pictures it is drawn from, each over those before it, within its size; none for a picture stored in a file. |

## PictureNamesData

The pictures of an assets tree by their names.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | an object, each name with a [PictureNameData](#picturenamedata) | Each picture, by its name. |

## PicturePartData

A part of a picture drawn from parts: another picture, by name, where it lies and its turn.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The name of the picture drawn, one stored in a file of its own. |
| `x` | a whole number | How far its left edge lies from the left edge of the whole, in the game's pixels. |
| `y` | a whole number | How far its top edge lies from the top edge of the whole, in the game's pixels. |
| `turn` | a whole number; may be left out | The turn it is drawn by, as the number of its flags, over its own name's; none, unturned. |

## RepositoryModData

A mod a repository holds: what it is, who made it, and its versions there.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name, as the MODS page shows it. |
| `author` | text; may be left out | Who made it; none for a mod that does not say. |
| `description` | text; may be left out | What it does, as the page shows it among its details; none for a mod that does not say. |
| `versions` | an object, each name with text | Each version the repository holds, to the game versions it is made for, a range written as NuGet writes one (game versions). |
| `options` | a list, each a [ModOptionData](#modoptiondata); may be left out | Its options (options), which every version of it has; none for a mod that has none. |
| `tags` | a list, each text; may be left out | Its tags (tags); none for a mod that gives none. |
| `previews` | a list, each text; may be left out | Its preview pictures (previews), each by its path in the folder of each version of it; none for a mod that gives none. |

## ScrollLayoutsData

The scroll states the game keeps past some rooms' own screens.

| Value | Written as | What it is |
| --- | --- | --- |
| `layouts` | an object, each name with a list, each one of [ScreenScroll](shared.md#screenscroll) | The states past each room's screens, by the room's layout. |

## SoundLayersData

The layers of a sound played as several at once.

| Value | Written as | What it is |
| --- | --- | --- |
| `layers` | a list, each text | The files of its layers. |

## SpeedCurveData

A curve of speeds, one at each mark.

| Value | Written as | What it is |
| --- | --- | --- |
| `speeds` | a list, each a [Pixels](shared.md#pixels) | The speed at each mark. |

## StatueBaseData

The base of the statues.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its picture. |
| `offset` | a [Point](shared.md#point) | Where it lies from the statue. |

## StatueData

A guardian's statue in the hall: its pictures, where they lie, and what it leaves as it is released.

| Value | Written as | What it is |
| --- | --- | --- |
| `greying_updates` | a list, each a whole number | How long each step of its greying lasts. |
| `in_room` | true or false | Whether it is drawn in the room, not with the backdrop. |
| `bright` | text | Its picture with its eyes bright. |
| `dim` | text | Its picture with its eyes dim. |
| `dark` | text | Its picture with its eyes dark. |
| `released` | text | Its picture released. |
| `grey` | text | Its picture grey. |
| `offset` | a [Point](shared.md#point) | Where its pictures lie from the statue. |
| `grey_offset` | a [Point](shared.md#point) | Where its grey picture lies from the statue. |
| `eye_glow` | text | The timeline of its eyes' glow. |
| `particle` | text | The timeline of a particle of it. |
| `tail` | text | The timeline of a particle's tail. |
| `splash` | text | The timeline of a particle's splash. |
| `soul` | text | The timeline of its soul. |

## StatueHallData

The hall of the guardians' statue in front of Tourian: its statues, its base, its dust and its crumbling floor.

| Value | Written as | What it is |
| --- | --- | --- |
| `statues` | an object, each name with a [StatueData](#statuedata) | Each guardian's statue, by the guardian's name in lower case. |
| `base` | a [StatueBaseData](#statuebasedata) | The base of the statues. |
| `dust` | text | The timeline of a puff of dust. |
| `dust_puffs` | a whole number | How many puffs of dust are thrown at once. |
| `dust_rounds` | a whole number | How many rounds of dust are thrown. |
| `dust_updates` | a whole number | How many updates pass between rounds of dust. |
| `dust_scatter` | a [DustScatterData](#dustscatterdata) | Where the dust is thrown. |
| `floor_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The floor's crumbling. |
| `quake_sound` | text | The sound of the quake as the statue sinks. |
| `release_sound` | text | The sound of a guardian's release. |
