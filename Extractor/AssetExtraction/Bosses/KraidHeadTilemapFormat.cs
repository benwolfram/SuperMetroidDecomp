using SuperMetroid.Core.Bosses.Kraid;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Supported JSON version and fixed head-frame dimensions matching the $0160-word native copy at $A7:AF3D.</summary>
public static partial class KraidHeadTilemapFormat
{
    /// <summary>The four head poses whose layouts are extracted as cartridge data (#1638), from closed to fully open, in the cartridge's order.</summary>
    internal static IReadOnlyList<KraidHeadFrame> HeadsByMouthStage { get; } =
        [KraidHeadFrame.Closed, KraidHeadFrame.Opening, KraidHeadFrame.Wider, KraidHeadFrame.Open];
}
