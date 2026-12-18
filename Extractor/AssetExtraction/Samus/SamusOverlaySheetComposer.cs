using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Composes the sheet of single sprites drawn over Samus's body (#1392): each arm-cannon cover over the character its
/// direction and frame upload, coloured as Samus's body sheet is. The chest cover is composed into the forward-facing
/// body's own frames (#1513).
/// </summary>
internal static partial class SamusOverlaySheetComposer
{
    /// <summary>What the overlay sheet composes with the body's arm cannon.</summary>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs) => Sources(inputs, Ensure.NotNull(inputs).ArmCannonCover);

    /// <summary>What the overlay sheet composes with the cover characters <paramref name="cover"/> (#1636).</summary>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs, SamusArmCannonCoverCharacters cover)
    {
        Ensure.NotNull(inputs);
        Ensure.NotNull(cover);
        SamusArmCannonSourceArtwork cannon = cover.Cannon;
        var frames = new List<SheetFrameSource>();
        foreach (SamusProjectileDirection direction in SamusProjectileDirectionCodec.InAimOrder)
        {
            // `$90:C7DF` uploads the frame's cover to the character the direction's attributes name.
            SpritePart appearance = cannon.CoverAppearance(direction);
            foreach (SamusArmCannonCoverFrame frame in SamusArmCannonCoverFrameCodec.InOpeningOrder)
            {
                frames.Add(new(SamusOverlaySheetDefinitions.ArmCannonFrame(direction, frame),
                    SpritePartFrames.SmallObject(appearance, appearance.Character),
                    cover.CoverTile(direction, frame)));
            }
        }
        return new SpriteSheetSources(frames, inputs.SuitedColours(), ObjectSelectionCodec.GameplaySizes, Shades: inputs.Shades);
    }
}
