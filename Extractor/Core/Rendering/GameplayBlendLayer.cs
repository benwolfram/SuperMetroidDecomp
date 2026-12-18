namespace SuperMetroid.Core.Rendering;

/// <summary>
/// Gameplay with a blend outside a window (#1514): outside the window the room shows the effect <c>Blend</c>
/// describes, with the layers <c>OverlayBehind</c> and <c>BackgroundBehind</c> place behind it. The X-ray scope's cone shows the room unblended inside it and blends the room outside it;
/// Phantoon's translucent body, Fireflea's darkness, the waterfall rooms and the spores blend everywhere, a closed window.
/// The paint belongs to the containing scene, and this layer also draws the unchanged HUD.
/// </summary>
public sealed partial record GameplayBlendLayer : DisplayLayer
{
}
