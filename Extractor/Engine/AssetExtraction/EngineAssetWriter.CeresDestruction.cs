using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Frontend.CeresCinematics;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Ceres blowing up, and the gunship's flight down to Zebes.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the destruction of Ceres: its data file and everything it names.</summary>
    private void WriteCeresDestruction()
    {
        const string folder = "cinematics/ceres_destruction";
        IntroCinematicArtwork artwork = IntroCinematic();
        var timelines = new Dictionary<string, TimelineData>(StringComparer.Ordinal);
        var places = new Dictionary<string, PlaceData>(StringComparer.Ordinal);

        // What drifts by the station.
        foreach (CeresDestructionActorRole role in CeresDestructionActorDefinitions.DestructionSpawnOrder)
        {
            string name = Named(role);
            CeresDestructionActorDefinition seen = CeresDestructionActors.InitialActor(role);
            timelines[name] = CeresTimeline(seen.Animation, seen.Colouring, SpriteSheetId.CeresDestructionSprites, $"{folder}/{name}");
            places[name] = Place(artwork.CeresDestruction.DestructionActors[role].X, artwork.CeresDestruction.DestructionActors[role].Y);
        }

        // The blasts that break out over it.
        (string Name, CeresAnimation Animation)[] blasts =
        [
            ("small_explosion", CeresExplosionDefinitions.InitialActor.Animation),
            ("repeating_small_explosion", CeresExplosionDefinitions.RepeatingActor.Animation),
            ("large_explosion", CeresExplosionDefinitions.FinalWaveActor.Animation),
            ("station_blast", CeresExplosionDefinitions.StationBlastActor.Animation),
        ];
        foreach ((string name, CeresAnimation animation) in blasts)
            timelines[name] = CeresTimeline(animation, CeresSpriteColouring.Explosions, SpriteSheetId.CeresDestructionSprites, $"{folder}/{name}");

        // Zebes, its stars and its name.
        (string Name, ZebesRevealActorRole Role)[] revealed =
        [
            ("planet", ZebesRevealActorRole.Planet), ("stars_upper_left", ZebesRevealActorRole.StarsUpperLeft),
            ("stars_upper_right", ZebesRevealActorRole.StarsUpperRight), ("stars_lower_left", ZebesRevealActorRole.StarsLowerLeft),
            ("stars_lower_right", ZebesRevealActorRole.StarsLowerRight), ("title", ZebesRevealActorRole.Title),
            ("second_title", ZebesRevealActorRole.JapaneseSubtitle),
        ];
        // Zebes's name, and its name in Japanese, are white letters in a grey outline, a letter a cell: the outline is
        // the picture, and the letters are written over it (#4829), each name in a lettering of its own.
        var titleWords = new Dictionary<string, List<PlacedWordsData>>(StringComparer.Ordinal)
        {
            ["title"] = [], ["second_title"] = [],
        };
        var titleText = new Dictionary<string, WordArt>(StringComparer.Ordinal)
        {
            ["title"] = new(0, 0, 12, 2, "PLANET ZEBES", LetterInk.AllButDarkest, "ceres_destruction_planet_zebes", "ceres_title", Cells: true, ClearUnder: true),
            ["second_title"] = new(0, 0, 6, 2, "\u60D1\u661F\u30BC\u30FC\u30D9\u30B9", LetterInk.AllButDarkest,
                "ceres_destruction_planet_zebes_japanese", "ceres_title_japanese", Cells: true, ClearUnder: true),
        };
        foreach ((string name, ZebesRevealActorRole role) in revealed)
        {
            CeresDestructionActorDefinition seen = CeresDestructionActors.ZebesActor(role);
            timelines[name] = CeresTimeline(seen.Animation, seen.Colouring, SpriteSheetId.ZebesRevealSprites, $"{folder}/{name}", static cue => cue switch
            {
                CeresCue.FadeInZebesTitle => "fade_in",
                CeresCue.SpawnJapaneseTitleIfNeeded => "second_title",
                CeresCue.FadeOutZebesTitle => "fade_out",
                CeresCue.StartFlyingToZebes => "fly",
                _ => throw new InvalidDataException($"The name of Zebes raises {cue}, which this does not know."),
            }, titleText.TryGetValue(name, out WordArt? spelt) ? [spelt] : null, titleWords.GetValueOrDefault(name));
            places[name] = Place(artwork.CeresDestruction.RevealActors[role].X, artwork.CeresDestruction.RevealActors[role].Y);
        }

        // The great blast that takes the station is a power bomb's: what is seen of it on each update from the one
        // after it goes off, the oval it shows and the colour it adds inside it, until its glow has faded. On the
        // update it goes off it shows nothing.
        var blast = new SuperMetroid.Core.Samus.Projectiles.PowerBombBlastTimeline();
        var glowColours = _cartridge.Maps.Game.PowerBombGlowColors;
        var blastOvals = new List<int>();
        var blastGlows = new List<int>();
        blast.Start();
        blast.StepFrame(glowColours);
        while (blast.IsRunning)
        {
            blastOvals.Add(blast.ShownRadius);
            blastGlows.Add((blast.GlowColor.Red << 16) | (blast.GlowColor.Green << 8) | blast.GlowColor.Blue);
            if (blastOvals.Count > 4096)
                throw new InvalidDataException("The old station blast does not end.");
            blast.StepFrame(glowColours);
        }

        string Whole(SpriteSheetId sheet, string frame, string name) => _sheets.WriteSprite(_tree, sheet, frame, $"{folder}/{name}.png");

        // A floor's colours are changed where it is drawn, so its map of regions is written with it.
        string Floor(CeresFloorShot shot, string name) =>
            _sheets.WriteSpriteWithRegions(_tree, SpriteSheetId.CeresFloor, CeresFloors.FrameName(shot), $"{folder}/{name}.png");
        // The stars beyond the standard screen's sides on a wide display while the station is seen (#4435): those
        // seen from behind the gunship on its way there, in the same colours as the vortex's own stars, and stars alone.
        CeresFlightActorDefinition starsBeyond = CeresFlightActors.RearViewActor(CeresRearViewActorRole.RearStars);
        string spaceBeyond = OnlyPicture(CeresTimeline(starsBeyond.Animation, starsBeyond.Colouring, SpriteSheetId.CeresFlightSprites, $"{folder}/space_beyond"));
        string zebes = Whole(SpriteSheetId.CeresCinematicPictures, CeresCinematicPictures.ZebesPlanet, "zebes");
        _tree.WriteData("cinematics/ceres_destruction.json", new CeresDestructionData
        {
            Backdrop = Colour(artwork.CeresFlight.Backdrop),
            SpaceBeyond = spaceBeyond,
            StationFloor = Floor(CeresFloorShot.Station, "station_floor"),
            ExplosionFloor = Floor(CeresFloorShot.Explosion, "explosion_floor"),
            ApproachFloor = Floor(CeresFloorShot.ZebesApproach, "approach_floor"),
            // The station's lights blink on the turning floor until the planet is set up, and the gunship's engine
            // flickers on the approach's floor from then: the old game's two changes of colours, step for step.
            NavigationLights = ColourSteps(CeresDestructionSceneDefinitions.NavigationLights, shade => ShadeChange(
                shade, SpriteFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
                {
                    [$"{folder}/station_floor.png"] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                    [$"{folder}/explosion_floor.png"] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                })),
            EngineFlicker = ColourSteps(CeresDestructionSceneDefinitions.GunshipEngineFlicker, shade => ShadeChange(
                shade, SpriteFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
                {
                    [$"{folder}/approach_floor.png"] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                })),
            Zebes = zebes,
            // The stars beside the planet, which alone are shown again beyond the standard screen's sides (#4551).
            ZebesStarsWidth = StarsBesidePlanet(zebes),
            BlastSound = EngineNames.Sound(SamusSound.PowerBombExplosion),
            BlastOvals = blastOvals,
            BlastGlows = blastGlows,
            BlastHeightParts = SuperMetroid.Core.Samus.Abilities.PowerBombExplosionDefinitions.OvalHeightParts,
            BlastWidthParts = SuperMetroid.Core.Samus.Abilities.PowerBombExplosionDefinitions.OvalWidthParts,
            SecondTitleLanguages = [CartridgeLanguages[1]],
            TitleWords = titleWords["title"],
            SecondTitleWords = titleWords["second_title"],
            Places = places,
            Timelines = timelines,
        }.Serialize());
    }
}
