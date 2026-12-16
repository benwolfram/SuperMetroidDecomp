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
        new("blocks/*.json", static (content, path) => BlockType.Read(content, path)),
        new("liquids/*.json", static (content, path) => LiquidType.Read(content, path)),
        OrTimeline("items/*.json", static (content, path) => ItemType.Read(content, path)),
        OrTimeline("pickups/*.json", static (content, path) => PickupType.Read(content, path)),
        new("curves/*.json", static (content, path) => SpeedCurve.Read(content, path)),
        new("areas/*.json", static (content, path) => Area.Read(content, path)),
        new("hud/areas/*.json", static (content, path) => Area.Read(content, path)),
        new("menus/save_map/areas/*.json", static (content, path) => Area.Read(content, path)),
        new("samus/weapons/*.json", static (content, path) => WeaponStats.Read(content, path)),
        new("messages/box.json", static (content, path) => MessageBoxStyle.Read(content, path)),
        new("effects/backdrop_wave_*.json", static (content, path) => BackdropWaveSteps.Read(content, path)),
        DataForm.Of("effects/ceres_haze*.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of("effects/fog.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of("effects/rain.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of("effects/spores.json", static () => new OverlayLookData().Deserialize),
        DataForm.Of("colours/*.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of("objects/gunship/glow.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of("cinematics/intro_mother_brain_room_lights.json", static () => new ColourStepsData().Deserialize),
        DataForm.Of("tiles/*/door_lit.json", static () => new DoorLitData().Deserialize),
        DataForm.Of("*.layers.json", static () => new SoundLayersData().Deserialize),
        DataForm.Of("backdrops/scrolling_sky_bands.json", static () => new BackdropBandsData().Deserialize),
        DataForm.Of("backdrops/*.json", static () => new MovingBackdropData().Deserialize),

        // The rooms' own, beside their files.
        DataForm.Of("rooms/scroll_layouts.json", static () => new ScrollLayoutsData().Deserialize),
        DataForm.Of("rooms/tourian_statue_hall.json", static () => new StatueHallData().Deserialize),
        DataForm.Of("rooms/*.drips.json", static () => new DripsData().Deserialize),

        // Samus, the screens and the sounds.
        DataForm.Of("samus/samus.json", static () => new SamusValues().Deserialize),
        new("samus/colours.json", static (content, path) => SamusColours.Read(content, path)),
        DataForm.Of("samus/death.json", static () => new DeathData().Deserialize),
        DataForm.Of("samus/power_bomb.json", static () => new PowerBombValues().Deserialize),
        DataForm.Of("hud/hud.json", static () => new HudValues().Deserialize),
        DataForm.Of("pause/pause.json", static () => new PauseData().Deserialize),
        DataForm.Of("menus/title.json", static () => new TitleData().Deserialize),
        DataForm.Of("menus/options.json", static () => new OptionsMenuData().Deserialize),
        DataForm.Of("menus/file_select.json", static () => new FileSelectData().Deserialize),
        DataForm.Of("menus/game_over.json", static () => new GameOverData().Deserialize),
        DataForm.Of("menus/save_map.json", static () => new SaveMapData().Deserialize),
        DataForm.Of("menus/demos/*.json", static () => new AttractDemoData().Deserialize),
        DataForm.Of("cinematics/demos/*.json", static () => new FlashbackDemoData().Deserialize),
        DataForm.Of("cinematics/intro.json", static () => new IntroData().Deserialize),
        DataForm.Of("cinematics/ending.json", static () => new EndingData().Deserialize),
        DataForm.Of("cinematics/ceres_destruction.json", static () => new CeresDestructionData().Deserialize),
        DataForm.Of("text/emergency.json", static () => new PlacedWordsData().Deserialize),
        DataForm.Of("text/typed/*_warning.json", static () => new TypedWarningData().Deserialize),
        DataForm.Of("audio/music_loops.json", static () => new MusicLoopsData().Deserialize),
        DataForm.Of("audio/music_sets.json", static () => new MusicSetsData().Deserialize),
        DataForm.Of("audio/music_sound_effects.json", static () => new MusicSoundEffectsData().Deserialize),
        DataForm.Of("audio/music_versions.json", static () => new MusicVersionsData().Deserialize),
        DataForm.Of("audio/sound_hearing.json", static () => new SoundHearingData().Deserialize),
        DataForm.Of("audio/sound_versions.json", static () => new SoundVersionsData().Deserialize),

        // What bosses, enemies and rooms put out, whose scenes name their files.
        DataForm.Of("bosses/torizo_shot.json", static () => new CuedProjectileValues().Deserialize),
        DataForm.Of("bosses/torizo_eye_beam.json", static () => new CuedProjectileValues().Deserialize),
        DataForm.Of("bosses/*torizo_drool.json", static () => new TorizoDroolValues().Deserialize),
        DataForm.Of("bosses/torizo_egg.json", static () => new TorizoEggValues().Deserialize),
        DataForm.Of("bosses/*torizo_orb.json", static () => new TorizoOrbValues().Deserialize),
        DataForm.Of("bosses/*torizo_sonic_boom.json", static () => new TorizoSonicBoomValues().Deserialize),
        DataForm.Of("bosses/torizo_super_missile.json", static () => new TorizoSuperMissileValues().Deserialize),
        DataForm.Of("bosses/botwoon_segment.json", static () => new DudShotValues().Deserialize),
        DataForm.Of("enemies/nuclear_waffle_link.json", static () => new DudShotValues().Deserialize),
        DataForm.Of("bosses/draygon_cannon_shot.json", static () => new DraygonCannonShotValues().Deserialize),
        DataForm.Of("bosses/draygon_goop.json", static () => new DraygonGoopValues().Deserialize),
        DataForm.Of("bosses/kraid_*rock.json", static () => new KraidRockValues().Deserialize),
        DataForm.Of("bosses/mother_brain_bomb.json", static () => new MotherBrainBombValues().Deserialize),
        DataForm.Of("bosses/mother_brain_ceiling_pipe.json", static () => new MotherBrainCeilingPipeValues().Deserialize),
        DataForm.Of("bosses/mother_brain_charge_particle.json", static () => new MotherBrainDroolValues().Deserialize),
        DataForm.Of("bosses/mother_brain_*drool.json", static () => new MotherBrainDroolValues().Deserialize),
        DataForm.Of("bosses/mother_brain_glass_shard.json", static () => new MotherBrainGlassShardValues().Deserialize),
        DataForm.Of("bosses/mother_brain_ring.json", static () => new MotherBrainRingValues().Deserialize),
        DataForm.Of("bosses/mother_brain_turret_bullet.json", static () => new MotherBrainTurretBulletValues().Deserialize),
        DataForm.Of("bosses/phantoon_flame.json", static () => new PhantoonFlameValues().Deserialize),
        DataForm.Of("bosses/ridley_fl*.json", static () => new RidleyFireballValues().Deserialize),
        DataForm.Of("bosses/ridley_fireball.json", static () => new RidleyFireballValues().Deserialize),
        DataForm.Of("bosses/spore_spawn_spore.json", static () => new SporeSpawnSporeValues().Deserialize),
        DataForm.Of("enemies/alcoon_fireball.json", static () => new AlcoonFireballValues().Deserialize),
        DataForm.Of("enemies/eye_door_spit.json", static () => new EyeDoorSpitValues().Deserialize),
        DataForm.Of("enemies/eye_door_sweat.json", static () => new EyeDoorSweatValues().Deserialize),
        DataForm.Of("enemies/falling_spark.json", static () => new FallingSparkValues().Deserialize),
        DataForm.Of("enemies/kago_bug.json", static () => new KagoBugValues().Deserialize),
        DataForm.Of("enemies/ki_hunter_acid.json", static () => new KiHunterAcidValues().Deserialize),
        DataForm.Of("enemies/pirate_claw.json", static () => new PirateClawValues().Deserialize),
        DataForm.Of("enemies/polyp_rock.json", static () => new PolypRockValues().Deserialize),
        DataForm.Of("objects/ceres_doors_escaping.json", static () => new DoorColoursData().Deserialize),
        DataForm.Of("objects/ceres_getaway_wings.json", static () => new WingLeftoversData().Deserialize),
        DataForm.Of("objects/samus_eater.json", static () => new SamusEatersData().Deserialize),

        // What only mods give: ways to play and pages of their own, which are code, and the randomizer.
        new("modes/*.json", static (content, path) => Menus.ScriptedScreen.Read(content, path)),
        new("pages/*.json", static (content, path) => Menus.ScriptedScreen.Read(content, path)),
        new(RandomizerSettings.File, static (content, _) => RandomizerFiles.Settings(content)),
        new(RandomizerSettings.LogicFile, static (content, _) => RandomizerFiles.Logic(content)),
        new(RandomizerSettings.EscapeFile, static (content, _) => RandomizerFiles.Escape(content)),
        new(RandomizerSettings.MapsFile, static (content, _) => RandomizerFiles.Maps(content)),
    ];

    /// <summary>The files at <paramref name="paths"/>, which <paramref name="read"/> reads, but for the timelines of what they are that lie among them: one has steps.</summary>
    private static DataForm OrTimeline(string paths, Action<ContentLibrary, string> read) => new(paths, (content, path) =>
    {
        bool steps = false;
        content.ReadData(path, text => steps = (Rebirth.Json.JsonValue.Parse(text) as Rebirth.Json.JsonObject)?["steps"] is not null);
        if (steps)
            FrameTimeline.Read(content, path);
        else
            read(content, path);
    });
}
