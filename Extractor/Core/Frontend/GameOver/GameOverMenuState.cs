using SuperMetroid.Core.Frontend.Artwork;
using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rendering;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Frontend.GameOver.Artwork;

namespace SuperMetroid.Core.Frontend.GameOver;

/// <summary>The game-over prompt.</summary>
public sealed partial class GameOverMenuState : IMenuFrontendScreen, IComposedFrontendScene<LayeredScene>
{
    /// <summary>The sound of one of the Baby's cries.</summary>
    internal static SoundEffectId CrySound(GameOverBabySound sound) => CrySounds[sound];

    /// <summary>The sound of each of the Baby's cries.</summary>
    private static IdentityTable<GameOverBabySound, SoundEffectId> CrySounds { get; } = new(new Dictionary<GameOverBabySound, SoundEffectId>
    {
        [GameOverBabySound.HighCry] = GameOverMenuDefinitions.HighCry,
        [GameOverBabySound.HitchedCry] = GameOverMenuDefinitions.HitchedCry,
        [GameOverBabySound.LowCry] = GameOverMenuDefinitions.LowCry,
    });
}
