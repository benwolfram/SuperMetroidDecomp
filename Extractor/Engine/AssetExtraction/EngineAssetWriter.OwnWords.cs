namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The words of the Godot game's own screens, which the cartridge has none of (#4834): its options menu and the pages it
/// opens, the Mapping page's rows and buttons, the making of a controller's layout, the page of difficulties, the title's
/// choices, the controls laid over play on a touch screen and the debug page's glitch beams; and each language's own name,
/// as the options menu shows it. In braces in them is what the game writes in their place (<c>{seconds}</c>).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Each of the game's own words, by the name the Godot game asks for them by.</summary>
    private static readonly IReadOnlyDictionary<string, string> OwnWords = new Dictionary<string, string>
    {
        // The language a file of words is in, as the options menu's LANGUAGE shows it, and which of the cartridge's
        // languages it is built on (#4834).
        // The language's own name, and its country's flag, in Unicode's regional indicator letters (#4870): the owner's
        // words, "I want English to be the american flag with the name "English (simplified)"".
        ["language"] = "ENGLISH (SIMPLIFIED)",
        ["language_flag"] = "\U0001F1FA\U0001F1F8",
        ["cartridge_language"] = "english",

        // The language's locale, as Godot names locales: the game's setup is shown in the language nearest the device's.
        ["locale"] = "en",

        // The options menu's pages, by their headings.
        ["menu_options"] = "SETTINGS",
        ["menu_configuration"] = "CONFIGURATION",

        // The line at the foot of the pause screen's CONFIGURATION page, saying what the buttons do there: on the row of its
        // tabs, and on a setting.
        ["menu_hint_tab"] = "TAB",
        ["menu_hint_settings"] = "SETTINGS",
        ["menu_hint_change"] = "CHANGE",
        ["menu_hint_choose"] = "CHOOSE",
        ["menu_hint_tabs"] = "TABS",

        // What that line says instead on a setting that is held, why it is.
        ["menu_held_lights"] = "LOCKED WHILE ENABLE LIGHTS IS OFF",
        ["menu_held_hud_classic"] = "LOCKED WHILE HUD IS CLASSIC",
        ["menu_held_tas_sync"] = "LOCKED WHILE TAS SYNC IS ON",
        ["menu_held_full_screen"] = "LOCKED WHILE FULL SCREEN IS ON",
        ["menu_held_unmapped"] = "LOCKED FOR THIS SCHEME",

        // The groups of the GAMEPLAY tab: the cartridge's own settings, and the options that change play.
        ["menu_group_cartridge"] = "CARTRIDGE",
        ["menu_group_quality_of_life"] = "QUALITY OF LIFE",

        // The line at the foot of the pause screen's CONFIGURATION page saying what the setting chosen does.
        ["menu_about_enable_lights"] = "LIGHT AND SHADOW IN EVERY ROOM.",
        ["menu_about_darkness"] = "HOW DARK ROOMS ARE AWAY FROM LIGHTS.",
        ["menu_about_visor_light"] = "HOW MUCH LIGHT THE VISOR CASTS AROUND SAMUS.",
        ["menu_about_3d_effects"] = "BLASTS AND GLOWS LIGHT THE ROOM IN DEPTH.",
        ["menu_about_reduced_motion"] = "LESS FLICKER, SHAKE AND SLIDING ON THE TITLE, THE PAUSE SCREEN AND THE HUD.",
        ["menu_about_flashing"] = "SAMUS BLINKS WHEN HURT AND ON ELEVATORS.",
        ["menu_about_hud_style"] = "HOW THE HUD LOOKS. VISOR ALSO CHANGES HOW LONG STATIONS AND GAME OVER TAKE, UNLESS TAS SYNC IS ON.",
        ["menu_about_weapon_readout"] = "THE SIZE OF THE WEAPON READOUT. OFF SHOWS THE ICONS INSTEAD.",
        ["menu_about_aspect_ratio"] = "THE SHAPE OF THE PICTURE.",
        ["menu_about_resolution"] = "THE SIZE OF THE WINDOW.",
        ["menu_about_full_screen"] = "FILL THE WHOLE SCREEN.",
        ["menu_about_renderer"] = "WHAT DRAWS THE GAME FROM ITS NEXT START.",
        ["menu_about_in_use"] = "WHAT DRAWS THE GAME NOW.",
        ["menu_about_restart"] = "START THE GAME AGAIN WITH THE NEW RENDERER.",
        ["menu_about_style"] = "THE SET OF CONTROLS TO PLAY WITH.",
        ["menu_about_mapping"] = "CHOOSE WHICH BUTTON DOES WHAT.",
        ["menu_about_auto_run"] = "RUN WITHOUT HOLDING THE RUN BUTTON.",
        ["menu_about_haptics"] = "FEEL THE BIG EXPLOSIONS AS A RUMBLE.",
        ["menu_about_touch"] = "THE CONTROLS SHOWN ON THE TOUCH SCREEN.",
        ["menu_about_touch_controls"] = "SHOW BUTTONS ON THE TOUCH SCREEN.",
        ["menu_about_touch_layout"] = "DRAG THE TOUCH BUTTONS TO MOVE AND RESIZE THEM.",
        ["menu_about_touch_opacity"] = "HOW SOLID THE TOUCH BUTTONS ARE.",
        ["menu_about_scheme"] = "HOW THE TOUCH BUTTONS ARE LAID OUT.",
        ["menu_about_deadzone"] = "HOW FAR A STICK MOVES BEFORE IT COUNTS.",
        ["menu_about_diagonal"] = "HOW FAR A STICK LEANS BEFORE IT READS AS A DIAGONAL.",
        ["menu_about_background_input"] = "READ THE CONTROLLER WHILE THE WINDOW IS NOT IN FRONT.",
        ["menu_about_icon_cancel"] = "A NEW ROOM PUTS AWAY THE ITEM CHOSEN AND LEAVES THE BEAM.",
        ["menu_about_moonwalk"] = "WALK BACKWARDS WHILE AIMING.",
        ["menu_about_tas_sync"] = "PLAY EXACTLY AS THE CARTRIDGE. LOCKS THE OPTIONS THAT CHANGE PLAY.",
        ["menu_about_accurate_time"] = "THE CLEAR TIME COUNTS EVERY SECOND WITH DOORS AND PAUSES.",
        ["menu_about_fast_doors"] = "DOORS OPEN AND ROOMS SCROLL IN FASTER.",
        ["menu_about_fast_elevators"] = "ELEVATORS RIDE FASTER.",
        ["menu_about_no_item_fanfare"] = "A SHORT SOUND IN PLACE OF THE ITEM FANFARE.",
        ["menu_about_respin"] = "START A SPIN JUMP AGAIN IN THE AIR.",
        ["menu_about_speedkeep"] = "KEEP DASH SPEED THROUGH A LANDING.",
        ["menu_about_infinite_space_jump"] = "SPACE JUMP AT ANY SPEED OF FALL.",
        ["menu_about_charge_saw"] = "A CHARGED BEAM CUTS WHAT IT TOUCHES AS THE SPIN DOES.",
        ["menu_about_fast_saves"] = "SAVE STATIONS TAKE ONE SECOND, NOT 2.8.",
        ["menu_about_no_save_prompt"] = "SAVE STATIONS SAVE WITHOUT ASKING. MOVE TO CANCEL.",
        ["menu_about_no_save_pause"] = "PLAY GOES ON AS THE SAVE MESSAGE SHOWS.",
        ["menu_about_bgm"] = "HOW LOUD THE MUSIC IS.",
        ["menu_about_sfx"] = "HOW LOUD THE SOUND EFFECTS ARE.",
        ["menu_about_stereo"] = "HEAR A SOUND FROM ITS SIDE OF THE SCREEN.",
        ["menu_about_language"] = "THE LANGUAGE OF THE WORDS IN THE GAME.",
        ["menu_about_item_descriptions"] = "AN ITEM MESSAGE SAYS WHAT THE ITEM DOES.",
        ["menu_debug"] = "DEBUG",
        ["menu_graphics"] = "GRAPHICS",
        ["menu_controls"] = "CONTROLS",
        ["menu_gameplay"] = "GAMEPLAY",
        ["menu_audio"] = "AUDIO",
        ["menu_text"] = "TEXT",
        ["menu_mapping"] = "MAPPING",
        ["menu_advanced"] = "ADVANCED",
        ["menu_filter"] = "FILTER",
        ["menu_hud_style"] = "HUD",
        ["menu_weapon_readout"] = "WEAPON",
        ["menu_touch_mapping"] = "TOUCH MAPPING",
        ["menu_gamepad"] = "GAMEPAD",
        ["menu_touch"] = "TOUCH",

        // The rows that leave a page, the home warning (#4646), and what a row shows while it waits.
        ["menu_exit"] = "EXIT",
        ["menu_back"] = "BACK",
        ["menu_quit_to_title"] = "QUIT TO TITLE",
        ["menu_waiting"] = "...",

        // The settings' values.
        ["menu_on"] = "ON",
        ["menu_off"] = "OFF",
        ["menu_none"] = "NONE",
        ["menu_control_style_classic"] = "CLASSIC",
        ["menu_control_style_modern"] = "MODERN",
        ["menu_touch_scheme_classic"] = "CLASSIC",
        ["menu_touch_scheme_modern"] = "MODERN",
        ["menu_hud_style_classic"] = "CLASSIC",
        ["menu_hud_style_floating"] = "FLOATING",
        ["menu_hud_style_visor"] = "VISOR",
        ["menu_weapon_readout_small"] = "SMALL",
        ["menu_weapon_readout_large"] = "LARGE",
        ["menu_weapon_readout_off"] = "OFF",
        ["menu_reveal_public"] = "PUBLIC",
        ["menu_reveal_secret"] = "SECRET",

        // Graphics, and the Filter page under it.
        ["menu_lighting"] = "LIGHTING",
        ["menu_display"] = "DISPLAY",
        ["menu_enable_lights"] = "ENABLE LIGHTS",
        ["menu_darkness"] = "DARKNESS",
        ["menu_visor_light"] = "VISOR LIGHT",
        ["menu_3d_effects"] = "3D EFFECTS",
        ["menu_aspect_ratio"] = "ASPECT RATIO",
        ["menu_resolution"] = "RESOLUTION",
        ["menu_full_screen"] = "FULL SCREEN",
        ["menu_renderer"] = "RENDERER",
        ["menu_renderer_auto"] = "AUTO",
        ["menu_renderer_opengl"] = "OPENGL",
        ["menu_renderer_d3d11"] = "DIRECT3D 11",
        ["menu_renderer_vulkan"] = "VULKAN",
        ["menu_renderer_vulkan_mobile"] = "VULKAN MOBILE",
        ["menu_renderer_d3d12"] = "DIRECT3D 12",
        ["menu_in_use"] = "IN USE",
        ["menu_restart"] = "RESTART",
        ["gba_moved"] = "THE GBA CONTROLS ARE NOW A MOD, AND YOUR STYLE IS NOW CLASSIC.\n\nTO HAVE THEM BACK, INSTALL GBA CONTROLS FROM MODS, THEN CHOOSE GBA AS THE STYLE IN OPTIONS, CONTROLS.",
        ["menu_restart_notice"] = "THE GAME WILL NOW RESTART.",
        ["menu_ok"] = "OK",

        // The page of the folder the saves, the mods and the options are kept in, on Android (#5091).
        ["menu_folder"] = "SAVES FOLDER",
        ["menu_folder_choose"] = "CHANGE FOLDER",
        ["menu_folder_notice"] = "SAVES, MODS AND SETTINGS ARE KEPT IN {folder}.",
        ["menu_folder_own"] = "UNINSTALLING THE GAME WILL DELETE YOUR SAVES, MODS AND SETTINGS. PICK A FOLDER TO KEEP THEM SAFE.",

        ["menu_renderer_next_start"] = "THE NEW RENDERER IS USED FROM THE NEXT START.",
        ["menu_search"] = "SEARCH",
        ["menu_cant_use"] = "CAN'T USE",

        // Controls, and the Mapping, Advanced and Touch Mapping pages under it.
        ["menu_style"] = "STYLE",
        ["menu_auto_run"] = "AUTO RUN",
        ["menu_haptics"] = "HAPTICS",
        ["menu_reduced_motion"] = "REDUCED MOTION",
        ["menu_flashing"] = "FLASHING",
        ["menu_modern_banners"] = "MODERN BANNERS",
        ["menu_deadzone"] = "DEADZONE",
        ["menu_diagonal"] = "DIAGONAL",
        ["menu_background_input"] = "BACKGROUND INPUT",
        ["menu_face_buttons"] = "BUTTONS",
        ["menu_face_buttons_default"] = "DEFAULT",
        ["menu_face_buttons_xbox"] = "XBOX",
        ["menu_face_buttons_xboxcoloured"] = "XBOX+",
        ["menu_face_buttons_nintendo"] = "NINTENDO",
        ["menu_face_buttons_playstation"] = "PLAYSTATION",
        ["menu_touch_controls"] = "TOUCH CONTROLS",
        ["menu_touch_layout"] = "LAYOUT",
        ["menu_touch_opacity"] = "OPACITY",
        ["menu_scheme"] = "SCHEME",
        ["menu_reset_to_default"] = "RESET TO DEFAULT",
        ["menu_continue"] = "CONTINUE",
        ["menu_advanced_notice"] = "CONTINUING WILL CREATE A CUSTOM CONTROLLER MAPPING FOR CONTROLLERS THAT REPORT INCORRECTLY.",

        // Gameplay.
        ["menu_icon_cancel"] = "ICON CANCEL",
        ["menu_moonwalk"] = "MOONWALK",
        ["menu_tas_sync"] = "TAS SYNC",
        ["menu_tas_sync_notice"] = "TAS SYNC PLAYS EXACTLY AS THE CARTRIDGE DOES, FRAME FOR FRAME, SO THAT RECORDED TAS MOVIES PLAY BACK AS THEY WERE MADE. WHILE IT IS ON, AUTO RUN, THE CONTROL STYLE, FAST DOORS, FAST ELEVATORS, NO ITEM FANFARE, RESPIN, SPEEDKEEP, INFINITE SPACE JUMP, CHARGE SAW, THE HARD DIFFICULTY AND EVERY MOD THAT CHANGES PLAY DO NOTHING.",
        ["menu_turn_on"] = "TURN ON",
        ["import_heading"] = "IMPORT",
        ["import_file"] = "FILE",
        ["import_from"] = "FROM",
        ["import_to"] = "TO",
        ["import_take"] = "IMPORT",
        ["import_choose"] = "Choose a Super Metroid save file (.srm, .sav)",
        ["import_file_description"] = "CHOOSE THE .SRM OR .SAV FILE\nOF SUPER METROID.",
        ["import_from_description"] = "SAVED GAME {slot} OF THE FILE\n{time} PLAYED, {energy} ENERGY.",
        ["import_to_empty"] = "SAMUS {slot} IS EMPTY.",
        ["import_to_held"] = "SAMUS {slot} HOLDS A GAME,\nWHICH IMPORT REPLACES.",
        ["import_confirm"] = "PRESS IMPORT AGAIN\nTO REPLACE SAMUS {slot}.",
        ["import_unreadable"] = "THE FILE CANNOT BE READ.",
        ["import_not_a_save"] = "THE FILE HOLDS NO SAVED\nGAME OF SUPER METROID.",
        ["import_failed"] = "A SAVED GAME OF THE FILE\nCANNOT BE TAKEN. SEE THE LOG.",
        ["menu_accurate_time"] = "ACCURATE TIME",
        ["menu_fast_doors"] = "FAST DOORS",
        ["menu_fast_elevators"] = "FAST ELEVATORS",
        ["menu_no_item_fanfare"] = "NO ITEM FANFARE",
        ["menu_respin"] = "RESPIN",
        ["menu_speedkeep"] = "SPEEDKEEP",
        ["menu_infinite_space_jump"] = "INFINITE SPACE JUMP",
        ["menu_charge_saw"] = "CHARGE SAW",
        ["menu_fast_saves"] = "FAST SAVES",
        ["menu_no_save_prompt"] = "NO SAVE PROMPT",
        ["menu_no_save_pause"] = "NO SAVE PAUSE",

        // Audio and text.
        ["menu_bgm"] = "MUSIC",
        ["menu_sfx"] = "SFX",
        ["menu_stereo"] = "STEREO",
        ["menu_language"] = "LANGUAGE",
        ["menu_item_descriptions"] = "ITEM DESCRIPTIONS",

        // The directions as an item's message writes them in the cartridge's box ({down}).
        ["word_up"] = "UP",
        ["word_down"] = "DOWN",
        ["word_left"] = "LEFT",
        ["word_right"] = "RIGHT",

        // A station's work as the visor reads it out, at work and done, in place of its done message: fourteen letters at most.
        ["station_saving"] = "SAVING",
        ["station_save_complete"] = "SAVE COMPLETE",
        ["station_recharging"] = "RECHARGING",
        ["station_energy_full"] = "ENERGY FULL",
        ["station_reloading"] = "RELOADING",
        ["station_missiles_full"] = "MISSILES FULL",
        ["station_downloading"] = "DOWNLOADING",
        ["station_map_updated"] = "MAP UPDATED",

        // The tester's debug page, and its glitch beams (#4585).
        ["menu_invincibility"] = "INVINCIBILITY",
        ["menu_infinite_ammo"] = "INFINITE AMMO",
        ["menu_all_equipment"] = "ALL EQUIPMENT",
        ["menu_unlock_tourian"] = "UNLOCK TOURIAN",
        ["menu_reset_bosses"] = "RESET BOSSES",
        ["menu_hold_countdown"] = "HOLD COUNTDOWN",
        ["menu_reveal_map"] = "REVEAL MAP",
        ["menu_ending_time"] = "ENDING TIME",
        ["glitch_var_beam"] = "VAR BEAM",
        ["glitch_chainsaw"] = "CHAINSAW",
        ["glitch_spacetime_beam"] = "SPACETIME BEAM",
        ["glitch_murder_beam"] = "MURDER BEAM",

        // The Mapping page's rows, by the actions they bind, and how it names a controller's buttons.
        ["mapping_up"] = "UP",
        ["mapping_down"] = "DOWN",
        ["mapping_left"] = "LEFT",
        ["mapping_right"] = "RIGHT",
        ["mapping_shot"] = "SHOT",
        ["mapping_jump"] = "JUMP",
        ["mapping_dash"] = "DASH",
        ["mapping_item_select"] = "ITEM SELECT",
        ["mapping_item_cancel"] = "ITEM CANCEL",
        ["mapping_angle_up"] = "ANGLE UP",
        ["mapping_angle_down"] = "ANGLE DOWN",
        ["mapping_missile"] = "MISSILE",
        ["mapping_super_missile"] = "SUPER MISSILE",
        ["mapping_power_bomb"] = "POWER BOMB",
        ["mapping_xray"] = "X-RAY",
        ["mapping_grapple"] = "GRAPPLE",
        ["mapping_morph"] = "MORPH",
        ["mapping_select_missile"] = "SELECT MISSILE",
        ["mapping_select_super_missile"] = "SELECT SUPER",
        ["mapping_select_power_bomb"] = "SELECT POWER BOMB",
        ["mapping_select_xray"] = "SELECT X-RAY",
        ["mapping_select_grapple"] = "SELECT GRAPPLE",
        ["mapping_none"] = "NONE",
        ["mapping_pad"] = "PAD {number}",
        ["mapping_axis"] = "AXIS {number}",
        ["mapping_cross"] = "CROSS",
        ["mapping_circle"] = "CIRCLE",
        ["mapping_square"] = "SQUARE",
        ["mapping_triangle"] = "TRIANGLE",

        // The making of a controller's layout (#4753): the owner's words while the controller is picked, then each
        // control asked for with the seconds left for it.
        ["setup_picking"] = "PRESS ANY BUTTON ON THE CONTROLLER YOU WANT TO MAP TO BEGIN",
        ["setup_l1"] = "PRESS L1 {seconds}",
        ["setup_l2"] = "PRESS L2 {seconds}",
        ["setup_l3"] = "PRESS L3 {seconds}",
        ["setup_r1"] = "PRESS R1 {seconds}",
        ["setup_r2"] = "PRESS R2 {seconds}",
        ["setup_r3"] = "PRESS R3 {seconds}",
        ["setup_dpad_up"] = "PRESS D-PAD UP {seconds}",
        ["setup_dpad_down"] = "PRESS D-PAD DOWN {seconds}",
        ["setup_dpad_left"] = "PRESS D-PAD LEFT {seconds}",
        ["setup_dpad_right"] = "PRESS D-PAD RIGHT {seconds}",
        ["setup_left_stick_right"] = "PUSH LEFT STICK RIGHT {seconds}",
        ["setup_left_stick_down"] = "PUSH LEFT STICK DOWN {seconds}",
        ["setup_right_stick_right"] = "PUSH RIGHT STICK RIGHT {seconds}",
        ["setup_right_stick_down"] = "PUSH RIGHT STICK DOWN {seconds}",
        ["setup_start"] = "PRESS START {seconds}",
        ["setup_select"] = "PRESS SELECT {seconds}",
        ["setup_bottom_face"] = "PRESS BOTTOM FACE BUTTON {seconds}",
        ["setup_right_face"] = "PRESS RIGHT FACE BUTTON {seconds}",
        ["setup_left_face"] = "PRESS LEFT FACE BUTTON {seconds}",
        ["setup_top_face"] = "PRESS TOP FACE BUTTON {seconds}",

        // The page of difficulties (#3038), and what each is, a line at a time (#4649).
        ["difficulty_heading"] = "DIFFICULTY",
        ["difficulty_normal"] = "NORMAL",
        ["difficulty_hard"] = "HARD",
        ["difficulty_normal_description"] = "THE ORIGINAL DIFFICULTY",
        ["difficulty_hard_description"] = "DOUBLE DAMAGE TO SAMUS\nLAVA AND ACID HURT MORE\nHALF DAMAGE FROM HER WEAPONS\nNO ENERGY DROPS\nHALF MISSILE DROPS\nSAVE STATIONS REFILL ALL",

        ["pause_objectives"] = "OBJECTIVES",
        ["pause_objectives_button"] = "OBJ",

        // The title at rest: its prompt, its corner's buttons, and the box that asks whether to quit.
        ["title_menu_start"] = "PRESS START",
        ["title_menu_mods"] = "MODS",
        ["title_menu_tap"] = "TAP TO START",
        ["title_menu_options"] = "SETTINGS",
        ["title_menu_update"] = "UPDATE",
        ["title_menu_quit"] = "QUIT",
        ["title_menu_quit_ask"] = "QUIT THE GAME?",
        ["title_menu_yes"] = "YES",
        ["title_menu_no"] = "NO",

        // The page of mods (#4860).
        ["mod_failure_heading"] = "MOD ERROR",
        ["mod_failure_title"] = "TITLE",
        ["mod_failure_line"] = "{file}, LINE {line}",
        ["mod_other_api"] = "ITS CODE IS WRITTEN FOR VERSION {api} OF WHAT THE GAME OFFERS MODS. THIS GAME HAS VERSION {offered}.",
        ["mod_needs"] = "IT NEEDS {mod} SWITCHED ON.",
        ["mod_conflicts"] = "IT CANNOT BE SWITCHED ON BESIDE {mod}.",
        ["mod_no_folder"] = "ITS FOLDER, MODS/{folder}, IS MISSING. YOU CAN PLAY WITHOUT IT, OR INSTALL IT AGAIN.",
        ["mod_no_manifest"] = "THERE'S NO MOD.JSON IN ITS FOLDER, MODS/{folder}. YOU CAN PLAY WITHOUT IT, OR INSTALL IT AGAIN.",
        ["mods_set_aside"] = "LEFT OUT: IT IS WRONG",
        ["mod_hung"] = "IT GOES ON AND DOES NOT ANSWER. TO STOP IT: ESC, START, OR A TOUCH.",
        ["modes_heading"] = "PLAY",
        ["modes_game"] = "THE GAME",
        ["modes_game_description"] = "THE GAME AS IT IS,\nFROM ITS BEGINNING.",
        ["mods_reload"] = "READ AGAIN",
        ["mods_heading"] = "MODS",
        ["mods_import"] = "IMPORT",
        ["mods_installed_list"] = "INSTALLED",
        ["mods_browse"] = "BROWSE",
        ["mods_search"] = "SEARCH",
        ["mods_search_prompt"] = "SEARCH FOR:",
        ["mods_repositories"] = "REPOSITORIES",
        ["mods_add_repository"] = "ADD REPOSITORY",
        ["mods_remove"] = "REMOVE",
        ["mods_install"] = "INSTALL",
        ["mods_source"] = "FROM {repository}",
        ["mods_found_none"] = "NO MODS FOUND",
        ["mods_added"] = "ADDED {repository}",
        ["mods_removed"] = "REMOVED {repository}",
        ["mods_default"] = "DEFAULT",
        ["mods_enabled"] = "ENABLED",
        ["mods_move_up"] = "MOVE UP",
        ["mods_move_down"] = "MOVE DOWN",
        ["mods_update"] = "UPDATE",
        ["mods_update_offered"] = "\u2191 {name}",
        ["mods_uninstall"] = "UNINSTALL",
        ["mods_tags"] = "TAGS {tags}",
        ["mods_tag"] = "TAG",
        ["mods_all"] = "ALL",
        ["mods_details"] = "DETAILS",
        ["mods_more"] = "MORE",
        ["mods_previews"] = "PREVIEWS",
        ["mods_preview_count"] = "{at} OF {count}",
        ["mods_author"] = "BY {author}",
        ["mods_changes_play"] = "CHANGES PLAY",
        ["mods_none"] = "NO MODS INSTALLED",
        ["mods_choose"] = "Choose a mod or a sprite sheet",
        ["mods_repository"] = "REPOSITORY: OWNER/NAME",
        ["mods_working"] = "WORKING...",
        ["mods_installed"] = "INSTALLED {name}",
        ["mods_up_to_date"] = "UP TO DATE",
        ["mods_uninstalled"] = "UNINSTALLED {name}",
        ["mods_failed"] = "FAILED: {why}",
        ["mods_file_unreadable"] = "THE FILE COULD NOT BE READ: {error}.",

        // The controls laid over play on a touch screen (#4814): the cartridge's buttons in CLASSIC, shoot and jump in MODERN.
        ["touch_a"] = "A",
        ["touch_b"] = "B",
        ["touch_x"] = "X",
        ["touch_y"] = "Y",
        ["touch_l"] = "L",
        ["touch_r"] = "R",
        ["touch_select"] = "SELECT",
        ["touch_start"] = "START",
        ["touch_shot"] = "SHOT",
        ["touch_jump"] = "JUMP",

        // What a diagnostic run shows while the Windows build's diagnostic program records and packs it (#4907), drawn
        // in Godot's own font. In braces, what the game writes in their place.
        ["diagnostic_starting"] = "Starting the CPU recording. The demos play once it has started.",
        ["diagnostic_saving"] = "The demos are over. Saving the CPU recording.",
        ["diagnostic_filtering"] = "Keeping the game's own thread switches in the recording.",
        ["diagnostic_packing"] = "Compressing the report into parts: {percent}%",
        ["diagnostic_done"] = "Done. Send every file in the folder that opened.",
        ["diagnostic_failed"] = "The diagnostic failed: {reason}",
        ["diagnostic_lost"] = "The diagnostic's program closed before it was done.",

        // What the Android diagnostic shows before its run and after it (#4942), drawn in Godot's own font.
        ["diagnostic_intro"] = "This plays the game's demos with your settings and mods and times every frame, recording your device's heat and the speed of its cores meanwhile. Leave the device alone until the demos are over.\n\nPress any button to start.",
        ["diagnostic_ready"] = "The report is ready. Save it where you can find it, to attach it to your ticket. It holds the frame times, your device's model, speed and heat, and the game's settings and mods.\n\nPress any button to save it. Android asks you where to put it, which lets this app write that one file and nothing else on your device.",
        ["diagnostic_saved"] = "The report is saved. Attach the zip to your ticket.",

        // What the game shows as it draws each of its shaders once, before play, so none is compiled in play, drawn in
        // Godot's own font.
        ["shaders_preparing"] = "Preparing the game's shaders. This is done once, and again when they change.",

        // What the next start shows after one that ended drawing a shader (#4970), in Godot's own font: what is asked of
        // the player, and the facts to picture, each written in its place in braces.
        ["shader_crash"] = "The game closed last time while it was preparing its shaders.\nPlease take a screenshot of this screen, and open a ticket with it or post it on Discord:\ngithub.com/MrJackSpade/SuperMetroidDecomp/issues\ndiscord.gg/N2W9pE7qWM",
        ["shader_crash_facts"] = "Shader {step} of {steps}: {shader}\nGame {version}, shaders {shaders}\nGraphics card: {card}\nDriver: {driver}\nRenderer: {renderer}\nDevice: {device}, {system}\nReason: {reason}",
        ["shader_crash_unknown"] = "unknown",
        ["shader_crash_continue"] = "CONTINUE",

        // What Android's game asks before anything is opened (#5091), in Godot's own font: where the saves, the mods and the
        // options are to be kept, and why.
        ["folder_ask"] = "Where should your saves, mods and settings be kept?\n\nRight now, uninstalling the game deletes them. Pick your own folder and they will survive an uninstall. Any you already have will be moved there.\n\nReinstalling? Pick the same folder as before to get them back.\n\nAndroid will then ask for file access. Turn on the switch and press back.",
        ["folder_again"] = "Your saves, mods and settings are in:\n{folder}\n\nPick a different folder to move them.",
        ["folder_lost"] = "The game can't open your saves folder:\n{folder}\n\nIt may have been deleted, its SD card may be out, or file access may be off. Pick it again to reconnect it, or pick a different one.\n\nIf you skip, the game starts without those saves, mods and settings. They won't be deleted.",
        ["folder_refused"] = "That folder can't be used. It is a saves or mods folder itself, or it contains saves, mods or settings from another app.\n\nPick a different folder, or make a new one.",
        ["folder_elsewhere"] = "That folder can't be used. Pick one on this device or its SD card.",
        ["folder_not_allowed"] = "File access is off, so the game can't use that folder.\n\nPick it again and turn on the switch Android shows you.",
        ["folder_failed"] = "Couldn't use that folder:\n{error}\n\nTry again, or pick a different one.",
        ["folder_both"] = "That folder already has saves, mods or settings for this game, and you have some in the game too.\n\nWhich do you want to use? The others will stay in the folder as a backup.",
        ["folder_moving"] = "Moving your saves, mods and settings...",
        ["folder_choose"] = "PICK A FOLDER",
        ["folder_skip"] = "SKIP",
        ["folder_keep"] = "DON'T CHANGE IT",
        ["folder_theirs"] = "USE THE ONES IN THE FOLDER",
        ["folder_mine"] = "USE THE ONES IN THE GAME",
    };

    /// <summary>Gives the game's own words, and the Japanese one's own name.</summary>
    private void GiveOwnWords()
    {
        foreach ((string name, string words) in OwnWords)
            Words(name, words);
        JapaneseWords("language", "JAPANESE");
        JapaneseWords("language_flag", "\U0001F1EF\U0001F1F5");
        JapaneseWords("cartridge_language", "japanese");
    }
}
