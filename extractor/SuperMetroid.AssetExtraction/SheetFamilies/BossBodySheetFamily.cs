using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// The pre-assembled boss body sheets (#1466, #1515, #1540): each boss's sheet, and the manifest naming each frame's whole picture and where it lies against its boss
/// (#2031), which names the sheets (#1693), and the dissolve map of each picture a dissolve erases, apart from the pictures
/// (<c>BossBodyDissolveMapFile</c>, #2478).
/// </summary>
public static partial class BossBodySheetFamily
{
    /// <summary>
    /// The manifest's schema revision: 6 names each frame's one whole picture, where it lies on the body's area and the
    /// depth it is drawn at (#1634), a part drawn over the parts before it with no rectangles it covers (#1540), Kraid's body
    /// below his head and the head it rises with as one frame each; with no cell footprints, blank (#1515), pieces of
    /// pictures laid over a frame (#1513) or frames pictured again to be drawn in front of the sprites; 7 pictures each of
    /// Crocomire's melt images once, with the cells its dissolve erases, and no step of it (#1652); 8 keys each frame by the
    /// animation segment or table key that first shows it (#1623); 10 places Crocomire's lowered charging and clawing poses
    /// where they lie on his body's area (#1802); 11 places Mother Brain's posture poses where they lie on her body's area,
    /// which follows her (#1949); 12 places each frame against its boss's position rather than on its body's area (#2031); 13 keys each frame by
    /// what its picture shows (#2069); 14 names each dissolving picture's dissolve map, where 13 listed the 8x8 cells its
    /// dissolve erased (#2478).
    /// </summary>
    internal const int ManifestVersion = 14;

    /// <summary>The bosses' body sheets composed, with the manifest of their frames and the maps their pictures dissolve by.</summary>
    /// <param name="Manifest">Each boss's frames: the picture of its sheet each is and where it lies.</param>
    /// <param name="Dissolves">Each dissolving picture's dissolve map, by name.</param>
    /// <param name="Sheets">The sheets.</param>
    internal sealed partial record ComposedFamily(Manifest Manifest, IReadOnlyList<KeyValuePair<string, PictureDissolve>> Dissolves,
        IReadOnlyList<NamedConvertedSheet> Sheets);

    /// <summary>Composes every boss's body sheet from the cartridge's decoded parts.</summary>
    internal static ComposedFamily Compose(DecodedCartridge cartridge) =>
        Compose(BossBodySheetComposer.Compose(RoomBlockSheetInputs.Load(cartridge)));

    /// <summary>The manifest and dissolve maps of composed <paramref name="sheets"/>, with the sheets converted.</summary>
    /// <param name="sheets">Every boss's composed body sheet.</param>
    internal static ComposedFamily Compose(IReadOnlyList<ComposedBossBodySheet> sheets)
    {
        Ensure.NotNull(sheets);
        var dissolves = new List<KeyValuePair<string, PictureDissolve>>();
        var manifest = new Manifest(ManifestVersion, sheets.ToDictionary(sheet => BossBodyOwnerKeys.Written.Of(sheet.Owner), sheet => new SheetDocument(
            sheet.Frames.ToDictionary(frame => frame.Key, frame => Document(sheet.Owner, frame.Key, frame.Value, dissolves), StringComparer.Ordinal)),
            StringComparer.Ordinal));
        return new ComposedFamily(manifest, dissolves,
            ConvertedSheetFamily.Convert([.. sheets.Select(sheet => new NamedComposedSheet(BossBodySheetComposer.SheetNameOf(sheet.Owner), sheet.Sheet))]));
    }

    /// <summary>
    /// The manifest entry of <paramref name="frame"/>, <paramref name="owner"/>'s frame keyed <paramref name="key"/>; a frame
    /// whose picture dissolves names its map's tag, and its map joins <paramref name="dissolves"/> (#2478).
    /// </summary>
    private static FrameDocument Document(BossBodyOwner owner, string key, ComposedBossBodyFrame frame,
        List<KeyValuePair<string, PictureDissolve>> dissolves)
    {
        string? tag = null;
        if (frame.Dissolve is { } dissolve)
        {
            tag = $"{BossBodyOwnerKeys.Written.Of(owner)} {key}";
            dissolves.Add(KeyValuePair.Create(tag, dissolve));
        }
        return new(frame.Shown?.Picture, frame.Anchor, frame.Shown?.Depth, tag);
    }

    /// <summary>The manifest: each boss's sheet, by boss.</summary>
    /// <param name="Version">The schema revision.</param>
    /// <param name="Sheets">Each boss's frames, by boss name.</param>
    internal sealed partial record Manifest(int Version, Dictionary<string, SheetDocument> Sheets);

    /// <summary>One boss's frames.</summary>
    /// <param name="Frames">Each frame, by frame name.</param>
    internal sealed partial record SheetDocument(Dictionary<string, FrameDocument> Frames);

    /// <summary>One frame: its whole picture, where it lies and the depth it is drawn at.</summary>
    /// <param name="Picture">The sheet frame of its picture, or null for a frame that paints nothing.</param>
    /// <param name="Anchor">Where its picture's top-left corner lies from its boss's position (#2031).</param>
    /// <param name="Depth">The depth its picture is drawn at, by name (#1634), or null for a frame that paints nothing.</param>
    /// <param name="Dissolve">The tag of the dissolve map its picture dissolves by (#2478), or null for a frame no dissolve erases.</param>
    internal sealed partial record FrameDocument(string? Picture, Offset16<RoomPixels>? Anchor,
        BossBodyDepth? Depth,
        string? Dissolve = null);
}
