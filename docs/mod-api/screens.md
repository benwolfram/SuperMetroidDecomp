# Data: screens

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## AttractDemoData

A demo the title plays: a recording, where it starts and what Samus and the game have.

It has all a [DemoRecordingData](#demorecordingdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `start` | a [AttractStartData](#attractstartdata) | Where and how Samus starts. |
| `view` | a [PlaceData](shared.md#placedata) | Where the view starts. |
| `lasts_updates` | a whole number | How many updates it plays. |
| `equipment` | a list, each text; may be left out | The equipment Samus has. |
| `off` | a list, each text; may be left out | The equipment she has switched off. |
| `capacities` | an object, each name with a whole number; may be left out | The capacity of each amount, by the amount. |
| `amounts` | an object, each name with a whole number; may be left out | What she holds of each amount, by the amount. |
| `screens` | a list, each a [AttractScreenData](#attractscreendata); may be left out | The screens whose scrolling it sets. |
| `kraid_waits_updates` | a whole number; may be left out | How long Kraid waits before rising, in place of his own wait. |
| `facts` | a list, each text; may be left out | What has already happened. |

## AttractScreenData

A screen of a demo's room whose scrolling the demo sets before play.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `scroll` | one of [ScreenScroll](shared.md#screenscroll) | How it scrolls. |

## AttractStartData

Where and how Samus starts a demo.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `facing` | text | The way she faces: "left" or "right". |
| `as` | text | What she starts as. |

## CeresDestructionData

The destruction of Ceres: the station's floors, its blast, the flight to Zebes and its titles.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `space_beyond` | text | The space beyond it all. |
| `station_floor` | text | The floor of the station. |
| `explosion_floor` | text | The floor of its explosion. |
| `approach_floor` | text | The floor of the approach to Zebes. |
| `navigation_lights` | a [ColourStepsData](shared.md#colourstepsdata) | The station's navigation lights. |
| `engine_flicker` | a [ColourStepsData](shared.md#colourstepsdata) | The flicker of the gunship's engines. |
| `zebes` | text | Zebes. |
| `zebes_stars_width` | a whole number | The width of the stars Zebes repeats beyond the screen. |
| `blast_sound` | text | The sound of the blast. |
| `blast_ovals` | a list, each a whole number | How wide the blast's oval is on each of its updates. |
| `blast_glows` | a list, each a whole number | The blast's colour on each of its updates. |
| `blast_height_parts` | a whole number | The blast's height, in parts of its width. |
| `blast_width_parts` | a whole number | The parts its width is cut in. |
| `second_title_languages` | a list, each text | The languages the second title shows in. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |
| `title_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over Zebes's name, placed from the name's point. |
| `second_title_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over Zebes's name in Japanese, placed from its point. |

## ClearTimeFiguresData

The figures of the ending's clear time: their lettering, where the first of them lies, what they say and how they are put up.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Their lettering, a cell a figure. |
| `words` | text | The words they say, by name, which write [the figures](names.md#figures) of the time the game was cleared in. |
| `accurate_words` | text | The words they say in their place where the player has the time shown to the second (ACCURATE TIME). |
| `put_up` | a list, each a whole number | How many are put up together at each step, in order, each number one or more; past these, and where there are none, one is put up after another, as the cartridge's are. |

## DemoRecordingData

A recorded demo: the room it is played in, and what is held through it.

| Value | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room it is played in. |
| `entry_point` | text | The way into the room it begins at. |
| `inputs` | a list, each a [DemoStretchData](#demostretchdata) | Its stretches, in order. |
| `ends` | text; may be left out | How it ends: "holding" its last stretch, or "stopping"; stopping when not given. |

## DemoStretchData

A stretch of a recorded demo: what is held through it, and for how long.

| Value | Written as | What it is |
| --- | --- | --- |
| `held` | a list, each text | The actions held through it. |
| `pressed` | a list, each text; may be left out | The actions pressed as it begins. |
| `updates` | a whole number | How many updates it lasts. |

## EndingData

The ending: the escape, the blast, the credits and Samus's reward.

| Value | Written as | What it is |
| --- | --- | --- |
| `cloud_floor` | text | The floor of clouds. |
| `cloud_floor_colours` | an object, each name with an object, each name with text | The colours the floor of clouds is loaded with. |
| `cloud_lava` | a [ColourStepsData](shared.md#colourstepsdata) | The lava's colours over the clouds. |
| `cloud_crust` | a [ColourStepsData](shared.md#colourstepsdata) | The crust's colours over the clouds. |
| `top_and_bottom_cloud_floor` | text | The floor of clouds above and below. |
| `top_and_bottom_cloud_floor_colours` | an object, each name with an object, each name with text | The colours that floor is loaded with. |
| `grey_clouds` | a [ColourStepsData](shared.md#colourstepsdata) | The clouds' greying. |
| `planet_floor` | text | The floor of the planet. |
| `gunship_floor` | text | The floor of the gunship. |
| `gunship_emergence` | a [ColourStepsData](shared.md#colourstepsdata) | The gunship coming out of the light. |
| `gunship_colours` | an object, each name with an object, each name with text | The gunship's colours once it has flown clear. |
| `shot_floor` | text | The floor of the last shot. |
| `planet_explosion` | text | The planet's explosion. |
| `burst_glow` | text | The glow of its burst. |
| `finale_explosion` | text | The finale's explosion. |
| `finale_glow` | text | The finale's glow. |
| `blast_colours` | an object, each name with an object, each name with text | The blast's colours. |
| `blast_supernova` | a [ColourStepsData](shared.md#colourstepsdata) | The blast flaring. |
| `blast_wide` | a [ColourStepsData](shared.md#colourstepsdata) | The blast widening. |
| `blast_space` | a [ColourStepsData](shared.md#colourstepsdata) | The space behind the planet whitening out. |
| `blast_space_backdrops` | a list, each text | The colour of space at each step of its whitening out. |
| `blast_finale` | a [ColourStepsData](shared.md#colourstepsdata) | The finale's flash. |
| `explosion_afterglow_colours` | an object, each name with an object, each name with text | The colours the afterglow is loaded with. |
| `explosion_afterglow_pulse` | a [ColourStepsData](shared.md#colourstepsdata) | The afterglow's pulse. |
| `clear_time_figures` | a [ClearTimeFiguresData](#cleartimefiguresdata) | The clear time's figures. |
| `credits_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The credits' words, each placed on the roll from its top. |
| `credits_scroll` | a whole number | How far the credits scroll. |
| `waiting_backdrop` | text | The backdrop Samus waits on. |
| `wavy_samus` | text | Samus in the heat's waves. |
| `result_panel_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the panel of the results, placed from the panel's corner. |
| `copyright_panel_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the panel of the copyright, placed from the panel's corner. |
| `logo` | text | The logo. |
| `logo_piece_colours` | an object, each name with an object, each name with text | The colours of the logo's pieces. |
| `logo_crossfade` | a [ColourStepsData](shared.md#colourstepsdata) | The logo's crossfade. |
| `shooting_star` | a list, each text | The pictures of a shooting star. |
| `shooting_star_offset` | a [PlaceData](shared.md#placedata) | How far a shooting star's picture is offset. |
| `shot_sound` | text | The sound of the last shot. |
| `result_texts` | an object, each name with a [PlacedFontData](#placedfontdata) | The words of the results, by their name in the game's text. |
| `last_words` | a [LastWordsData](#lastwordsdata) | Samus's last words. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## EndingSubtitleData

The Japanese subtitle under Samus's last words, and the languages it shows in.

| Value | Written as | What it is |
| --- | --- | --- |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each placed on the screen. |
| `languages` | a list, each text | The languages it shows in. |

## EquipmentControlData

A control of the equipment page: a piece of equipment it switches.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `side` | text | The side of the page it lies on. |
| `beam` | true or false | Whether it is a beam, which the hyper beam closes. |
| `group` | text | The column it is in. |
| `on` | text | Its picture switched on. |
| `on_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it switched on, placed from its corner. |
| `off` | text | Its picture switched off. |
| `off_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it switched off, placed from its corner. |
| `selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on it. |

## EquipmentSelectorData

The equipment page's selector: how it moves through its looks, and its looks in each column.

| Value | Written as | What it is |
| --- | --- | --- |
| `first_updates` | a whole number | How long its first look lasts as the page is come to. |
| `updates` | a list, each a whole number | How long each look lasts. |
| `looks` | an object, each name with a list, each a [PlacedPictureData](#placedpicturedata) | Its looks in each column, by the column. |

## FileSelectData

The choice of saved game: its pages, headings, fields, places, timelines and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `background` | text | Its background. |
| `background_stars_width` | a whole number | The width of the stars the background repeats beyond the screen. |
| `pages` | an object, each name with a [WordedPictureData](#wordedpicturedata) | Each page's picture, by the page. |
| `borders` | an object, each name with a [PlacedPictureData](#placedpicturedata) | Each heading's border, by the heading. |
| `lettering` | text | The lettering a saved game's figures and the stop of its time are written in. |
| `field_words` | an object, each name with a [PlacedWordsData](shared.md#placedwordsdata) | The words of a saved game's fields, by name ("energy", "no_data", "hard"), each where it lies from its field's place, in its lettering. |
| `slot_names` | a list, each text | The names of the words that name each saved game, in order (A, B, C), which a page's questions write in their placeholders `{source}` and `{destination}`. |
| `tank_filled` | text | A full tank. |
| `tank_empty` | text | An empty tank. |
| `main_slots` | a list, each a [FileSlotData](#fileslotdata) | Each saved game's fields on the main page. |
| `data_slots` | a list, each a [FileSlotData](#fileslotdata) | Each saved game's fields on the pages of copying and clearing. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `arrows` | an object, each name with text | The copy arrow's timeline for each copy, by the copy. |
| `glyph_width` | a whole number | The width of a digit. |
| `colon_column` | a whole number | The column of a play time's colon. |
| `largest_time_part` | a whole number | The largest number of hours shown. |
| `energy_per_tank` | a whole number | The energy of a tank. |
| `tank_size` | a whole number | The size of a tank's picture. |
| `tank_column` | a whole number | The column of the first tank. |
| `tank_row` | a whole number | The row of the first tank. |
| `tanks_per_row` | a whole number | How many tanks a row holds. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `fade_updates_per_level` | a whole number | How many updates each level of the fade takes. |
| `move_sound` | text | The cursor moving. |
| `select_sound` | text | A saved game chosen. |
| `confirm_sound` | text | A choice confirmed. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## FileSlotData

Where a saved game's fields lie on a page of the choice of saved game.

| Value | Written as | What it is |
| --- | --- | --- |
| `energy` | a [PlaceData](shared.md#placedata) | The word for energy. |
| `health` | a [PlaceData](shared.md#placedata) | The energy's digits. |
| `no_data` | a [PlaceData](shared.md#placedata) | The mark of an empty saved game. |
| `time` | a [PlaceData](shared.md#placedata) | The play time. |
| `cursor` | a [PlaceData](shared.md#placedata) | Where the cursor rests on it. |
| `helmet` | a [PlaceData](shared.md#placedata); may be left out | Where its helmet stands, on the main page. |

## FlashbackDemoData

A flashback of the opening: a recording, and what Samus has as it plays.

It has all a [DemoRecordingData](#demorecordingdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `equipment` | a list, each text; may be left out | The equipment she has. |
| `amounts` | an object, each name with a whole number; may be left out | What she holds of each amount, by the amount. |
| `selected` | text; may be left out | What she has selected. |

## GameOverData

The game over screen: its page, places, timelines, music and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `backdrop` | text | The colour behind it. |
| `page` | a [WordedPictureData](#wordedpicturedata) | Its page. |
| `move_sound` | text | The cursor moving. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `answer_hold_updates` | a whole number | How long an answer holds before it is acted on. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `visor` | a [GameOverVisorData](#gameovervisordata) | How the visor lights it, with the VISOR HUD. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## GameOverVisorData

How the visor lights the game over page, with the VISOR HUD: the reach of the larva's egg and the cursor, in pixels, and its pace while play is its own.

| Value | Written as | What it is |
| --- | --- | --- |
| `egg_half_width` | a whole number | How far either side of the larva's place its egg reaches. |
| `egg_above` | a whole number | How far above the larva's place its egg begins. |
| `egg_height` | a whole number | How tall its egg is. |
| `cursor_reach` | a whole number | How far the cursor's picture reaches from its place each way. |
| `lines_apart` | a number | How many updates apart its lines power on, at the visor's own pace. |
| `settled_updates` | a number | How many updates a line takes until its flare has all but settled. |

## HazeFloorData

A floor a haze lies over.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | Its left end. |
| `right` | a whole number | Its right end. |
| `y` | a whole number | Its height. |

## HudCountdownData

Where the visor shows the escape's countdown.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | How far down its place lies at the top of the display's middle. |
| `under_map` | a whole number | How far down its place lies under the map, where the strip's items have the middle. |
| `corner` | a [Point](shared.md#point) | The corner of what the visor lights about it, from its place. |
| `width` | a whole number | How wide that is. |
| `height` | a whole number | How tall that is. |
| `red_from_hundredths` | a whole number | From how many hundredths of a second left it turns red. |

## HudCounterData

A counter of the HUD.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `digits` | a whole number | How many digits it shows. |
| `most_digits` | a whole number | The most digits it shows. |

## HudIconData

An icon of the HUD.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `picture` | text | Its picture. |
| `selected_picture` | text | Its picture selected. |

## HudMarkerData

Where the visor's mark about the item selected lies on the strip.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | Its top row. |
| `bottom` | a whole number | Its bottom row about an item with no count. |
| `counted_bottom` | a whole number | Its bottom row about an item with a count under it. |

## HudReserveData

The HUD's mark of the reserve tanks' auto refill.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `full` | text | Its picture with energy in reserve. |
| `empty` | text | Its picture with none. |
| `cleared` | text | Its picture cleared. |

## HudStationBarData

The sizes, places and timing of the bar of a station's work on the visor, in pixels and updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `half` | a whole number | Its half width. |
| `cells` | a whole number | How many cells its bar has. |
| `cell_width` | a whole number | How wide a cell is; the cells lie a pixel apart. |
| `cell_height` | a whole number | How tall a cell is. |
| `figures_y` | a whole number | How far down its percentage lies. |
| `bar_y` | a whole number | How far down its bar lies. |
| `foot` | a whole number | How far down its foot lies, the bottom of what it covers. |
| `power_on` | a whole number | Updates it takes to power on, its cells appearing from the last of them. |
| `flash` | a whole number | Updates its bar flashes as the work is done. |
| `hold` | a whole number | Updates it holds after the flash, saying the work is done. |
| `off` | a whole number | Updates it takes to power off. |

## HudStationData

How the visor shows a station's work, as a bar at the top of the display.

| Value | Written as | What it is |
| --- | --- | --- |
| `works` | an object, each name with a [HudStationWordsData](#hudstationwordsdata) | Its words for each station, by the station's message that says its work is done. |
| `letters` | text | The lettering of its words, where both fit across it. |
| `small_letters` | text | The lettering of those that do not. |
| `figures` | text | The lettering of its percentage. |
| `percent` | text | The percent sign, white. |
| `colour` | text | The colour of its words and of the part of it done. |
| `bright` | text | The colour of its percentage and of the part last done. |
| `top` | a whole number | How far down its words lie at the top of the display's middle. |
| `under_map` | a whole number | How far down they lie under the map, where the strip's items have the middle. |
| `bar` | a [HudStationBarData](#hudstationbardata) | Its sizes, places and timing. |

## HudStationWordsData

The words of a station's bar, by name.

| Value | Written as | What it is |
| --- | --- | --- |
| `working` | text | While it works. |
| `finished` | text | Once it is done. |

## HudStylesData

What the HUD styles other than CLASSIC show the HUD by: FLOATING over the room, and VISOR on Samus's visor.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | an object, each name with text | Each picture of the strip's, with the copy of it these styles draw: its ground clear and a dark edge about it, a pixel larger each way. |
| `energy_label` | a [PlacedPictureData](#placedpicturedata) | The word over her energy, which on the strip is part of its picture, and where it lies on the strip. |
| `map_border` | a [PlacedPictureData](#placedpicturedata) | The edges of the map the strip draws, its top and its right, and where they lie. |
| `edge` | text | The colour of the dark edge drawn about what has no picture of its own: a bar, a dot, the map. |
| `light_margin` | a whole number | How far past each part of the HUD the visor lights, in pixels. |
| `visor_inset` | a whole number | How much further in from the display's edges the VISOR style lays the HUD than FLOATING does, in pixels, each way: a visor's HUD sits inside its rim, not against the edge of what is seen. |
| `selection` | text | The colour of the mark about the item selected. |
| `marker` | a [HudMarkerData](#hudmarkerdata) | Where the mark about the item selected lies. |
| `countdown` | a [HudCountdownData](#hudcountdowndata) | Where the visor shows the escape's countdown. |
| `station` | a [HudStationData](#hudstationdata) | How the visor shows a station's work. |

## HudTimerData

The HUD's timer.

| Value | Written as | What it is |
| --- | --- | --- |
| `figures` | text | The lettering of its figures, a figure every digit spacing pixels. |
| `label` | text | The picture of its label. |
| `label_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over its label, placed from its corner. |
| `label_at` | a [Point](shared.md#point) | Where its label lies. |
| `digit_spacing` | a whole number | How far apart its digits lie. |
| `minutes_at` | a [Point](shared.md#point) | Where its minutes lie. |
| `seconds_at` | a [Point](shared.md#point) | Where its seconds lie. |
| `hundredths_at` | a [Point](shared.md#point) | Where its hundredths lie. |

## HudValues

What the data file of a hud gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `area_folder` | text | The folder, within the assets tree, of the files of the areas' maps: one a file, named for its area. |
| `template` | text | Its template picture. |
| `digits` | a list, each text | The pictures of its ten digits. |
| `ammo_digits` | a list, each text | The pictures of the ten digits of ammunition. |
| `tank_full` | text | The picture of a full energy tank. |
| `tank_empty` | text | The picture of an empty energy tank. |
| `tank_places` | a list, each a [Point](shared.md#point) | The places of the energy tanks. |
| `energy_at` | a [Point](shared.md#point) | Where the energy lies. |
| `counters` | an object, each name with a [HudCounterData](#hudcounterdata) | The counters of each amount, by the amount. |
| `max_counters` | an object, each name with a [HudCounterData](#hudcounterdata) | The counters of the most of each amount, by the amount. |
| `max_digits` | a list, each text | The pictures of the ten digits of the most of an amount. |
| `selected_max_digits` | a list, each text | The pictures of the ten digits of the most of an amount selected. |
| `icons` | an object, each name with a [HudIconData](#hudicondata) | Its icons, by what each selects. |
| `auto_reserve` | a [HudReserveData](#hudreservedata) | Its mark of the reserve tanks' auto refill. |
| `minimap_at` | a [Point](shared.md#point) | Where the minimap lies. |
| `minimap_backing` | text | The picture behind the minimap. |
| `timer` | a [HudTimerData](#hudtimerdata) | Its timer. |

## IntroData

The opening: its narration, its flashbacks and the flight to Ceres.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `first_card` | text | Its first card. |
| `final_line` | text | The narration's last line. |
| `portrait` | text | The portrait the narration is over. |
| `font` | text | The narration's font. |
| `typing_sound` | text | The sound of a letter typed. |
| `pages` | a list, each a [IntroPageData](#intropagedata) | The narration's pages. |
| `subtitled_languages` | a list, each text; may be left out | The languages the narration is subtitled in. |
| `glow_fonts` | a list, each text | The fonts of a letter's glow, step by step. |
| `glow_step_updates` | a whole number | How many updates each step of a glow takes. |
| `flashback_ramp` | a list, each text | The colours a flashback is seen through, from the darkest. |
| `mother_brain_demo` | text | The flashback of the fight with Mother Brain. |
| `discovery_run_demo` | text | The flashback of the run to the egg. |
| `discovery_look_demo` | text | The flashback of the look at the egg. |
| `delivery_picture` | text | The baby's delivery. |
| `examination_picture` | text | The baby's examination. |
| `flight_backdrop` | text | The colour behind the flight. |
| `front_floor` | text | The gunship from the front. |
| `rear_floor` | text | The gunship from the rear. |
| `rear_view` | a list, each a [RearViewData](#rearviewdata) | What is seen out of the rear, from the nearest to the farthest. |
| `space_beyond` | text | The space beyond it all. |
| `engine_flicker` | a [ColourStepsData](shared.md#colourstepsdata) | The flicker of the gunship's engines. |
| `navigation_lights` | a [ColourStepsData](shared.md#colourstepsdata) | The station's navigation lights. |
| `caption` | text | The name of the flight's caption in the game's text. |
| `caption_font` | text | The caption's font. |
| `caption_second_picture` | text | The caption's second line. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where things lie, by name. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |
| `first_card_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over the first card, placed from its corner. |
| `caption_second_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over the caption's second wording, placed from its corner. |

## IntroPageData

A page of the opening's narration.

| Value | Written as | What it is |
| --- | --- | --- |
| `text` | text | The name of its words in the game's text. |
| `scene` | text; may be left out | The scene it leads to; none for the last page. |
| `awaits_second_press` | true or false; may be left out | Whether, subtitled, it waits for a second press. |

## LastWordsData

Samus's last words: the share of items found, her sign-off, the figures and the subtitle.

| Value | Written as | What it is |
| --- | --- | --- |
| `ending_item_percentage` | a [LastWordsLineData](#lastwordslinedata) | The share of items found. |
| `ending_final_message` | a [LastWordsLineData](#lastwordslinedata) | Her sign-off. |
| `percentage` | a [PlacedFontData](#placedfontdata) | The figures of the share. |
| `japanese_subtitle` | a [EndingSubtitleData](#endingsubtitledata) | The Japanese subtitle. |

## LastWordsLineData

A line of Samus's last words: its font and how far down it lies.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Its font. |
| `y` | a whole number | How far down it lies. |

## MapHighlightData

How a map's highlight moves through its looks.

| Value | Written as | What it is |
| --- | --- | --- |
| `first_updates` | a whole number | How long its first look lasts at the start. |
| `updates` | a list, each a whole number | How long each look lasts. |

## MessageBoxStyleData

How message boxes look and pause play.

| Value | Written as | What it is |
| --- | --- | --- |
| `notices` | an object, each name with a [NoticeData](#noticedata) | The messages it shows as the cartridge laid them out, by the name of each form: a message by its name, a question by its name and the answer chosen ("save_confirmation_yes"). |
| `centre_y` | a whole number | The height of its middle. |
| `full_radius` | a whole number | The radius of its window open. |
| `radius_step` | a whole number | The step of its window's opening. |
| `before_opening` | a list, each a [MessagePauseUpdateData](#messagepauseupdatedata) | The updates of the pause before it opens. |
| `after_closing` | a list, each a [MessagePauseUpdateData](#messagepauseupdatedata) | The updates of the pause after it closes. |
| `silences_sounds` | true or false | Whether it silences the sounds. |
| `fanfare_silences_sounds` | true or false | Whether a message that comes with a fanfare silences the sounds, whether or not others do. |
| `first_read_updates` | a whole number | How many updates pass before the first read of the controls. |
| `updates_between_reads` | a whole number | How many updates pass between reads of the controls. |
| `move_actions` | a list, each text | The actions that move its cursor. |
| `move_sound` | text | The sound of its cursor moving. |
| `written` | a [MessageLetteringData](#messageletteringdata) | How its words are lettered. |

## MessageLetteringData

How a message box's words are lettered.

| Value | Written as | What it is |
| --- | --- | --- |
| `title_font` | text | The font of its title. |
| `text_font` | text | The font of its words. |
| `box` | text | The cell of its box. |
| `width` | a whole number | Its width. |
| `margin` | a whole number | Its margin. |
| `glyphs` | an object, each name with text | The picture of each control, by the control. |
| `icons` | an object, each name with text | The icon of each message, by the message. |

## MessagePauseUpdateData

One update of the pause around a message box.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | true or false | Whether the music plays in it. |
| `sound_turns` | a whole number | How many turns the sounds are given in it. |
| `opens_room` | true or false | Whether the room is open in it. |

## NewGameData

Where a new game begins, once its difficulty is chosen.

| Value | Written as | What it is |
| --- | --- | --- |
| `opening` | true or false | Whether the opening is played first, as on the cartridge. |
| `room` | text | The room it begins in, by its file's path, as `rooms/ceres/ceres_elevator.room`. |
| `entry_point` | text | The way into that room she begins at, by its name there. |
| `saved_first` | true or false | Whether it is saved there before anything of it is played and the map of where it was saved is shown, from which it is taken up as any game saved there is. The entry point is then one the save map marks. The cartridge's is not: it is saved as she arrives. |

## NoticeData

A message the box shows as the cartridge laid it out: its box, and the words the game writes over it, each line where the cartridge's lies, in a lettering of the cartridge's own letters.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The box, without its words. |
| `words` | text | The words, by name: a line of them for each line of the box. |
| `lettering` | text | The lettering the words are written in, a font's data file. |
| `lines` | a list, each a [PlaceData](shared.md#placedata) | Where each line of the words begins in the box, in pixels. |
| `answers` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | For a question, its answers, each in the lettering it shows in with this answer chosen. |

## OpeningData

The opening a map shows through.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from the frame's corner. |
| `y` | a whole number | How far down it lies from the frame's corner. |
| `width` | a whole number | Its width. |
| `height` | a whole number | Its height. |

## OptionToggleData

A special setting's toggle, as it shows on and off.

| Value | Written as | What it is |
| --- | --- | --- |
| `on` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words with it on, the choice set lit. |
| `off` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words with it off, the choice set lit. |

## OptionsBracketsData

The brackets about a field of the options page.

| Value | Written as | What it is |
| --- | --- | --- |
| `open` | text | The opening bracket. |
| `close` | text | The closing bracket. |

## OptionsLabelData

How a label of the options page looks.

| Value | Written as | What it is |
| --- | --- | --- |
| `bullet` | text | Its bullet. |
| `letters` | text | The colour of its letters. |
| `field` | text | The colour of its field. |

## OptionsLabelsData

How the options page's labels look, lit and dim.

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | a [OptionsLabelData](#optionslabeldata) | A label lit. |
| `dim` | a [OptionsLabelData](#optionslabeldata) | A label dim. |

## OptionsMenuData

The options menus: their backdrop, pages, headings, places and sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind them. |
| `background` | text | Their background. |
| `background_stars_width` | a whole number | The width of the stars the background repeats beyond the screen. |
| `headings` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The heading of each page, by the page. |
| `heading_frame` | text | The frame of a heading of words. |
| `primary` | a [WordedPictureData](#wordedpicturedata) | The first page. |
| `special` | an object, each name with a [WordedPictureData](#wordedpicturedata) | The special settings' page in each language, by the language. |
| `controller` | an object, each name with a [WordedPictureData](#wordedpicturedata) | The controller's page in each language, by the language. |
| `button_rows` | a list, each a [PlaceData](shared.md#placedata) | Where the cursor rests on each row of the controller's page. |
| `button_names` | a list, each a [PlaceData](shared.md#placedata) | Where each button's name lies on the controller's page. |
| `buttons_scroll` | a whole number | How far the controller's page scrolls. |
| `buttons_scroll_step` | a whole number | How far it scrolls each update. |
| `languages` | an object, each name with a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words of the first page's rows of languages as each language set shows them, the one set lit, by the language. |
| `toggles` | an object, each name with an object, each name with a [OptionToggleData](#optiontoggledata) | Each special setting's toggle, by the setting, by the language. |
| `special_rows` | a list, each text | The special settings, in their rows' order. |
| `places` | an object, each name with a [PlaceData](shared.md#placedata) | Where the cursor rests on each choice, by name. |
| `move_sound` | text | The cursor moving. |
| `select_sound` | text | A choice selected. |
| `entry_black_updates` | a whole number | How many updates the screen is black as it is entered. |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata) | Its timelines, by name. |

## OptionsPageData

The pictures and colours the pause screen's options page is cut into.

| Value | Written as | What it is |
| --- | --- | --- |
| `frame` | text | Its frame. |
| `title` | text | Its title. |
| `letters` | text | The colour of its letters. |
| `box` | text | A box of options. |
| `heading` | text | A heading of a box. |
| `label` | a [OptionsLabelsData](#optionslabelsdata) | How its labels look. |
| `brackets` | a [OptionsBracketsData](#optionsbracketsdata) | The brackets about a field. |
| `knob` | text | A slider's knob. |
| `selector` | text | The selector. |

## PauseButtonData

A button of the pause screen's bar.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | text | Its picture lit. |
| `lit_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it lit, placed from its corner. |
| `dim` | text | Its picture dim. |

## PauseData

The pause screen: its backdrops, its bar, its pages, its fades and its sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `backdrops` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The backdrop of each area, by the area. |
| `frame` | a list, each a [PlacedPictureData](#placedpicturedata) | The pictures of its bar. |
| `buttons` | an object, each name with a [PauseButtonData](#pausebuttondata) | The buttons of its bar, by name. |
| `options_page` | a [OptionsPageData](#optionspagedata) | Its options page. |
| `fade` | a [PauseFadeData](#pausefadedata) | How it fades. |
| `held_repeat_delay` | a whole number | How many updates a held button waits before it repeats. |
| `map` | a [PauseMapData](#pausemapdata) | Its map. |
| `area_folder` | text | The folder of the areas' maps. |
| `switched_areas` | a list, each text | The areas the map page switches between, in turn. |
| `sounds` | a [PauseSoundsData](#pausesoundsdata) | Its sounds. |
| `equipment` | a [PauseEquipmentData](#pauseequipmentdata) | Its equipment page. |

## PauseEquipmentData

The pause screen's equipment page.

| Value | Written as | What it is |
| --- | --- | --- |
| `base` | a [PlacedPictureData](#placedpicturedata) | Its base. |
| `hyper` | a [PlacedPictureData](#placedpicturedata) | The hyper beam, in the place of the beams. |
| `hyper_side` | text | The side of the page the beams the hyper beam closes lie on. |
| `beams_right_enters` | text | The equipment the selector enters on moving right from the beams. |
| `apart` | a list, each a list, each text | The groups of equipment that are not on together: one of a group switched on from the column its control lies in switches the others of the group off. The cartridge keeps the spazer and the plasma beam apart. |
| `controls` | an object, each name with a [EquipmentControlData](#equipmentcontroldata) | Its controls, each by the equipment it switches, in the order the selector moves along those of a column. |
| `selector` | a [EquipmentSelectorData](#equipmentselectordata) | Its selector. |
| `wireframes` | an object, each name with a [PlacedPictureData](#placedpicturedata) | Samus's wireframe for each set of what she wears, by its name. |
| `reserve` | a [ReserveData](#reservedata) | How it shows her reserves. |
| `panels` | an object, each name with a [PlacedPictureData](#placedpicturedata) | What is laid on the page beside what the cartridge's shows, each by a name of its own, so that mods add theirs beside one another: a picture, if it has one, and words, which may write [the figures](names.md#figures) of the game so far. The cartridge's page has none. |

## PauseFadeData

How the pause screen fades.

| Value | Written as | What it is |
| --- | --- | --- |
| `levels` | a whole number | How many levels of darkness it fades through. |
| `wait` | a whole number | How many updates each level lasts. |
| `page_out_wait` | a whole number | How many updates each level lasts as a page fades out. |

## PauseMapData

The pause screen's map: how it scrolls, its highlight and arrows, and the sign of where Samus is.

It has all a [ScrollingMapData](#scrollingmapdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `highlight` | a [MapHighlightData](#maphighlightdata) | How its arrows' highlight moves. |
| `arrows` | an object, each name with a [PlacedPicturesData](#placedpicturesdata) | Its arrow of each way, by the way. |
| `indicator` | a [TimelineData](shared.md#timelinedata) | The sign of where Samus is. |

## PauseSoundsData

The pause screen's sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `move` | text | The selector moving. |
| `scroll` | text | The map scrolling into an edge. |
| `switch` | text | A piece of equipment switched. |
| `mode` | text | The reserves' mode changed. |
| `page` | text | A page turned to. |
| `leave` | text | The screen left. |
| `highlight` | text | The highlight coming round. |
| `pour` | text | The reserves poured. |
| `pour_every` | a whole number | How much energy is poured between sounds of pouring. |

## PlacedFontData

Words of the ending: their font and where they lie.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | Their font. |

## PlacedPictureData

A picture laid at a place.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it, each placed from its corner; none for most pictures. |

## PlacedPicturesData

Pictures laid at a place, one shown at a time.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | The pictures. |

## ReadoutBeamData

How the weapon readout shows her beam while she has an ability.

| Value | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability; empty for a beam with none of those before it. |
| `picture` | text | Its picture. |
| `lit_picture` | text | Its picture fully charged. |
| `colour` | text | The colour of its bar and its dot. |

## ReadoutEnergyData

Where her energy in the readout's figures lies at the top left of the HUD, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | How far from the HUD's left edge her tanks and figures begin. |
| `tanks_y` | a whole number | How far down her first row of tanks lies. |
| `more_tanks_y` | a whole number | How far down the row of tanks over the first lies. |
| `tanks_in_a_row` | a whole number | How many tanks a row holds. |
| `figures_y` | a whole number | How far down her figures lie. |
| `reserves_x` | a whole number | How far from the HUD's left edge her reserves' first square lies. |
| `reserves_y` | a whole number | How far down her reserves lie. |
| `square` | a whole number | How large a tank's or a reserve's square is. |
| `pitch` | a whole number | How far each next square lies from the one before. |

## ReadoutItemData

How the weapon readout shows a thing Samus can take in her hand.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its picture. |
| `lit_picture` | text | Its picture as it is taken in hand or used. |
| `colour` | text | The colour of its bar and its dot. |
| `meter` | a [ReadoutMeterData](#readoutmeterdata); may be left out | How its meter shows it in use, for one that needs no count; none where its meter shows nothing of its use. |

## ReadoutMeterData

How the weapon readout's meter shows a thing in use that needs no count: lit from one side or from its middle, over so many updates.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | text | Where the meter lights from: "left" or "middle". |
| `updates` | a whole number | How many updates of use it takes to light the whole meter. |

## RearViewData

A thing seen out of the gunship's rear on the flight to Ceres.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name, which is that of its timeline and its place. |
| `drift` | a [Pixels](shared.md#pixels) | How far it drifts each update. |
| `loops` | true or false | Whether it loops around as it drifts. |
| `lit` | true or false | Whether the navigation lights show on it. |

## ReserveArrowPulseData

The pulsing arrow of Samus's reserves.

It has all a [PlacedPicturesData](#placedpicturesdata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `updates_each` | a whole number | How many updates each picture shows. |

## ReserveBarData

The bar of Samus's reserve tanks.

| Value | Written as | What it is |
| --- | --- | --- |
| `full` | text | A full tank. |
| `end_cap` | text | The cap after the last tank. |
| `fills` | a list, each text | A tank filled by each step. |
| `places` | a list, each a [PlaceData](shared.md#placedata) | The place of each tank. |
| `energy_per_tank` | a whole number | The energy a tank holds. |
| `energy_per_step` | a whole number | The energy of a step of a tank. |
| `flicker_below_steps` | a whole number | The steps below which a part-filled tank flickers. |
| `flicker_updates` | a whole number | How many updates each flicker lasts. |

## ReserveData

How the equipment page shows Samus's reserves.

| Value | Written as | What it is |
| --- | --- | --- |
| `absent` | a [PlacedPictureData](#placedpicturedata) | Their place with none. |
| `arrow_none` | a [PlacedPictureData](#placedpicturedata) | Their arrow with none. |
| `tank` | a [PlacedPictureData](#placedpicturedata) | A tank. |
| `arrow` | a [PlacedPictureData](#placedpicturedata) | Their arrow dim. |
| `arrow_lit` | a [PlacedPictureData](#placedpicturedata) | Their arrow lit. |
| `arrow_pulse` | a [ReserveArrowPulseData](#reservearrowpulsedata) | Their arrow pulsing. |
| `pour_per_update` | a whole number | The energy poured each update. |
| `bar` | a [ReserveBarData](#reservebardata) | The bar of their tanks. |
| `auto` | a [PlacedPictureData](#placedpicturedata) | Their mode when they refill by themselves. |
| `manual` | a [PlacedPictureData](#placedpicturedata) | Their mode when they are poured. |
| `figures` | text | The lettering the figures of how much they hold are written in. |
| `figure_places` | a list, each a [PlaceData](shared.md#placedata) | Where each figure of how much they hold lies, the most significant first. |
| `mode_selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on the line of their mode. |
| `transfer_selector` | a [PlaceData](shared.md#placedata) | Where the selector rests on the pouring line. |

## SaveMapAreaData

An area on the world's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `foreground` | text | Its foreground. |
| `glow` | text | Its glow. |
| `label` | a [SaveMapLabelData](#savemaplabeldata) | Its label. |
| `label_at` | a [PlaceData](shared.md#placedata) | Where the window onto its map opens from. |
| `reveal` | a [SaveMapRevealData](#savemaprevealdata) | How the window onto its map opens. |

## SaveMapData

The map a saved game shows before it starts: the world, then the area saved in.

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_levels` | a whole number | How many levels of darkness it fades through. |
| `entry` | a [SaveMapEntryData](#savemapentrydata) | How its first reveal opens. |
| `world` | a [SaveMapWorldData](#savemapworlddata) | The world's map. |
| `room` | a [SaveMapRoomData](#savemaproomdata) | The map of the area saved in. |
| `return` | a [SaveMapReturnData](#savemapreturndata) | How it closes back onto the world. |
| `load` | a [SaveMapLoadData](#savemaploaddata) | How the game is loaded from it. |
| `stations` | an object, each name with a [SaveStationData](#savestationdata) | The places the game is saved at, by their way in. |
| `sounds` | a [SaveMapSoundsData](#savemapsoundsdata) | Its sounds. |

## SaveMapEntryData

How the map's first reveal opens from the middle of the screen.

| Value | Written as | What it is |
| --- | --- | --- |
| `black_updates` | a whole number | How many updates the screen is black first. |
| `left` | a whole number | The left edge it opens from. |
| `right` | a whole number | The right edge it opens from. |
| `top` | a whole number | The top edge it opens from. |
| `speed` | a whole number | How far it opens each step. |

## SaveMapLabelData

An area's label on the world's map.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | text | Its picture lit, for the area saved in. |
| `lit_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it lit, placed from its corner. |
| `dim_words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | The words written over it dim, placed from its corner. |
| `dim` | text | Its picture dim. |

## SaveMapLoadData

How the saved game is loaded from the map.

| Value | Written as | What it is |
| --- | --- | --- |
| `prelude_updates` | a whole number | How many updates pass before the fade. |
| `black_updates` | a whole number | How many updates the screen is black after it. |

## SaveMapMarkerData

The sign of the station on the room's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `backing` | a [PlacedPictureData](#placedpicturedata) | What it is laid on. |
| `pulse` | a [TimelineData](shared.md#timelinedata) | Its pulse. |

## SaveMapReturnData

How the window closes back onto the world's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `setup_updates` | a whole number | How many updates pass before it closes. |
| `inset` | a whole number | How far inside the screen it begins to close. |
| `fewer_updates` | a whole number | How many updates fewer it closes for than it opened. |

## SaveMapRevealData

How the window onto an area's map opens from its label, its edges in 65536ths of a pixel.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it opens for. |
| `left` | a whole number | How far its left edge moves. |
| `right` | a whole number | How far its right edge moves. |
| `top` | a whole number | How far its top edge moves. |
| `bottom` | a whole number | How far its bottom edge moves. |

## SaveMapRoomData

The map of the area saved in.

| Value | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The colour behind it. |
| `frames` | an object, each name with a [PlacedPictureData](#placedpicturedata) | The frame of each area, by the area. |
| `map` | a [ScrollingMapData](#scrollingmapdata) | How it scrolls. |
| `area_folder` | text | The folder of the areas' maps. |
| `highlight` | a [MapHighlightData](#maphighlightdata) | How its arrows' highlight moves. |
| `arrows` | an object, each name with a [PlacedPicturesData](#placedpicturesdata) | Its arrow of each way, by the way. |
| `marker` | a [SaveMapMarkerData](#savemapmarkerdata) | The sign of the station. |

## SaveMapSoundsData

The save map's sounds.

| Value | Written as | What it is |
| --- | --- | --- |
| `confirm` | text | A choice confirmed. |
| `expand` | text | The window opening. |
| `return` | text | The window closing. |
| `scroll` | text | The map scrolling into an edge. |
| `highlight` | text | The highlight coming round. |

## SaveMapWorldData

The world's map, the areas on it and their labels.

| Value | Written as | What it is |
| --- | --- | --- |
| `title` | a [PlacedPictureData](#placedpicturedata) | Its title. |
| `order` | a list, each text | The areas, in the order their labels are laid. |
| `areas` | an object, each name with a [SaveMapAreaData](#savemapareadata) | Each area, by name. |

## SaveStationData

A place the game is saved at, and where on its area's map it lies, as the rooms' scenes lay the world.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `anchor` | a [PlaceData](shared.md#placedata) | The place its area's map is first laid about. |

## ScriptedScreenData

A screen of the menus that is a mod's code: a way to play, offered as a new game begins, in `modes/`, or a page of the mod's own, opened from its page among the mods, in `pages/`.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | What the player chooses it by, and its heading. |
| `description` | text; may be left out | What it is, said beneath the choices while the cursor is on it; none for one that does not say. |
| `code` | text | The file of code that plays it, by its path in the mod. |

## ScrollingMapData

How a map scrolls through the opening it shows through.

| Value | Written as | What it is |
| --- | --- | --- |
| `cell` | a whole number | The size of a cell of the map, in pixels. |
| `screen_width` | a whole number | The width of the screen. |
| `screen_height` | a whole number | The height of the screen. |
| `opening` | a [OpeningData](#openingdata) | The opening it shows through. |
| `centre_line` | a whole number | The height it is centred on. |
| `left_edge` | a whole number | How far left what shows of it may lie before it can no longer move left. |
| `right_edge` | a whole number | How far right what shows of it may lie before it can no longer move right. |
| `top_edge` | a whole number | How far up what shows of it may lie before it can no longer move up. |
| `bottom_edge` | a whole number | How far down what shows of it may lie before it can no longer move down. |
| `centre_column` | a whole number | The column it is centred on. |
| `row_middle_above_centre` | a whole number | How far above its centre the middle of its rows lies. |
| `here_leftmost` | a whole number | The leftmost place where Samus is may show at. |
| `here_rightmost` | a whole number | The rightmost place where Samus is may show at. |
| `here_top` | a whole number | The highest place where Samus is may show at. |
| `lowest_map_top` | a whole number | The lowest its top may lie. |
| `unrevealed` | a [EdgesData](shared.md#edgesdata) | The bounds of a map with nothing to show, in cells. |
| `scroll_top_speed` | a whole number | Its top speed of scrolling. |
| `scroll_speed_every` | a whole number | How many updates pass between changes of its speed. |

## SecondWordingData

A warning's second wording: words, shown only in the languages that have one.

| Value | Written as | What it is |
| --- | --- | --- |
| `languages` | a list, each text | The languages it is shown in. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each placed on the screen. |
| `shown_after` | a whole number; may be left out | How many updates of the typing pass before it shows. |

## TitleBabyData

The baby Metroid in its glass on the title's floor.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `timeline` | a [TimelineData](shared.md#timelinedata) | Its timeline. |

## TitleCardData

A card of the opening: letters typed one after another on the backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `opening_updates` | a whole number | How many updates pass before its first letter. |
| `hold_updates` | a whole number | How long its last letter stays. |
| `words` | a [PlacedWordsData](shared.md#placedwordsdata) | Its words, typed a letter at a time: where the letter just typed lies, the letters typed before it a letter further along each, as the opening's letter scroll moves them. |

## TitleData

The title: its floor, its opening, its haze and screens, and its demos.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `backdrop` | text | The colour behind it. |
| `floor` | text | The floor's picture. |
| `floor_corner` | a [PlaceData](shared.md#placedata) | Where the floor's picture's corner lies. |
| `floor_per_pixel` | a [Pixels](shared.md#pixels) | How much of the floor each pixel shows at rest. |
| `floor_centre` | a [PlaceData](shared.md#placedata) | The floor's centre. |
| `floor_scroll` | a [PlaceData](shared.md#placedata) | How far the floor is moved at rest. |
| `opening` | a [TitleOpeningData](#titleopeningdata) | Its opening. |
| `baby` | a [TitleBabyData](#titlebabydata) | The baby Metroid. |
| `haze` | a [TitleHazeData](#titlehazedata) | The haze over its floors. |
| `screens` | a list, each a [TitleScreenData](#titlescreendata) | The lab's screens. |
| `demo_after_updates` | a whole number | How many idle updates pass before a demo. |
| `demo_sets` | a list, each a list, each text | Its sets of demos, each the files of its demos. |
| `completed_demo_sets` | a list, each a list, each text | The sets shown after a completed game. |

## TitleFadingData

A picture that fades in where it lies.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture. |
| `fade` | a [ColourStepsData](shared.md#colourstepsdata) | The steps of colours it comes up by. |

## TitleHazeData

The haze over the title's floors.

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The data file of its look. |
| `floors` | a list, each a [HazeFloorData](#hazefloordata) | The floors it lies over. |

## TitleOpeningData

The title's opening: its music, its steps, the logo and the copyright.

| Value | Written as | What it is |
| --- | --- | --- |
| `music` | text | Its music. |
| `letter_updates` | a whole number | How many updates each letter of a card takes. |
| `letter_scroll` | a [PlaceData](shared.md#placedata) | How far each letter moves on as the next is typed. |
| `steps` | a list, each a [TitleStepData](#titlestepdata) | Its steps. |
| `logo` | a [TitleFadingData](#titlefadingdata) | The logo. |
| `logo_hold` | a whole number | How long the logo holds before the copyright. |
| `copyright` | a [TitleFadingData](#titlefadingdata) | The copyright. |
| `copyright_hold` | a whole number | How long the copyright holds before the title rests. |
| `skip_fade_updates` | a whole number | How long the fade of a skip lasts. |
| `leave_fade_levels` | a whole number | How many levels of darkness the title fades through as it is left. |
| `leave_fade_updates` | a whole number | How long that fade lasts. |

## TitlePanData

A move across the floor, which ends where it says.

It has all a [TitleSceneData](#titlescenedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `move_x` | a [Pixels](shared.md#pixels) | How far it moves across each update. |
| `move_y` | a [Pixels](shared.md#pixels) | How far it moves down each update. |
| `ends` | text | How it ends: "x_below" or "y_at_least". |
| `at` | a whole number | Where it ends. |

## TitleSceneData

A step of the opening over the floor: how the floor is drawn, and where.

| Value | Written as | What it is |
| --- | --- | --- |
| `floor_per_pixel` | a [Pixels](shared.md#pixels) | How much of the floor each pixel shows. |
| `x` | a whole number | How far across the floor it begins. |
| `y` | a whole number | How far down the floor it begins. |

## TitleScreenData

A screen of the lab on the title's floor, whose light the lighting shows.

It has all a [PlaceData](shared.md#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | Its width. |
| `height` | a whole number | Its height. |
| `colour` | text | Its colour, as six hexadecimal digits. |

## TitleStepData

A step of the opening: a card, a pan or a zoom.

| Value | Written as | What it is |
| --- | --- | --- |
| `card` | a [TitleCardData](#titlecarddata); may be left out | A card. |
| `pan` | a [TitlePanData](#titlepandata); may be left out | A pan. |
| `zoom` | a [TitleZoomData](#titlezoomdata); may be left out | A zoom. |

## TitleZoomData

The floor drawing back to its own size.

It has all a [TitleSceneData](#titlescenedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `grows_by` | a [Pixels](shared.md#pixels) | How much it grows each time. |
| `every` | a whole number | How many updates pass between growths. |

## TypedWarningData

How a warning is laid out and typed.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | The data file of its font. |
| `x` | a whole number | How far across it is typed. |
| `y` | a whole number | How far down it is typed. |
| `updates_per_letter` | a whole number | How many updates each letter takes. |
| `undelayed_letters` | a whole number | How many letters are typed at once at the start. |
| `letters_per_sound` | a whole number | How many letters each sound of typing is for. |
| `letter_sound` | text | The sound of typing. |
| `second_wordings` | an object, each name with a [SecondWordingData](#secondwordingdata); may be left out | Its second wordings, by the name of each. |

## VisorBandColoursData

The colours of a message's band on the visor: what its words are drawn in, which its glass turns to the visor's, and the visor's own light, each as red, green and blue from nought to one.

| Value | Written as | What it is |
| --- | --- | --- |
| `title` | text | The colour of a title and a notice's words, and of the arrow before an answer: the pause screen's lit labels' amber, which the glass shows brightest. |
| `rule` | text | The colour of the rule over the description: the pause screen's panels' grey, which the glass shows dim. |
| `unchosen` | a list, each a number | The colour of an answer not chosen, as red, green and blue from nought to one. |
| `brightest` | a list, each a number | The visor's brightest light: a title, the cursor, its edge's running light, and its line and dot as it opens and closes. |
| `light` | a list, each a number | The visor's light: the words, their glow and the band's edge. |
| `dim` | a list, each a number | The visor's dim light, the rule, at the grey's level. |
| `ghost` | a list, each a number | The tint of the afterglow the words leave as it closes. |
| `glass` | a list, each a number | The glass behind the words. |
| `roll` | a list, each a number | The faint bar rolling down behind the words. |
| `grain` | a list, each a number | The glass's faint grain. |
| `orange` | a list, each a number | A notice's orange glass: its light's green, its green again and its red, each taken so much of. |

## VisorBandLayoutData

Where a message's band on the visor lays what it holds, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `pad` | a whole number | How far its edges lie past what it holds, above and below. |
| `frame_size` | a whole number | How large the frame about an item's picture is. |
| `frame_gap` | a whole number | How far the words lie from the frame. |
| `inset` | a whole number | How far it keeps from the HUD above it and the foot of the screen. |
| `title_gap` | a whole number | How far under the title how the item is used begins. |
| `use_gap` | a whole number | How far apart its large letters' lines lie. |
| `rule_above` | a whole number | How far under the last large line the rule lies. |
| `rule_gap` | a whole number | How far under the rule the description begins. |
| `description_gap` | a whole number | How much further apart two of the description's paragraphs lie. |
| `small_space` | a whole number | How wide a space is between the description's small words. |
| `small_line_gap` | a whole number | How far apart the description's lines lie. |
| `reach` | a whole number | How far past its edges its light and its curve reach. |
| `edge_out` | a whole number | How far its edges lie past what it holds, as its shader draws them. |
| `words_width` | a whole number | How wide the words' column is: a column and the item's frame fit on the standard screen with an edge. |

## VisorMessagesData

What the messages shown on Samus's visor are drawn with.

| Value | Written as | What it is |
| --- | --- | --- |
| `keys` | an object, each name with text | The white key each button's glyph is shown as, by the glyph's picture. |
| `frame` | text | The frame about an item's picture. |
| `small_letters` | text | The lettering of an item's description, small. |
| `small_marks` | text | The lettering of the marks that has not. |
| `layout` | a [VisorBandLayoutData](#visorbandlayoutdata) | Where it lays what it holds. |
| `colours` | a [VisorBandColoursData](#visorbandcoloursdata) | Its colours. |
| `notices` | a list, each text | The messages that are a station's or the gunship's notices, laid from the left on orange glass. |

## WeaponReadoutData

What the weapon readout and the energy display are drawn with, in the HUD styles other than CLASSIC.

| Value | Written as | What it is |
| --- | --- | --- |
| `items` | an object, each name with a [ReadoutItemData](#readoutitemdata) | How each thing she can take in her hand is shown, by its name. |
| `inset` | a whole number | How far the readout's column lies from the display's right edge and its foot. |
| `energy` | a [ReadoutEnergyData](#readoutenergydata) | Where her energy lies. |
| `beams` | a list, each a [ReadoutBeamData](#readoutbeamdata) | Her beam's pictures: the first whose ability she has is shown, so the last is for a beam with none. |
| `figures` | a list, each text | The pictures of its ten figures, white. |
| `unlimited` | text | The sign of what needs no count, white. |
| `auto` | text | The word beside reserves that refill her by themselves, white. |
| `low` | text | The colour of a count at a quarter or less. |
| `empty` | text | The colour of a count at nought. |
| `dot` | text | The colour of the dot of a thing not selected. |
| `empty_dot` | text | The colour of the dot of one with none left. |
| `tank` | text | The colour of a full energy tank. |
| `empty_tank` | text | The colour of an empty one. |
| `hurt` | text | The colour her energy turns as she is hit. |
| `reserve` | text | The colour of what the reserve tanks hold. |
| `empty_reserve` | text | The colour of what they do not. |
| `tick_sound` | text | The sound of a count climbing. |
| `emptied_sound` | text | The sound of a count coming to nought. |

## WordedPictureData

A picture with words written over it where the cartridge spelt them: a menu's page, say.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture, without its words. |
| `words` | a list, each a [PlacedWordsData](shared.md#placedwordsdata) | Its words, each at its place in the picture. |
