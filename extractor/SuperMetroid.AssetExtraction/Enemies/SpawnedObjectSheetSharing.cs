using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Holds the spawned-object sheets' common art once (#1513, owner flags 20 and 28). Every graphics set's spawned-object
/// sheets picture the explosions, drops, projectiles and effect actors its spawners show, so the common ones were pictured
/// again on every set's sheet. Each laid-out sheet's pictures are composed; a picture is known by what a draw of
/// it shows (<see cref="SheetPictureLook"/>, #1544): its pixels' colours and how each shows, and what each shade it can be
/// drawn in shows of those colours, not the rows or palette bits they were composed from, as the extracted image is only
/// its colours (#1633). A picture two or more sheets hold is common: it is held once, on a common sheet, under every frame
/// name those sheets show it as, painted as the first sheet holding it paints it, with every shade any holder names. Common
/// pictures whose colourings agree on every group and palette bit they share are held on one common sheet, whose composed
/// indices they then share. A sheet keeps only the pictures no other sheet holds, and has no sheet of its own when it holds
/// none. A holder may have composed a picture's colours from other rows or palette bits than those it is painted as, since
/// one look says only what a draw shows; the draw shows the same picture either way.
/// </summary>
internal static partial class SpawnedObjectSheetSharing
{
    /// <summary>The extracted sheets <paramref name="layouts"/>, each a distinct laid-out spawned-object sheet, share out to.</summary>
    internal static SharedSpawnedSheets Share(List<SpriteSheetLayout> layouts)
    {
        Ensure.NotNull(layouts);
        var composed = new SpriteSheetDocument[layouts.Count];
        ExtractionWork.For(0, layouts.Count, index => composed[index] = layouts[index].Compose().Manifest);
        // Each distinct picture, in the order the sheets first hold it, and each sheet's pictures by frame name.
        var pictures = new List<HeldPicture>();
        var pictureOf = new Dictionary<string, HeldPicture>(StringComparer.Ordinal);
        var held = new Dictionary<string, HeldPicture>[composed.Length];
        for (int sheet = 0; sheet < composed.Length; sheet++)
        {
            held[sheet] = new Dictionary<string, HeldPicture>(StringComparer.Ordinal);
            foreach ((string name, SpriteSheetFrameDocument frame) in composed[sheet].Frames)
            {
                var picture = new SheetPicture(frame);
                SheetPictureColouring colouring = SheetPictureColouring.Of(composed[sheet], picture.Rows);
                SheetPictureLook look = picture.LookIn(colouring);
                if (!pictureOf.TryGetValue(look.Key, out HeldPicture? shown))
                {
                    pictureOf.Add(look.Key, shown = new HeldPicture(picture, colouring, look));
                    pictures.Add(shown);
                }
                shown.HeldBy(sheet, name, colouring, look);
                held[sheet].Add(name, shown);
            }
        }
        // Each common picture joins the first common sheet whose colouring agrees with its own, or starts the next.
        var common = new List<PictureSheetPlan>();
        var commonSheetOf = new Dictionary<HeldPicture, PictureSheetPlan>(ReferenceEqualityComparer.Instance);
        foreach (HeldPicture picture in pictures.Where(picture => picture.IsCommon))
        {
            PictureSheetPlan? sheet = common.FirstOrDefault(plan => plan.TryTake(picture));
            if (sheet is null)
            {
                sheet = new PictureSheetPlan(picture, $"Spawned-Common {common.Count}");
                common.Add(sheet);
            }
            commonSheetOf.Add(picture, sheet);
        }
        // Each sheet keeps the pictures no other sheet holds, in its own colouring.
        var own = new PictureSheetPlan?[composed.Length];
        for (int sheet = 0; sheet < composed.Length; sheet++)
        {
            foreach (HeldPicture picture in held[sheet].Values.Distinct().Where(picture => !picture.IsCommon))
            {
                if (own[sheet] is { } plan)
                    plan.Take(picture);
                else
                    own[sheet] = new PictureSheetPlan(picture, $"spawned-object sheet {sheet}");
            }
        }
        PictureSheetPlan[] plans = [.. common, .. own.OfType<PictureSheetPlan>()];
        var installed = new ConvertedSheetDocument[plans.Length];
        ExtractionWork.For(0, plans.Length, index => installed[index] = SheetConversion.Convert(plans[index].Compose()));
        var installedOf = new Dictionary<PictureSheetPlan, ConvertedSheetDocument>(ReferenceEqualityComparer.Instance);
        for (int index = 0; index < plans.Length; index++)
            installedOf.Add(plans[index], installed[index]);
        var shares = new SpawnedSheetShare[composed.Length];
        for (int sheet = 0; sheet < composed.Length; sheet++)
        {
            shares[sheet] = new SpawnedSheetShare(own[sheet] is { } plan ? installedOf[plan] : null,
                held[sheet].Where(frame => frame.Value.IsCommon)
                    .ToDictionary(frame => frame.Key, frame => installedOf[commonSheetOf[frame.Value]], StringComparer.Ordinal));
        }
        return new SharedSpawnedSheets(shares);
    }

