using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The extracted colour tables Samus's sheets are pre-coloured from (#1512), loaded once for all her sheets.</summary>
/// <param name="Starting">Gameplay's starting colours, which hold her suit's and beams' before any is loaded.</param>
/// <param name="IntroSprites">
/// The opening's own sprite colours, at the inks her sheets colour them at: her suit's and beams' in the opening, which its
/// crossfade fades where each scene owns them (#2616).
/// </param>
/// <param name="Suits">The three suits' normal colours.</param>
/// <param name="Charge">The charged-beam and pseudo Screw Attack colours.</param>
/// <param name="HyperBeamSuit">The Hyper Beam's full-body glow.</param>
/// <param name="FullBodyCycles">The Speed Booster, Screw Attack and shinespark cycles.</param>
/// <param name="Hurt">The hurt flash's and the cinematic restoration's colours.</param>
/// <param name="Visor">The visor cycle's shades.</param>
/// <param name="BeamPalettes">The retail beam combinations' colours.</param>
/// <param name="CrystalFlash">The Crystal Flash's body and bubble colours.</param>
/// <param name="HyperBeamCycle">The Hyper Beam's own beam colour cycle.</param>
/// <param name="Death">The death sequence's suited, suitless and whiteout colours.</param>
/// <param name="PaletteFx">The palette-FX records' colours, whose heat glow and loading suit recolour her suit (#1512).</param>
/// <param name="Cartridge">The cartridge, where <see cref="Readings"/> finds where each of her palettes lies.</param>
internal sealed partial record SamusShadeSources(GameplayStartingColours Starting, IReadOnlyList<RgbColor> IntroSprites,
    SamusSuitColors Suits, SamusChargeColours Charge, SamusHyperBeamColours HyperBeamSuit,
    SamusFullBodyCycleColours FullBodyCycles,
    SamusHurtColors Hurt, SamusVisorColors Visor, BeamPaletteSet BeamPalettes,
    CrystalFlashColors CrystalFlash, HyperBeamFxColours HyperBeamCycle,
    SamusDeathPalettes Death, IPaletteFxColorSource PaletteFx, ISnesAddressSpace Cartridge)
{
    /// <summary>The suits in the order the sheet lists their shades (#2567): Power, Varia, Gravity.</summary>
    private static readonly IReadOnlyList<SamusSuit> SuitShadeOrder = Ensure.EveryMemberOnce<SamusSuit>(
    [
        SamusSuit.Power,
        SamusSuit.Varia,
        SamusSuit.Gravity,
    ]);

    /// <summary>The hurt flashes in the order the sheet lists their shades (#2567): gameplay's, then the opening's.</summary>
    private static readonly IReadOnlyList<SamusHurtColorVariant> HurtShadeOrder = Ensure.EveryMemberOnce<SamusHurtColorVariant>(
    [
        SamusHurtColorVariant.Hurt,
        SamusHurtColorVariant.Intro,
    ]);

    /// <summary>The visible colours of an ordinary charged shot's glow, every one but the transparent first.</summary>
    private static readonly RgbColor ChargedShotGlowColour = new(255, 255, 0);

    /// <summary>The visor's green as a door transition finishes loading the next room.</summary>
    private static readonly RgbColor DoorCompletionVisorColour = new(0, 255, 115);

    /// <summary>The grapple flare's colour once the grapple's firing colours are loaded.</summary>
    private static readonly RgbColor GrappleFiringFlareColour = new(140, 231, 255);

    /// <summary>
    /// Every shade Samus's sheets are pre-coloured in (#1512): one per colouring her colour state can name, each recolouring
    /// the inks of the colours it changes with the cartridge's colours for it. Her draws name the shades through
    /// <see cref="SamusShades"/>; where each colouring lies among her inks is the extractor's alone, and the assets keep
    /// each shade as colour substitutions (<see cref="SuperMetroid.AssetExtraction.Artwork.SheetConversion"/>).
    /// Each comes with where the cartridge holds the colours it reads from one of Samus's palettes (#4757), so that a sprite
    /// sheet that rewrites those palettes can be coloured as the cartridge would show it; a colour the game gives as it is,
    /// or works out from others, has no place.
    /// </summary>
    /// <exception cref="InvalidDataException">The cartridge holds another colour at a place a shade names for one.</exception>
    internal IReadOnlyList<SamusShadeReading> Readings()
    {
        var shades = new List<SamusShadeReading>
        {
            Suit(SamusShades.StartingSuit, Starting.SamusSuit, StartingAddress(GameplayColourPositionDefinitions.SamusSuitFirst)),
            Unplaced(Beams(SamusShades.StartingBeams, Starting.SamusBeams)),
            Suit(SamusShades.IntroSuit, [.. IntroSprites.Skip(SamusSheetInks.Suit).Take(SamusColourSets.ColoursPerSet)],
                IntroSpriteAddress(SamusSheetInks.Suit)),
            Unplaced(Beams(SamusShades.IntroBeams, [.. IntroSprites.Skip(SamusSheetInks.Beams).Take(SamusColourSets.ColoursPerSet)])),
            Unplaced(SheetShade.Of(SamusShades.ChargedShotGlow, Enumerable.Range(SamusSheetInks.Suit + 1, SamusColourSets.ColoursPerSet - 1),
                _ => ChargedShotGlowColour)),
            Unplaced(SheetShade.Of(SamusShades.DoorCompletionVisor, [SamusSheetInks.Visor], _ => DoorCompletionVisorColour)),
            Unplaced(SheetShade.Of(SamusShades.GrappleFiringFlare, [SamusSheetInks.GrappleFlare], _ => GrappleFiringFlareColour)),
        };
        foreach (SamusSuit suit in SuitShadeOrder)
            shades.Add(Suit(SamusShades.Suit(suit), Colours(colour => Suits.Resolve(suit, colour)), SamusSuitColorExtractor.Address(suit)));
        foreach (SamusChargeShade palette in Charge.Palettes)
        {
            shades.Add(Suit(SamusShades.Charge(palette), Colours(colour => Charge.Resolve(palette, colour)),
                SamusChargeColorExtractor.Address(Cartridge, palette)));
        }
        // Each cycle's shade names the step of the cycle it shows, whose colours it takes.
        foreach (PictureShade shade in SamusShades.HyperBeamSuit)
            shades.Add(Suit(shade, Colours(colour => HyperBeamSuit.Resolve(shade.Step, colour)), SamusHyperBeamColorExtractor.Address(shade.Step)));
        // The Hyper shot's own copy of the glow shows the cycle step its shade names; the cartridge lists the steps the
        // other way round.
        foreach (PictureShade shade in SamusShades.HyperShot)
        {
            shades.Add(Suit(shade, Colours(colour => Charge.ResolveHyperStep(shade.Step, colour)),
                SamusChargeColorExtractor.HyperShotAddress(Cartridge, SamusChargeColorFormat.HyperFrameCount - 1 - shade.Step)));
        }
        foreach (SamusFullBodyCycleShade palette in FullBodyCycles.Palettes)
        {
            shades.Add(Suit(SamusShades.FullBodyCycle(palette), Colours(colour => FullBodyCycles.Resolve(palette, colour)),
                SamusFullBodyCycleColorExtractor.Address(palette)));
        }
        foreach (SamusSuit suit in SuitShadeOrder)
        {
            for (int step = 0; step < SamusShadeDefinitions.FullBodyCycles.SpeedBoosterPastEndShades; step++)
                shades.Add(SpeedBoosterPastEnd(suit, step));
        }
        foreach (SamusHurtColorVariant variant in HurtShadeOrder)
            shades.Add(Suit(SamusShades.Hurt(variant), Colours(colour => Hurt.Resolve(variant, colour)), SamusHurtColorExtractor.Address(variant)));
        foreach (PictureShade shade in SamusShades.XrayWideningVisor)
        {
            shades.Add(Placed(SheetShade.Of(shade, [SamusSheetInks.Visor], _ => Visor.XrayWidening(shade.Step)),
                new Dictionary<int, int> { [SamusSheetInks.Visor] = SamusVisorColorExtractor.Address(shade.Step) }));
        }
        foreach (PictureShade shade in SamusShades.VisorCycle)
        {
            shades.Add(Placed(SheetShade.Of(shade, [SamusSheetInks.Visor], _ => Visor.Cycle(shade.Step)),
                new Dictionary<int, int>
                {
                    [SamusSheetInks.Visor] = SamusVisorColorExtractor.Address(SamusShadeDefinitions.Visor.XrayWideningShades + shade.Step),
                }));
        }
        foreach (SamusBeamCombination combination in SamusBeamColours.Shown)
            shades.Add(Unplaced(Beams(SamusShades.Beam(combination), SamusBeamColours.Of(combination, BeamPalettes))));
        foreach (PictureShade shade in SamusShades.CrystalFlashBody)
        {
            shades.Add(Run(SheetShade.Run(shade, SamusSheetInks.Beams,
                Enumerable.Range(0, CrystalFlashColorFormat.BodyColorCount).Select(colour => CrystalFlash.ResolveBody(shade.Step, colour)).ToArray()),
                SamusSheetInks.Beams, CrystalFlashColorExtractor.BodyAddress(Cartridge, shade.Step)));
        }
        foreach (PictureShade shade in SamusShades.CrystalFlashBubble)
        {
            shades.Add(Run(SheetShade.Run(shade, SamusSheetInks.CrystalFlashBubble,
                Enumerable.Range(0, CrystalFlashColorFormat.BubbleColorCount).Select(colour => CrystalFlash.ResolveBubble(shade.Step, colour)).ToArray()),
                SamusSheetInks.CrystalFlashBubble, CrystalFlashColorExtractor.BubbleAddress(Cartridge, shade.Step)));
        }
        foreach (PictureShade shade in SamusShades.HyperBeamCycle)
            shades.Add(Unplaced(SheetShade.Run(shade, SamusSheetInks.HyperBeamCycle, HyperBeamCycle.Frame(shade.Step).AsSpan())));
        foreach (SamusDeathShade shown in SamusDeathShade.All)
        {
            foreach (SamusSuit suit in SuitShadeOrder)
            {
                shades.Add(Suit(SamusShades.DeathSuit(suit, shown), Colours(colour => Death.SuitedColor(suit, shown.Step, colour)),
                    SamusDeathPaletteExtractor.SuitedAddress(Cartridge, suit, shown.Step)));
            }
            shades.Add(Run(SheetShade.Run(SamusShades.DeathSuitless(shown), SamusSheetInks.Suitless,
                Colours(colour => Death.SuitlessColor(shown.Step, colour))),
                SamusSheetInks.Suitless, SamusDeathPaletteExtractor.SuitlessAddress(Cartridge, shown.Step)));
        }
        foreach (SamusWhiteoutShade whiteout in SamusWhiteoutShade.All)
        {
            // The whiteout fills her beams' colours and her grapple flare's.
            RgbColor white = Death.WhiteoutColor(whiteout.Step);
            int[] inks = [SamusSheetInks.GrappleFlare, .. Enumerable.Range(SamusSheetInks.Beams, SamusColourSets.ColoursPerSet)];
            int address = SamusDeathPaletteExtractor.WhiteoutAddress(whiteout.Step);
            shades.Add(Placed(SheetShade.Of(SamusShades.DeathWhiteout(whiteout), inks, _ => white), inks.ToDictionary(ink => ink, _ => address)));
        }
        // The opening's crossfade fades her colours where each scene owns them (#2616).
        shades.AddRange(IntroSheetShades.SpriteFades(IntroSprites).Select(Unplaced));
        // Her heat glow and her suit's loading are palette-FX records she lays over her suit.
        shades.AddRange(PaletteFxSamusShades.Of(PaletteFx));
        foreach (SamusShadeReading reading in shades)
        {
            foreach ((int ink, int address) in reading.Addresses)
            {
                RgbColor held = RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(Cartridge, address));
                if (reading.Shade.InkColours[ink] != held)
                    throw new InvalidDataException(
                        $"Samus's shade {reading.Shade.Shade.Key} gives ink {ink} {reading.Shade.InkColours[ink]}, but the cartridge holds {held} at ${address:X6}.");
            }
        }
        return shades;
    }

    /// <summary>
    /// The colours the Speed Booster's glow reads <paramref name="step"/> places past the end of its table in
    /// <paramref name="suit"/>: the word there, past the table's four, names where in bank $9B its colours lie, as the
    /// cartridge reads it ($91:DA89). In the Power and Varia Suits that is the next suit's table, so the colours are a
    /// Speed Booster palette of the next suit; after the Gravity Suit's come the words of the code that follows. A place
    /// no part of the cartridge answers reads as the bus's last value.
    /// </summary>
    /// <exception cref="InvalidDataException">The word names a place in the bank's low window that is not the open bus.</exception>
    private SamusShadeReading SpeedBoosterPastEnd(SamusSuit suit, int step)
    {
        PictureShade shade = SamusShades.SpeedBoosterPastEnd(suit, step);
        SnesAddress tables = SamusSourceDefinitions.SpeedBoosterPaletteTables;
        int place = SamusSuitListLayout.Order.IndexOf(suit);
        ushort table = RomDataReader.ReadWordFixedBank(Cartridge, tables.AddWithinBank(place * sizeof(ushort)));
        ushort palette = RomDataReader.ReadWordFixedBank(Cartridge,
            new SnesAddress(tables.Bank, table).AddWithinBank((SamusShadeDefinitions.FullBodyCycles.FamilyShades + step) * sizeof(ushort)));
        var address = new SnesAddress(SamusSourceDefinitions.PaletteBank.Bank, palette);
        if (address.IsUpperLoRomWindow)
            return Suit(shade, CartridgeColours.RowAsShown(Cartridge, (int)address, SamusColourSets.ColoursPerSet), (int)address);
        if (palette is < SamusSourceDefinitions.OpenBusFirst or > SamusSourceDefinitions.OpenBusLast)
            throw new InvalidDataException($"The Speed Booster's glow reads past its table in {suit} from ${(int)address:X6}, which is no palette and not the open bus.");
        return Unplaced(Suit(shade, Colours(_ => RgbColor.FromWordIgnoringTopBit(SamusSourceDefinitions.OpenBusColourWord))));
    }

    /// <summary>Where the cartridge's starting colours hold colour <paramref name="first"/> of gameplay's 256, and those after it.</summary>
    private static int StartingAddress(int first) => GameplayBasePaletteSourceDefinitions.InitialPalette + first * sizeof(ushort);

    /// <summary>Where the opening's colours hold its sprite colour <paramref name="ink"/>, and those after it.</summary>
    private static int IntroSpriteAddress(int ink) =>
        IntroCinematicSourceDefinitions.Palette + (CgramPalettes.ColorCount / 2 + ink) * sizeof(ushort);

    /// <summary>A shade none of whose colours is read as it is from one of Samus's palettes.</summary>
    private static SamusShadeReading Unplaced(SheetShade shade) => new(shade, ImmutableSortedDictionary<int, int>.Empty);

    /// <summary>A shade whose colours are read from the places <paramref name="addresses"/> gives by ink.</summary>
    private static SamusShadeReading Placed(SheetShade shade, IReadOnlyDictionary<int, int> addresses) =>
        new(shade, ImmutableSortedDictionary.CreateRange(addresses));

    /// <summary>A shade whose colours from ink <paramref name="first"/> on are read in order from <paramref name="address"/> on.</summary>
    private static SamusShadeReading Run(SheetShade shade, int first, int address) =>
        Placed(shade, shade.Inks.ToDictionary(ink => ink, ink => address + (ink - first) * sizeof(ushort)));

    /// <summary>The shade recolouring her suit's colours with <paramref name="colours"/>, read in order from <paramref name="address"/>.</summary>
    private static SamusShadeReading Suit(PictureShade shade, ReadOnlySpan<RgbColor> colours, int address) =>
        Run(Suit(shade, colours), SamusSheetInks.Suit, address);

    /// <summary>The shade recolouring her suit's colours with <paramref name="colours"/>.</summary>
    private static SheetShade Suit(PictureShade shade, ReadOnlySpan<RgbColor> colours)
    {
        Ensure.LengthEqual(colours, SamusColourSets.ColoursPerSet);
        return SheetShade.Run(shade, SamusSheetInks.Suit, colours);
    }

    /// <summary>The shade recolouring her beams' colours with <paramref name="colours"/>.</summary>
    private static SheetShade Beams(PictureShade shade, ReadOnlySpan<RgbColor> colours)
    {
        Ensure.LengthEqual(colours, SamusColourSets.ColoursPerSet);
        return SheetShade.Run(shade, SamusSheetInks.Beams, colours);
    }

    /// <summary>One colouring's sixteen colours, each from <paramref name="colour"/>.</summary>
    private static RgbColor[] Colours(Func<int, RgbColor> colour) =>
        [.. Enumerable.Range(0, SamusColourSets.ColoursPerSet).Select(colour)];
}
