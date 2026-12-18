using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Escape.Artwork;

namespace SuperMetroid.Core.Gameplay;

/// <summary>
/// The extracted presentation content that gameplay reads: area maps, HUD and escape artwork, boss colours, room-FX
/// colour blends and Samus colour inputs. The frontend's complete presentation catalog supplies it.
/// </summary>
public interface IGameplayPresentationContent : IAreaMapSource
{
}
