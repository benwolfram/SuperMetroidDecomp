namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// The written key of each <see cref="SamusDeathExplosionFrame"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SamusDeathExplosionFrameKeys
{
    /// <summary>Each SamusDeathExplosionFrame member's written key.</summary>
    internal static WrittenKeys<SamusDeathExplosionFrame> Written { get; } = new(new Dictionary<SamusDeathExplosionFrame, string>
    {
        [SamusDeathExplosionFrame.SuitGlowing] = "SuitGlowing",
        [SamusDeathExplosionFrame.SuitCracking] = "SuitCracking",
        [SamusDeathExplosionFrame.SuitShattering] = "SuitShattering",
        [SamusDeathExplosionFrame.PiecesFlying] = "PiecesFlying",
        [SamusDeathExplosionFrame.PiecesSpreading] = "PiecesSpreading",
        [SamusDeathExplosionFrame.PiecesScattered] = "PiecesScattered",
        [SamusDeathExplosionFrame.SuitlessHairStreaming] = "SuitlessHairStreaming",
        [SamusDeathExplosionFrame.SuitlessHairGleaming] = "SuitlessHairGleaming",
        [SamusDeathExplosionFrame.SuitlessHairDimming] = "SuitlessHairDimming",
    });
}
