using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Gameplay;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// Gameplay composed whole: the backdrop, then the room's layers and the actors in <c>Order</c> (#1514). It must be
/// a scene's first layer; the HUD, the effect overlay and the glows are the scene's later layers. The background's scroll
/// may change line by line on either axis, as a described shape (#1468); its scrolls are scrolls, not rows already offset.
/// </summary>
public sealed partial record GameplaySceneLayer : DisplayLayer
{
}
