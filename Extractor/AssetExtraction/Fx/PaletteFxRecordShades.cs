using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>
/// What every palette-FX shade builder shares (#1512, #1598): the frames a set of programs can show, each under the colour
/// group its last cue named, and the shade of one frame over the inks its group recolours, as
/// <c>PaletteFXObject_Handler</c> writes the frame's record's colours from the object's colour pointer, skipping those it
/// skips. The room's, the screens', Samus's, the sprites' and the bosses' shades differ only in where a group's inks lie.
/// </summary>
internal static partial class PaletteFxRecordShades
{
    /// <summary>
    /// Every colour group and frame <paramref name="objects"/> can show, each once, ordered by group, then by effect and
    /// frame, the order of the cartridge's records (<see cref="ColourEffectShownFrames"/>).
    /// </summary>
    internal static ShownColourEffectFrame[] ShownBy(IEnumerable<ColourEffectId> objects) => ColourEffectShownFrames.ShownBy(objects);

    /// <summary>
    /// The shade of <paramref name="group"/> showing <paramref name="frame"/> over <paramref name="inks"/>, coloured from
    /// <paramref name="colours"/> with the colours of the record the frame shows, skipping the colours its layout skips.
    /// </summary>
    /// <exception cref="InvalidDataException">A colour is missing from the extractor's palette-effect colours, or the record writes at or past the end of <paramref name="inks"/>.</exception>
    internal static SheetShade Shade(ColourEffectColours group, ColourEffectFrame frame, InkRange inks, IPaletteFxColorSource colours)
    {
        Ensure.NotNull(colours);
        var written = new Dictionary<int, RgbColor>();
        foreach ((int ink, PaletteFxColorKey key) in Written(group, frame, inks))
        {
            if (!colours.TryReadColor(key, out RgbColor shown))
                throw new InvalidDataException($"Palette-FX colour {key.Color} of frame {frame} is missing from the import's palette-effect colours.");
            written.Add(ink, shown);
        }
        return SheetShade.Of(ColourEffectShades.Of(group, frame), written);
    }

    /// <summary>
    /// Where the cartridge holds each colour <see cref="Shade"/> writes of <paramref name="frame"/>, by the ink it writes:
    /// the colour's word in the record, in bank $8D.
    /// </summary>
    /// <exception cref="InvalidDataException">The frame writes past <paramref name="inks"/>.</exception>
    internal static IReadOnlyDictionary<int, int> Addresses(ColourEffectColours group, ColourEffectFrame frame, InkRange inks) =>
        Written(group, frame, inks).ToDictionary(written => written.Ink,
            written => RoomFxBankSourceDefinitions.PaletteFx | PaletteFxRecordSources.ColorAddress(written.Key));

    /// <summary>Each colour <paramref name="frame"/>'s record writes, with the ink it writes, from the first of <paramref name="inks"/>.</summary>
    /// <exception cref="InvalidDataException">The frame writes past <paramref name="inks"/>.</exception>
    private static IEnumerable<(int Ink, PaletteFxColorKey Key)> Written(ColourEffectColours group, ColourEffectFrame frame, InkRange inks)
    {
        PaletteFxRecord record = PaletteFxRecord.Of(frame);
        int ink = inks.First;
        int colour = 0;
        foreach (PaletteFxRecordPart part in SuperMetroid.AssetExtraction.Fx.PaletteFx.PaletteFxRecords.Layout(record))
        {
            if (part.Skip)
            {
                ink += part.Count;
                continue;
            }
            for (int index = 0; index < part.Count; index++, ink++, colour++)
            {
                if (ink >= inks.End)
                    throw new InvalidDataException($"Palette-FX frame {frame} writes {group} past its colour group.");
                yield return (ink, new PaletteFxColorKey(record, colour));
            }
        }
    }
}
