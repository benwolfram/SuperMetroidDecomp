using Engine.Core;
using Engine.Input;

namespace Game;

/// <summary>
/// The Spacetime Beam gathering (#4623, the owner's design): from the press everything stops, play held beneath where
/// it stood and none of it stepped, while space tears about Samus (<see cref="SpacetimePinch"/>). The tear grows over a
/// second, which always plays out whole, and the warp waits for that second and for the beam to be let go. Held on
/// with the Charge Beam on, it charges for the reset, the tear growing far bigger, until at three seconds from the
/// press the world resets; let go before then, it warps her.
/// </summary>
public partial class SpacetimeFold : GameMode
{
    /// <summary>How many updates the warp's gathering lasts from the press: a second.</summary>
    public const int GatherUpdates = 60;

    /// <summary>How many updates from the press a charge for the reset lasts: three seconds.</summary>
    public const int ChargeUpdates = 180;

    private readonly PlayingMode _playing;
    private readonly bool _resets;
    private readonly Func<GameMode> _warp;
    private readonly Func<GameMode> _reset;

    /// <summary>How many updates have played since the press, the press's own among them.</summary>
    private int _played = 1;

    /// <summary>Whether the beam has been let go since the press.</summary>
    private bool _letGo;

    /// <summary>
    /// The gathering over <paramref name="playing"/> from the update of the beam's press: once its second has played
    /// out and the beam is let go, <paramref name="warp"/> gives the warp; held to the charge's end where
    /// <paramref name="resets"/>, <paramref name="reset"/> gives the reset.
    /// </summary>
    public SpacetimeFold(PlayingMode playing, bool resets, Func<GameMode> warp, Func<GameMode> reset)
    {
        ArgumentNullException.ThrowIfNull(playing);
        ArgumentNullException.ThrowIfNull(warp);
        ArgumentNullException.ThrowIfNull(reset);
        _playing = playing;
        _resets = resets;
        _warp = warp;
        _reset = reset;
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <summary>How far the warp's gathering has come, from nought at the press to one at its second's end.</summary>
    public float Gathered => Math.Min(1f, (float)_played / GatherUpdates);

    /// <summary>How far the charge for the reset has come past the gathering, from nought to one at the reset.</summary>
    public float Charged => _resets ? Math.Clamp((float)(_played - GatherUpdates) / (ChargeUpdates - GatherUpdates), 0f, 1f) : 0f;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!input.IsHeld(GameAction.Attack))
            _letGo = true;

        // With no reset to charge for, the gathering stands at its end while the beam is held.
        if (_resets || _played < GatherUpdates)
            _played++;
        if (_played < GatherUpdates)
            return this;
        if (_letGo)
            return _warp();
        return _resets && _played >= ChargeUpdates ? _reset() : this;
    }
}
