using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Engine.World.Objects;
using Game.Randomizer;

namespace Game.Data;

/// <summary>
/// What the game's data files are written as, by their paths (<see cref="DataForm"/>): all but those of the kinds that lie
/// wherever something names them (<see cref="DataForm.ReadByWhatItHolds"/>), a definition that names a scene among them. A
/// file that is read as a kind of its own anywhere in the game has its line here, so that a mod's is read through before it
/// is played with.
/// </summary>
public static class DataForms
{
    /// <summary>Every form, the more particular paths before those that would take them too.</summary>
    public static IReadOnlyList<DataForm> All { get; } =
    [
        // The kinds the engine reads.
        DataForm.Of<BlockTypeData>("blocks/*.json", static (content, path) => BlockType.Read(content, path)),
        DataForm.Of<LiquidTypeData>("liquids/*.json", static (content, path) => LiquidType.Read(content, path)),
        OrTimeline<ItemTypeData>("items/*.json", static (content, path) => ItemType.Read(content, path)),
        OrTimeline<PickupTypeData>("pickups/*.json", static (content, path) => PickupType.Read(content, path)),
        DataForm.Of<SpeedCurveData>("curves/*.json", static (content, path) => SpeedCurve.Read(content, path)),
        DataForm.Of<AreaData>("areas/*.json", static (content, path) => Area.Read(content, path)),
        DataForm.Of<AreaData>("hud/areas/*.json", static (content, path) => Area.Read(content, path)),
        DataForm.Of<AreaData>("menus/save_map/areas/*.json", static (content, path) => Area.Read(content, path)),
        DataForm.Of<WeaponStatsData>("samus/weapons/*.json", static (content, path) => WeaponStats.Read(content, path)),
        DataForm.Of<MessageBoxStyleData>("messages/box.json", static (content, path) => MessageBoxStyle.Read(content, path)),
        DataForm.Of<BackdropWaveStepsData>("effects/backdrop_wave_*.json", static (content, path) => BackdropWaveSteps.Read(content, path)),
        DataForm.Of<OverlayLookData>("effects/ceres_haze*.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of<OverlayLookData>("effects/fog.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of<OverlayLookData>("effects/rain.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of<OverlayLookData>("effects/spores.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of<ColourStepsData>("colours/*.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of<ColourStepsData>("objects/gunship/glow.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of<ColourStepsData>("cinematics/intro_mother_brain_room_lights.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of<DoorLitData>("tiles/*/door_lit.json", static () => new DoorLitData().Deserialize),
        DataForm.Of<SoundLayersData>("*.layers.json", static () => new SoundLayersData().Deserialize),
        DataForm.Of<BackdropBandsData>("backdrops/scrolling_sky_bands.json", static () => new BackdropBandsData().Deserialize),
        DataForm.Of<MovingBackdropData>("backdrops/*.json", static () => new MovingBackdropData().Deserialize),

        // The rooms' own, beside their files.
        DataForm.Of<ScrollLayoutsData>("rooms/scroll_layouts.json", static () => new ScrollLayoutsData().Deserialize),
        DataForm.Of<StatueHallData>("rooms/tourian_statue_hall.json", static () => new StatueHallData().Deserialize),
        DataForm.Of<DoorPassageData>("rooms/door_passage.json", static () => new DoorPassageData().Deserialize),
        DataForm.Of<DripsData>("rooms/*.drips.json", static () => new DripsData().Deserialize),

        // Samus, the screens and the sounds.
        DataForm.Of<SamusValues>("samus/samus.json", static () => new SamusValues().Deserialize),
        DataForm.Of<SamusColoursData>("samus/colours.json", static (content, path) => SamusColours.Read(content, path)),
        DataForm.Of<DeathData>("samus/death.json", static () => new DeathData().Deserialize),
        DataForm.Of<PowerBombValues>("samus/power_bomb.json", static () => new PowerBombValues().Deserialize),
        DataForm.Of<HudValues>("hud/hud.json", static () => new HudValues().Deserialize),
        DataForm.Of<PauseData>("pause/pause.json", static () => new PauseData().Deserialize),
        DataForm.Of<NewGameData>("menus/new_game.json", static () => new NewGameData().Deserialize),
        DataForm.Of<TitleData>("menus/title.json", static () => new TitleData().Deserialize),
        DataForm.Of<OptionsMenuData>("menus/options.json", static () => new OptionsMenuData().Deserialize),
        DataForm.Of<FileSelectData>("menus/file_select.json", static () => new FileSelectData().Deserialize),
        DataForm.Of<GameOverData>("menus/game_over.json", static () => new GameOverData().Deserialize),
        DataForm.Of<SaveMapData>("menus/save_map.json", static () => new SaveMapData().Deserialize),
        DataForm.Of<AttractDemoData>("menus/demos/*.json", static () => new AttractDemoData().Deserialize),
        DataForm.Of<FlashbackDemoData>("cinematics/demos/*.json", static () => new FlashbackDemoData().Deserialize),
        DataForm.Of<IntroData>("cinematics/intro.json", static () => new IntroData().Deserialize),
        DataForm.Of<EndingData>("cinematics/ending.json", static () => new EndingData().Deserialize),
        DataForm.Of<CeresDestructionData>("cinematics/ceres_destruction.json", static () => new CeresDestructionData().Deserialize),
        DataForm.Of<PlacedWordsData>("text/emergency.json", static () => new PlacedWordsData().Deserialize),
        DataForm.Of<TypedWarningData>("text/typed/*_warning.json", static () => new TypedWarningData().Deserialize),
        DataForm.Of<MusicLoopsData>("audio/music_loops.json", static () => new MusicLoopsData().Deserialize),
        DataForm.Of<MusicSetsData>("audio/music_sets.json", static () => new MusicSetsData().Deserialize),
        DataForm.Of<MusicSoundEffectsData>("audio/music_sound_effects.json", static () => new MusicSoundEffectsData().Deserialize),
        DataForm.Of<MusicVersionsData>("audio/music_versions.json", static () => new MusicVersionsData().Deserialize),
        DataForm.Of<SoundHearingData>("audio/sound_hearing.json", static () => new SoundHearingData().Deserialize),
        DataForm.Of<SoundVersionsData>("audio/sound_versions.json", static () => new SoundVersionsData().Deserialize),

        // What bosses, enemies and rooms put out, whose scenes name their files.
        DataForm.Of<CuedProjectileValues>("bosses/torizo_shot.json", static () => new CuedProjectileValues().Deserialize),
        DataForm.Of<CuedProjectileValues>("bosses/torizo_eye_beam.json", static () => new CuedProjectileValues().Deserialize),
        DataForm.Of<TorizoDroolValues>("bosses/*torizo_drool.json", static () => new TorizoDroolValues().Deserialize),
        DataForm.Of<TorizoEggValues>("bosses/torizo_egg.json", static () => new TorizoEggValues().Deserialize),
        DataForm.Of<TorizoOrbValues>("bosses/*torizo_orb.json", static () => new TorizoOrbValues().Deserialize),
        DataForm.Of<TorizoSonicBoomValues>("bosses/*torizo_sonic_boom.json", static () => new TorizoSonicBoomValues().Deserialize),
        DataForm.Of<TorizoSuperMissileValues>("bosses/torizo_super_missile.json", static () => new TorizoSuperMissileValues().Deserialize),
        DataForm.Of<DudShotValues>("bosses/botwoon_segment.json", static () => new DudShotValues().Deserialize),
        DataForm.Of<DudShotValues>("enemies/nuclear_waffle_link.json", static () => new DudShotValues().Deserialize),
        DataForm.Of<DraygonCannonShotValues>("bosses/draygon_cannon_shot.json", static () => new DraygonCannonShotValues().Deserialize),
        DataForm.Of<DraygonGoopValues>("bosses/draygon_goop.json", static () => new DraygonGoopValues().Deserialize),
        DataForm.Of<KraidRockValues>("bosses/kraid_*rock.json", static () => new KraidRockValues().Deserialize),
        DataForm.Of<MotherBrainBombValues>("bosses/mother_brain_bomb.json", static () => new MotherBrainBombValues().Deserialize),
        DataForm.Of<MotherBrainCeilingPipeValues>("bosses/mother_brain_ceiling_pipe.json", static () => new MotherBrainCeilingPipeValues().Deserialize),
        DataForm.Of<MotherBrainDroolValues>("bosses/mother_brain_charge_particle.json", static () => new MotherBrainDroolValues().Deserialize),
        DataForm.Of<MotherBrainDroolValues>("bosses/mother_brain_*drool.json", static () => new MotherBrainDroolValues().Deserialize),
        DataForm.Of<MotherBrainGlassShardValues>("bosses/mother_brain_glass_shard.json", static () => new MotherBrainGlassShardValues().Deserialize),
        DataForm.Of<MotherBrainRingValues>("bosses/mother_brain_ring.json", static () => new MotherBrainRingValues().Deserialize),
        DataForm.Of<MotherBrainTurretBulletValues>("bosses/mother_brain_turret_bullet.json", static () => new MotherBrainTurretBulletValues().Deserialize),
        DataForm.Of<PhantoonFlameValues>("bosses/phantoon_flame.json", static () => new PhantoonFlameValues().Deserialize),
        DataForm.Of<RidleyFireballValues>("bosses/ridley_fl*.json", static () => new RidleyFireballValues().Deserialize),
        DataForm.Of<RidleyFireballValues>("bosses/ridley_fireball.json", static () => new RidleyFireballValues().Deserialize),
        DataForm.Of<SporeSpawnSporeValues>("bosses/spore_spawn_spore.json", static () => new SporeSpawnSporeValues().Deserialize),
        DataForm.Of<AlcoonFireballValues>("enemies/alcoon_fireball.json", static () => new AlcoonFireballValues().Deserialize),
        DataForm.Of<EyeDoorSpitValues>("enemies/eye_door_spit.json", static () => new EyeDoorSpitValues().Deserialize),
        DataForm.Of<EyeDoorSweatValues>("enemies/eye_door_sweat.json", static () => new EyeDoorSweatValues().Deserialize),
        DataForm.Of<FallingSparkValues>("enemies/falling_spark.json", static () => new FallingSparkValues().Deserialize),
        DataForm.Of<KagoBugValues>("enemies/kago_bug.json", static () => new KagoBugValues().Deserialize),
        DataForm.Of<KiHunterAcidValues>("enemies/ki_hunter_acid.json", static () => new KiHunterAcidValues().Deserialize),
        DataForm.Of<PirateClawValues>("enemies/pirate_claw.json", static () => new PirateClawValues().Deserialize),
        DataForm.Of<PolypRockValues>("enemies/polyp_rock.json", static () => new PolypRockValues().Deserialize),
        DataForm.Of<DoorColoursData>("objects/ceres_doors_escaping.json", static () => new DoorColoursData().Deserialize),
        DataForm.Of<WingLeftoversData>("objects/ceres_getaway_wings.json", static () => new WingLeftoversData().Deserialize),
        DataForm.Of<SamusEatersData>("objects/samus_eater.json", static () => new SamusEatersData().Deserialize),

        // What only mods give: control schemes, ways to play and pages of their own, which are code, and the randomizer.
        DataForm.Of<ControlSchemeData>("controls/*.json", static (content, path) => Schemes.ScriptedScheme.ReadFile(content, path)),
        DataForm.Of<ScriptedScreenData>("modes/*.json", static (content, path) => Menus.ScriptedScreen.Read(content, path)),
        DataForm.Of<ScriptedScreenData>("pages/*.json", static (content, path) => Menus.ScriptedScreen.Read(content, path)),
        DataForm.Of<RandomizerSettings>(RandomizerSettings.File, static (content, _) => RandomizerFiles.Settings(content)),
        DataForm.Of<Randomizer.Logic>(RandomizerSettings.LogicFile, static (content, _) => RandomizerFiles.Logic(content)),
        DataForm.Of<EscapeTimes>(RandomizerSettings.EscapeFile, static (content, _) => RandomizerFiles.Escape(content)),
        DataForm.Of<MapPool>(RandomizerSettings.MapsFile, static (content, _) => RandomizerFiles.Maps(content)),
    ];

    /// <summary>The files at <paramref name="paths"/>, which <paramref name="read"/> reads, but for the timelines of what they are that lie among them: one has steps.</summary>
    /// <typeparam name="T">What they are written as, but for the timelines.</typeparam>
    private static DataForm OrTimeline<T>(string paths, Action<ContentLibrary, string> read) => DataForm.Of<T>(paths, (content, path) =>
    {
        bool steps = false;
        content.ReadData(path, text => steps = (Rebirth.Json.JsonValue.Parse(text) as Rebirth.Json.JsonObject)?["steps"] is not null);
        if (steps)
            FrameTimeline.Read(content, path);
        else
            read(content, path);
    });
}
