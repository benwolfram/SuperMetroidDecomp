using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Rendering;

/// <summary>An extracted picture placed on a pictured plane (#1467, #1555).</summary>
/// <param name="Picture">The picture, pre-coloured in the colouring its screen shows it in, drawn whole at its plane's place.</param>
/// <param name="Corner">The plane pixel the picture's upper-left corner sits on, which may lie left of or above the plane's origin.</param>
/// <param name="Shading">
/// The shades and colour effects its screen shows it in (#1512); <see cref="PictureShading.Standard"/> where the screen
/// shows no effect on it.
/// </param>
public readonly partial record struct PlacedPlanePicture(SpriteSheetFrame Picture, Offset16<PlanePixels> Corner, PictureShading Shading)
{
}
