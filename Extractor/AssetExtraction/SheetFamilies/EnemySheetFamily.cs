using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// The pre-coloured enemy sheets (#1392, #1599, #1633): each distinct sheet, and the manifest naming every variant of each enemy and of each owner's spawned objects and the variants each population draws, which
/// names the sheets (#1693).
/// </summary>
public static partial class EnemySheetFamily
{
    /// <summary>
    /// The manifest revision this build reads: 26 no longer records where a variant composed a picture held once from, as
    /// nothing written names a palette index (#1633); 27 pictures the Ceres doors' rotating overlay once, over the
    /// overlay's own characters, as the only door that draws it shows them before its first draw (#1641); 28 installs no
    /// look an enemy's draws never select, so variants the player cannot tell apart, as the Chozo statue's of one site and
    /// the elevator's, are one variant drawing one sheet (#1643); 29 installs no frame no animation shows, as the room sprite
    /// objects nothing spawns, and keys every projectile frame by what it shows (#1623); 30 keys every enemy frame by the
    /// animation segment or table key that first shows it (#1623); 31 keys the frames that rule misnamed by what they show
    /// (#1623); 32 keys the Wrecked Ship Chozo statue's walk frames by its walk (#1623); 33 installs the burst a shot or
    /// bomb shows at an enemy it hurts on every set's shared spawned-object sheet (#1713); 34 no longer records the palette row a
    /// spawned-object variant's pictures were coloured in, which only the composition reads (#1728); 35 installs the hit burst on
    /// no enemy sheet, as it is Samus's weapon effect, which her projectile sheets hold (#1713); 36 adds the gunship glow's
    /// record shades to the gunship's top hull and entrance sheets (#1733); 37 installs no Stoke and lists no spawned objects
    /// for an enemy no room places, the Reflec, the second dead Sidehopper and the Tourian statue ghost (#1686); 38 names the
    /// Torizos' artwork looks for what each shows, not by swap numbers (#1761); 39 keys every enemy frame by what its
    /// picture shows (#2069); 40 keys every enemy projectile frame by what its picture shows (#2154); 41 lists a spawned-object
    /// sheet's projectile, encounter and effect-actor frames in the order of their written names, not their declarations (#2567).
    /// </summary>
    public const int ManifestVersion = 41;

    /// <summary>The encounters in the written-out order the manifest's look changes follow (#2567).</summary>
    internal static WrittenOrder<EncounterArtwork> EncounterOrder { get; } = new(Ensure.EveryMemberOnce(EncounterArtworkKeys.ListedOrder));

    /// <summary>The assets directory holding the sheets and their manifest.</summary>
    public const string DirectoryName = "enemy-sheets";

    /// <summary>Composes every enemy sheet from the cartridge's decoded parts, with the variant manifest.</summary>
    internal static EnemySheetComposition Compose(DecodedCartridge cartridge) => EnemySheetComposer.Compose(EnemySheetInputs.Load(cartridge));
}
