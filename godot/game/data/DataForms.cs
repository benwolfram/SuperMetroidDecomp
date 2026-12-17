using Engine.Content;
using Game.Randomizer;

namespace Game.Data;

/// <summary>
/// What the game's data files are written as, by their paths (<see cref="DataForm"/>): all but those of the kinds that lie
/// wherever something names them (<see cref="DataForm.ByWhatTheyHold"/>), a definition that names a scene among them. A
/// file that is read as a kind of its own anywhere in the game has its line here, so that the reference of what mods reach
/// tells of it.
/// </summary>
public static class DataForms
{
    /// <summary>Every form.</summary>
    public static IReadOnlyList<DataForm> All { get; } =
    [
        // The kinds the engine reads.
        DataForm.Of<BlockTypeData>("blocks/*.json"),
        DataForm.Of<LiquidTypeData>("liquids/*.json"),
        DataForm.Of<ItemTypeData>("items/*.json"),
        DataForm.Of<PickupTypeData>("pickups/*.json"),
        DataForm.Of<SpeedCurveData>("curves/*.json"),
        DataForm.Of<AreaData>("areas/*.json"),
        DataForm.Of<AreaData>("hud/areas/*.json"),
        DataForm.Of<AreaData>("menus/save_map/areas/*.json"),
        DataForm.Of<WeaponStatsData>("samus/weapons/*.json"),
        DataForm.Of<MessageBoxStyleData>("messages/box.json"),
        DataForm.Of<BackdropWaveStepsData>("effects/backdrop_wave_*.json"),
        DataForm.Of<OverlayLookData>("effects/ceres_haze*.json"),
        DataForm.Of<OverlayLookData>("effects/fog.json"),
        DataForm.Of<OverlayLookData>("effects/rain.json"),
        DataForm.Of<OverlayLookData>("effects/spores.json"),
        DataForm.Of<ColourStepsData>("colours/*.json"),
        DataForm.Of<ColourStepsData>("objects/gunship/glow.json"),
        DataForm.Of<ColourStepsData>("cinematics/intro_mother_brain_room_lights.json"),
        DataForm.Of<DoorLitData>("tiles/*/door_lit.json"),
        DataForm.Of<SoundLayersData>("*.layers.json"),
        DataForm.Of<BackdropBandsData>("backdrops/scrolling_sky_bands.json"),
        DataForm.Of<MovingBackdropData>("backdrops/*.json"),

        // The rooms' own, beside their files.
        DataForm.Of<ScrollLayoutsData>("rooms/scroll_layouts.json"),
        DataForm.Of<StatueHallData>("rooms/tourian_statue_hall.json"),
        DataForm.Of<DoorPassageData>("rooms/door_passage.json"),
        DataForm.Of<DripsData>("rooms/*.drips.json"),

        // Samus, the screens and the sounds.
        DataForm.Of<SamusValues>("samus/samus.json"),
        DataForm.Of<SamusColoursData>("samus/colours.json"),
        DataForm.Of<DeathData>("samus/death.json"),
        DataForm.Of<PowerBombValues>("samus/power_bomb.json"),
        DataForm.Of<HudValues>("hud/hud.json"),
        DataForm.Of<HudStylesData>("hud/styles.json"),
        DataForm.Of<WeaponReadoutData>("hud/readout.json"),
        DataForm.Of<VisorMessagesData>("hud/visor_messages.json"),
        DataForm.Of<PauseData>("pause/pause.json"),
        DataForm.Of<NewGameData>("menus/new_game.json"),
        DataForm.Of<TitleData>("menus/title.json"),
        DataForm.Of<OptionsMenuData>("menus/options.json"),
        DataForm.Of<FileSelectData>("menus/file_select.json"),
        DataForm.Of<GameOverData>("menus/game_over.json"),
        DataForm.Of<SaveMapData>("menus/save_map.json"),
        DataForm.Of<AttractDemoData>("menus/demos/*.json"),
        DataForm.Of<FlashbackDemoData>("cinematics/demos/*.json"),
        DataForm.Of<IntroData>("cinematics/intro.json"),
        DataForm.Of<EndingData>("cinematics/ending.json"),
        DataForm.Of<CeresDestructionData>("cinematics/ceres_destruction.json"),
        DataForm.Of<PlacedWordsData>("text/emergency.json"),
        DataForm.Of<TypedWarningData>("text/typed/*_warning.json"),
        DataForm.Of<MusicLoopsData>("audio/music_loops.json"),
        DataForm.Of<MusicSetsData>("audio/music_sets.json"),
        DataForm.Of<MusicSoundEffectsData>("audio/music_sound_effects.json"),
        DataForm.Of<MusicVersionsData>("audio/music_versions.json"),
        DataForm.Of<SoundHearingData>("audio/sound_hearing.json"),
        DataForm.Of<SoundVersionsData>("audio/sound_versions.json"),

        // What bosses, enemies and rooms put out, whose scenes name their files.
        DataForm.Of<CuedProjectileValues>("bosses/torizo_shot.json"),
        DataForm.Of<CuedProjectileValues>("bosses/torizo_eye_beam.json"),
        DataForm.Of<TorizoDroolValues>("bosses/*torizo_drool.json"),
        DataForm.Of<TorizoEggValues>("bosses/torizo_egg.json"),
        DataForm.Of<TorizoOrbValues>("bosses/*torizo_orb.json"),
        DataForm.Of<TorizoSonicBoomValues>("bosses/*torizo_sonic_boom.json"),
        DataForm.Of<TorizoSuperMissileValues>("bosses/torizo_super_missile.json"),
        DataForm.Of<DudShotValues>("bosses/botwoon_segment.json"),
        DataForm.Of<DudShotValues>("enemies/nuclear_waffle_link.json"),
        DataForm.Of<DraygonCannonShotValues>("bosses/draygon_cannon_shot.json"),
        DataForm.Of<DraygonGoopValues>("bosses/draygon_goop.json"),
        DataForm.Of<KraidRockValues>("bosses/kraid_*rock.json"),
        DataForm.Of<MotherBrainBombValues>("bosses/mother_brain_bomb.json"),
        DataForm.Of<MotherBrainCeilingPipeValues>("bosses/mother_brain_ceiling_pipe.json"),
        DataForm.Of<MotherBrainDroolValues>("bosses/mother_brain_charge_particle.json"),
        DataForm.Of<MotherBrainDroolValues>("bosses/mother_brain_*drool.json"),
        DataForm.Of<MotherBrainGlassShardValues>("bosses/mother_brain_glass_shard.json"),
        DataForm.Of<MotherBrainRingValues>("bosses/mother_brain_ring.json"),
        DataForm.Of<MotherBrainTurretBulletValues>("bosses/mother_brain_turret_bullet.json"),
        DataForm.Of<PhantoonFlameValues>("bosses/phantoon_flame.json"),
        DataForm.Of<RidleyFireballValues>("bosses/ridley_fl*.json"),
        DataForm.Of<RidleyFireballValues>("bosses/ridley_fireball.json"),
        DataForm.Of<SporeSpawnSporeValues>("bosses/spore_spawn_spore.json"),
        DataForm.Of<AlcoonFireballValues>("enemies/alcoon_fireball.json"),
        DataForm.Of<EyeDoorSpitValues>("enemies/eye_door_spit.json"),
        DataForm.Of<EyeDoorSweatValues>("enemies/eye_door_sweat.json"),
        DataForm.Of<FallingSparkValues>("enemies/falling_spark.json"),
        DataForm.Of<KagoBugValues>("enemies/kago_bug.json"),
        DataForm.Of<KiHunterAcidValues>("enemies/ki_hunter_acid.json"),
        DataForm.Of<PirateClawValues>("enemies/pirate_claw.json"),
        DataForm.Of<PolypRockValues>("enemies/polyp_rock.json"),
        DataForm.Of<DoorColoursData>("objects/ceres_doors_escaping.json"),
        DataForm.Of<WingLeftoversData>("objects/ceres_getaway_wings.json"),
        DataForm.Of<SamusEatersData>("objects/samus_eater.json"),

        // What only mods give: control schemes, ways to play and pages of their own, which are code, and the randomizer.
        DataForm.Of<ControlSchemeData>("controls/*.json"),
        DataForm.Of<ScriptedScreenData>("modes/*.json"),
        DataForm.Of<ScriptedScreenData>("pages/*.json"),
        DataForm.Of<RandomizerSettings>(RandomizerSettings.File),
        DataForm.Of<Randomizer.Logic>(RandomizerSettings.LogicFile),
        DataForm.Of<EscapeTimes>(RandomizerSettings.EscapeFile),
        DataForm.Of<MapPool>(RandomizerSettings.MapsFile),
    ];
}
