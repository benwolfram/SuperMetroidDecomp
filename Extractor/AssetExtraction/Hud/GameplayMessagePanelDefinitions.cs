using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Schema, layout and closed identities for editable large gameplay-message panels.</summary>
public static partial class GameplayMessagePanelDefinitions
{
    /// <summary>Number of content rows between the shared top and bottom borders.</summary>
    public const int ContentRows = 4;
    /// <summary>Number of tilemap words in the four-row panel body.</summary>
    public const int ContentWords = ContentRows * GameplayMessageTilemapDefinitions.TilemapWidth;
    /// <summary>Total tilemap words in the bordered six-row message panel.</summary>
    public const int TilemapWords =
        (ContentRows + GameplayMessageTilemapDefinitions.BorderRows) *
        GameplayMessageTilemapDefinitions.TilemapWidth;
    /// <summary>Transparent columns retained at the left edge of the title row.</summary>
    public const int OuterLeftColumns = 3;
    /// <summary>Transparent columns retained at the right edge of the title row.</summary>
    public const int OuterRightColumns = 3;
    /// <summary>Columns available to the title and panel body between the outer margins.</summary>
    public const int VisibleColumns = GameplayMessageTilemapDefinitions.TilemapWidth -
        OuterLeftColumns - OuterRightColumns;

    /// <summary>The closed set of item messages with editable four-row instruction bodies.</summary>
    private static readonly GameplayMessageId[] SupportedMessageIds =
    [
        GameplayMessageId.MissileTank,
        GameplayMessageId.SuperMissileTank,
        GameplayMessageId.PowerBombTank,
        GameplayMessageId.GrappleBeam,
        GameplayMessageId.XrayScope,
        GameplayMessageId.SpeedBooster,
        GameplayMessageId.Bombs,
    ];

    /// <summary>Exposes the seven large item-instruction messages in their published asset order.</summary>
    public static ReadOnlySpan<GameplayMessageId> MessageIds => SupportedMessageIds;
}