    /// <summary>One distinct picture the spawned-object sheets hold, and which of them hold it under which frame names.</summary>
    private sealed partial class HeldPicture
    {
        /// <summary>The sheets holding the picture, by their place among the layouts.</summary>
        private readonly HashSet<int> holders = [];

        /// <summary>The frame names the sheets show the picture as, each once.</summary>
        private readonly HashSet<string> nameSet = new(StringComparer.Ordinal);

        /// <summary>
        /// What the picture shows in its first holder's colouring, whose inks <see cref="Picture"/> and <see cref="Colouring"/>
        /// keep.
        /// </summary>
        private readonly SheetPictureLook look;

        /// <summary>Starts a picture first held in <paramref name="colouring"/>, where it looks as <paramref name="look"/>.</summary>
        internal HeldPicture(SheetPicture picture, SheetPictureColouring colouring, SheetPictureLook look)
        {
            Picture = picture;
            Colouring = colouring;
            this.look = look;
        }

        /// <summary>The picture as its first holder paints it.</summary>
        internal SheetPicture Picture { get; }

        /// <summary>
        /// Its first holder's colouring over the groups it uses, with every shade any sheet holding it names, so every shade
        /// it can be drawn in stays extracted beside it.
        /// </summary>
        internal SheetPictureColouring Colouring { get; private set; }

        /// <summary>The frame names the sheets show the picture as, in the order they first do.</summary>
        internal List<string> Names { get; } = [];

        /// <summary>Whether two or more sheets hold the picture, so it is held once on a common sheet.</summary>
        internal bool IsCommon => holders.Count > 1;

        /// <summary>
        /// Records that sheet <paramref name="sheet"/>, coloured as <paramref name="colouring"/>, shows the picture as frame
        /// <paramref name="name"/>, where it looks as <paramref name="shownAs"/>: the same as the picture, though perhaps
        /// drawn from other rows or palette bits. The holder's shades join the picture's over the colours they correspond to.
        /// </summary>
        /// <exception cref="InvalidOperationException">The holder's shades show the picture differently, which its one look rules out.</exception>
        internal void HeldBy(int sheet, string name, SheetPictureColouring colouring, SheetPictureLook shownAs)
        {
            holders.Add(sheet);
            if (nameSet.Add(name))
                Names.Add(name);
            Colouring = Colouring.WithShadesOf(colouring, shownAs.ShownInks, look.ShownInks);
        }
    }

    /// <summary>The pictures one extracted sheet will hold, in order, and the colouring they agree on.</summary>
    private sealed partial class PictureSheetPlan
    {
        /// <summary>The pictures, in order.</summary>
        private readonly List<HeldPicture> pictures = [];

        /// <summary>Every frame name the pictures are shown as.</summary>
        private readonly HashSet<string> names = new(StringComparer.Ordinal);

        /// <summary>Names the sheet in failures.</summary>
        internal string Sheet { get; }

        /// <summary>The colouring every picture taken so far agrees on.</summary>
        private SheetPictureColouring colouring;

        /// <summary>Starts a sheet with <paramref name="first"/>.</summary>
        internal PictureSheetPlan(HeldPicture first, string sheet)
        {
            Sheet = sheet;
            colouring = first.Colouring;
            Add(first);
        }

        /// <summary>
        /// Takes <paramref name="picture"/> when its colouring agrees with the sheet's on every group both cover and none of
        /// its frame names already shows another picture of the sheet.
        /// </summary>
        internal bool TryTake(HeldPicture picture)
        {
            if (picture.Names.Any(names.Contains) || colouring.MergedWith(picture.Colouring) is not { } merged)
                return false;
            colouring = merged;
            Add(picture);
            return true;
        }

        /// <summary>Takes <paramref name="picture"/>, which one sheet's colouring painted like the sheet's others.</summary>
        /// <exception cref="InvalidOperationException">The picture's colouring or frame names clash with the sheet's.</exception>
        internal void Take(HeldPicture picture)
        {
            if (!TryTake(picture))
                throw new InvalidOperationException($"Frame {picture.Names[0]} of {Sheet} clashes with the sheet's other pictures.");
        }

        /// <summary>The sheet, composed.</summary>
        internal ComposedSpriteSheet Compose() =>
            PictureSheetComposer.Compose([.. pictures.Select(picture => new NamedSheetPicture(picture.Picture, picture.Names))], colouring, Sheet);

        /// <summary>Adds a picture and its frame names.</summary>
        private void Add(HeldPicture picture)
        {
            pictures.Add(picture);
            names.UnionWith(picture.Names);
        }
    }
}
