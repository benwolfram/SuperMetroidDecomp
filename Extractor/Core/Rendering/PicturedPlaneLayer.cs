namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A scrolled frontend background drawn from placed pictures (#1467, #1555): every picture's pixels at the layer's place in
/// its scene's order (#1514), clear pixels showing what lies behind unless the layer <c>DrawsOpaque</c>. The
/// plane does not repeat: a screen pixel no picture covers shows what lies behind.
/// </summary>
/// <param name="Plane">The plane's pictures.</param>
/// <param name="Scroll">The plane pixel shown at the screen's top-left corner: screen pixel (x, y) shows plane pixel (x + X, y + Y).</param>
public sealed partial record PicturedPlaneLayer(PicturedPlane Plane, Offset16<PlanePixels> Scroll) : DisplayLayer
{
}
