using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;
using G = SuperMetroid.Core.Samus.Colours.SamusGlowSegment;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus's colours: every colouring the old game gives her as a change of the colours of her one set of pictures, and
/// every glow as the colourings it shows in turn with the updates each shows for.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "starting": "suit_starting_0",
///   "suits": { "power": "suit_power_0", "varia": "suit_varia_0", "gravity": "suit_gravity_0" },
///   "hurt": "hurt_hurt_0",
///   "drain_flash": { "power": "speed_booster_power_3" },
///   "glows": { "stored_shine_power": { "steps": [ { "shade": "stored_shine_power_0", "updates": 1 } ], "loops_from": 0 } },
///   "shades": { "suit_power_0": { "samus/body": { "5a5a00": "734200" }, "samus/death": { "5a5a00": "734200" } } },
///   "cartridge": {
///     "shades": { "suit_varia_0": { "65": { "colour": "732100", "address": "9b9522" } } },
///     "pictured": { "samus/body/crystal_flash_left_pose_glow_0.png": [ "crystal_flash_body_0", "crystal_flash_bubble_0" ] },
///     "unpictured": "suit_power_0",
///     "frames": { "samus/body/standing_right_pose_main_0.png": [ [ 1, 0 ] ] }
///   }
/// }
/// </code>
/// A shade is named for the old colouring and its step. It lists, for the pictures of each place, the colours it
/// changes as <see cref="ShadeChange"/> writes them. A glow that "loops_from" a step goes back to it after its last,
/// and one that does not ends after its last.
/// <para>
/// "cartridge" is what the game needs to colour a sprite sheet made for the cartridge, which rewrites Samus's palettes in
/// it, as the cartridge so rewritten would show it (#4757). Its "shades" give every shade's colours as the cartridge
/// holds them: by the ink of her sheets it colours (sixteen to a palette row, her suit's row starting at 64), the colour,
/// and where the colour is read as it is from one of her palettes, the address of its word there. Its "pictured" names
/// the body pictures stored already coloured, each with the shades whose colours it shows, and its "unpictured" the
/// shade every other body picture is stored in the colours of. Its "frames" give, for every body picture, each pose and animation frame of the cartridge's that
/// draws it, by the cartridge's numbers: such a sheet names its images by those.
/// </para>
/// </remarks>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder her body's pictures are written under.</summary>
    private const string SamusBodyPlace = "samus/body";

    /// <summary>The folder the pictures of her suit breaking up are written under.</summary>
    private const string SamusDeathPlace = "samus/death";

    /// <summary>Writes her colours.</summary>
    /// <exception cref="InvalidDataException">A glow has a beat that shows no colouring.</exception>
    private void WriteSamusColours()
    {
        string deathSheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusDeath];
        string grappleSheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.Grapple];
        var shades = new Dictionary<string, ColourChangeData>(StringComparer.Ordinal);
        // The colouring each written shade is, by the name it is written under.
        var shadeNamed = new Dictionary<string, PictureShade>(StringComparer.Ordinal);

        // The name a colouring is written under; it is written the first time it is named. One laid over her beams'
        // colours (a crystal flash's) keeps the colours it sets as they are pictured: left out, her beams' colours
        // would show through it, black where the flash's bubble lies.
        string Shade(PictureShade shade, bool laidOver = false)
        {
            string name = $"{EngineSheets.FileName(shade.Effect)}_{shade.Step}";
            if (shades.ContainsKey(name))
                return name;
            var places = new Dictionary<string, IReadOnlyList<string>> { [SamusBodyPlace] = [SamusBodySheet] };
            if (_sheets.HasShade(SpriteFamily, deathSheet, shade.Key))
                places[SamusDeathPlace] = [deathSheet];

            // The grapple beam's own pictures are hers too, and take her colourings where their sheet has them.
            if (_sheets.HasShade(SpriteFamily, grappleSheet, shade.Key))
                places[SamusGrapplePlace] = [grappleSheet];

            // Her shots' pictures are hers too, and take her colourings where the sheet they were cut from has them.
            foreach (SuperMetroid.Core.Progression.SamusBeamCombination shotBeams in Enum.GetValues<SuperMetroid.Core.Progression.SamusBeamCombination>())
            {
                string shotSheet = SpriteSheetDefinitions.FileNames[ProjectileSheetFrames.For(shotBeams)];
                if (_sheets.HasShade(SpriteFamily, shotSheet, shade.Key))
                    places[$"samus/shots/{BeamsName(shotBeams)}/pictures"] = [shotSheet];
            }
            shades[name] = ShadeChange(shade.Key, SpriteFamily, places, keepsUnchanged: laidOver);
            shadeNamed.Add(name, shade);
            return name;
        }

        string SuitName(SamusSuit suit) => SamusSuits.Single(named => named.Suit == suit).Name;
        var glows = new SortedDictionary<string, SamusGlowData>(StringComparer.Ordinal);
        foreach ((G glow, Animation<G> animation) in SamusGlowAnimationDefinitions.Animations)
        {
            (List<IAnimationBeat<PictureShade, NoAnimationCue>> lead, List<IAnimationBeat<PictureShade, NoAnimationCue>>? cycle) =
                EngineTimelines.Played(SamusGlowAnimationDefinitions.Segments, animation);
            var steps = new List<SamusGlowStepData>();
            bool laidOver = glow.Glow is SamusGlow.CrystalFlashBody or SamusGlow.CrystalFlashBubble;
            foreach (IAnimationBeat<PictureShade, NoAnimationCue> beat in lead.Concat(cycle ?? []))
            {
                if (beat is not AnimationBeat<PictureShade, NoAnimationCue>.Frame shown)
                    throw new InvalidDataException($"Samus's glow {glow} has a beat this does not know: {beat.GetType().Name}.");
                steps.Add(new SamusGlowStepData { Shade = Shade(shown.Shown, laidOver), Updates = shown.Duration });
            }

            var written = new SamusGlowData { Steps = steps };
            if (cycle is not null)
                written.LoopsFrom = lead.Count;
            // The Speed Booster's glow reads its table at the place the Screw Attack's leaves, past its end too, each
            // held as long as its own colourings are: the cartridge's one timer ($91:DA7B).
            if (glow.Glow is SamusGlow.SpeedBoosterRising && glow.Suit is { } pastSuit)
            {
                written.PastEnd = [.. Enumerable.Range(0, SamusShadeDefinitions.FullBodyCycles.SpeedBoosterPastEndShades).Select(step =>
                    new SamusGlowStepData { Shade = Shade(SamusShades.SpeedBoosterPastEnd(pastSuit, step)), Updates = steps[^1].Updates })];
            }
            glows.Add(EngineSheets.FileName(glow.Glow.ToString()) + (glow.Suit is { } suit ? "_" + SuitName(suit) : ""), written);
        }

        // Her suit coming to its colours as she appears where a saved game is taken up, in each suit: one of the old
        // game's colour effects, whose frames are colourings of her own pictures. It plays once through.
        foreach ((SamusSuit suit, SuperMetroid.Core.Fx.ColourEffects.ColourEffectId effect) in new[]
        {
            (SamusSuit.Power, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.PowerSuitGlow),
            (SamusSuit.Varia, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.VariaSuitGlow),
            (SamusSuit.Gravity, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.GravitySuitGlow),
        })
        {
            var steps = new List<SamusGlowStepData>();
            foreach ((PictureShade shade, int updates) in ColourFramesPlayedOnce(effect))
                steps.Add(new SamusGlowStepData { Shade = Shade(shade), Updates = updates });
            glows.Add("loading_" + SuitName(suit), new SamusGlowData { Steps = steps });
        }

        var suits = new Dictionary<string, string>(StringComparer.Ordinal);
        var drainFlash = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string name, SamusSuit suit) in SamusSuits)
        {
            suits[name] = Shade(SamusShades.Suit(suit));
            drainFlash[name] = Shade(SamusShades.FullBodyCycle(SamusFullBodyCycleShades.SpeedBoostShade(suit)));
        }

        // Her beams' colours, for each set of beams she can have switched on, named as the old game names the set.
        var beams = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (SuperMetroid.Core.Progression.SamusBeamCombination combination in Enum.GetValues<SuperMetroid.Core.Progression.SamusBeamCombination>())
            beams[EngineSheets.FileName(combination.ToString())] = Shade(SamusShades.Beam(combination));
        // Her death's colourings, step by step: her suit's in each suit, those of her body without the suit, and those
        // her beams' colours whiten through. Each changes the pictures of whichever of her sheets has it.
        string DeathShade(PictureShade shade)
        {
            string name = $"{EngineSheets.FileName(shade.Effect)}_{shade.Step}";
            if (shades.ContainsKey(name))
                return name;
            var places = new Dictionary<string, IReadOnlyList<string>>();
            if (_sheets.HasShade(SpriteFamily, SamusBodySheet, shade.Key))
                places[SamusBodyPlace] = [SamusBodySheet];
            if (_sheets.HasShade(SpriteFamily, deathSheet, shade.Key))
                places[SamusDeathPlace] = [deathSheet];
            if (places.Count == 0)
                throw new InvalidDataException($"Neither of Samus's sheets has the shade {shade.Key} of her death.");
            shades[name] = ShadeChange(shade.Key, SpriteFamily, places);
            shadeNamed.Add(name, shade);
            return name;
        }

        var deathSuits = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach ((string name, SamusSuit suit) in SamusSuits)
        {
            var steps = new List<string>();
            foreach (SuperMetroid.Core.Samus.Death.SamusDeathShade step in SuperMetroid.Core.Samus.Death.SamusDeathShade.All)
                steps.Add(DeathShade(SamusShades.DeathSuit(suit, step)));
            deathSuits[name] = steps;
        }

        var deathSuitless = new List<string>();
        foreach (SuperMetroid.Core.Samus.Death.SamusDeathShade step in SuperMetroid.Core.Samus.Death.SamusDeathShade.All)
            deathSuitless.Add(DeathShade(SamusShades.DeathSuitless(step)));
        var deathWhiteout = new List<string>();
        foreach (SuperMetroid.Core.Samus.Death.SamusWhiteoutShade step in SuperMetroid.Core.Samus.Death.SamusWhiteoutShade.All)
            deathWhiteout.Add(DeathShade(SamusShades.DeathWhiteout(step)));

        string starting = Shade(SamusShades.StartingSuit);
        string startingBeams = Shade(SamusShades.StartingBeams);
        string hurt = Shade(SamusShades.Hurt(SamusHurtColorVariant.Hurt));
        var samus = SamusSheetInputs.Load(_cartridge);
        // The body pictures the sheet pictures already coloured, each with the shades it is pictured in.
        var pictured = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        foreach ((string frame, PictureShade[] colouring) in SamusBodySheetComposer.Colourings(samus))
        {
            string picture = SamusPicture(frame);
            if (picture.Length == 0)
                throw new InvalidDataException($"Samus's body frame {frame} is pictured coloured, but shows nothing.");
            List<string> names = [.. colouring.Select(shade => Shade(shade, laidOver: true))];
            if (pictured.TryGetValue(picture, out List<string>? other) && !other.SequenceEqual(names, StringComparer.Ordinal))
                throw new InvalidDataException($"Samus's body picture {picture} is pictured in two colourings.");
            pictured[picture] = names;
        }

        // The cartridge's pose and animation frame of every body frame each picture shows.
        var frames = new SortedDictionary<string, List<List<int>>>(StringComparer.Ordinal);
        foreach ((string frame, (int pose, int animationFrame)) in SamusBodySheetComposer.CartridgeFrames(samus))
        {
            string picture = SamusPicture(frame);
            if (picture.Length == 0)
                continue;
            if (!frames.TryGetValue(picture, out List<List<int>>? read))
                frames.Add(picture, read = []);
            read.Add([pose, animationFrame]);
        }
        var cartridge = new SamusCartridgeColoursData
        {
            Shades = CartridgeShades(samus.Readings, shadeNamed),
            Pictured = new(pictured, StringComparer.Ordinal),
            Unpictured = Shade(SamusShades.Suit(SamusSuit.Power)),
            Frames = new(frames, StringComparer.Ordinal),
        };
        _tree.WriteData("samus/colours.json", new SamusColoursData
        {
            Starting = starting,
            StartingBeams = startingBeams,
            Beams = beams,
            Suits = suits,
            Hurt = hurt,
            DrainFlash = drainFlash,
            Death = new SamusDeathColoursData { Suits = deathSuits, Suitless = deathSuitless, Whiteout = deathWhiteout },
            Glows = new(glows, StringComparer.Ordinal),
            Shades = shades,
            Cartridge = cartridge,
        }.Serialize());
    }

    /// <summary>
    /// Each written shade's colours as the cartridge holds them (#4757): by the ink of her sheets it gives a colour, the
    /// colour and, where it is read as it is from one of her palettes, the address of its word there.
    /// </summary>
    /// <exception cref="InvalidDataException">A written shade is none of her sheets' shades.</exception>
    private static Dictionary<string, Dictionary<string, CartridgeInkData>> CartridgeShades(IReadOnlyList<SamusShadeReading> readings, IReadOnlyDictionary<string, PictureShade> written)
    {
        var byShade = readings.ToDictionary(reading => reading.Shade.Shade);
        var shades = new Dictionary<string, Dictionary<string, CartridgeInkData>>(StringComparer.Ordinal);
        foreach ((string name, PictureShade shade) in written.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (!byShade.TryGetValue(shade, out SamusShadeReading? reading))
                throw new InvalidDataException($"Samus's shade {name} is none of her sheets' shades.");
            var inks = new Dictionary<string, CartridgeInkData>(StringComparer.Ordinal);
            foreach ((int ink, RgbColor colour) in reading.Shade.InkColours)
            {
                var given = new CartridgeInkData
                {
                    Colour = ((colour.Red << 16) | (colour.Green << 8) | colour.Blue).ToString("x6", System.Globalization.CultureInfo.InvariantCulture),
                };
                if (reading.Addresses.TryGetValue(ink, out int address))
                    given.Address = address.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
                inks[ink.ToString(System.Globalization.CultureInfo.InvariantCulture)] = given;
            }
            shades[name] = inks;
        }
        return shades;
    }
}
