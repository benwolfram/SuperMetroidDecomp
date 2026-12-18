namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A pictured plane that glows over the screen (#1467, #1514, #1555): its colours are added to what the layers behind it
/// show, each channel clamped at full. Unless the layer names what it glows over, the glow covers the whole screen, the
/// backdrop included; when it names a plane, it covers only where that plane is opaque, and when it names a sprite layer,
/// where one of those sprites shows, the glow covers it if the sprite takes part in blends and leaves it otherwise. The
/// plane does not repeat: a screen pixel none of its pictures covers adds nothing.
/// </summary>
/// <param name="Plane">The glowing plane's pictures.</param>
/// <param name="GlowsOver">The plane the glow covers where it is opaque, or null for a glow that names no plane.</param>
/// <param name="GlowsOverSprites">
/// The sprite layer, one of the scene's layers, whose sprites the glow covers where they show, or null for none.
/// </param>
/// <param name="VerticalScroll">The plane line shown on the screen's top line, every line's.</param>
public sealed partial record AddedPicturedPlaneLayer(PicturedPlane Plane, PicturedPlaneLayer? GlowsOver = null,
    SpritesLayer? GlowsOverSprites = null, int VerticalScroll = 0) : DisplayLayer
{
}
