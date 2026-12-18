using Engine.Core;

namespace Game.Compatibility;

/// <summary>
/// One count that three of Samus's sequences keep in the same word on the cartridge: a crystal flash counts down on it
/// the drains it has left of the kind of ammunition it is taking, a grip she struggles out of, as Draygon's claws are,
/// counts her struggles on it, and the light that puts a suit on her keeps its stage there. A flash a suit's collecting
/// holds off resumes with the count the light left: nought, so its first drain ends the kind it is on. A flash starts its countdown afresh and a grip clears the count as it seizes her,
/// but each then goes on from whatever the count holds: a flash she begins in Draygon's grip has its countdown held
/// off by each struggle, and so drains on past the kind of ammunition it is taking, and the struggles of a grip read
/// a countdown that a drain has wrapped past nought as far below what frees her.
/// </summary>
/// <remarks>
/// The count is a word of sixteen bits, wrapping both ways. The countdown has run out once a drain leaves it at nought
/// or below, read with its sign; the struggles reach what frees her by the sign of their difference from it, so a
/// count far past it reads as short of it. The count is the game's, and starts over with each game begun, as a new
/// Samus's does.
/// </remarks>
public sealed class EscapeAndDrainCount : ISessionService
{
    /// <summary>The largest the word holds, and the mask that wraps it.</summary>
    private const int Word = 0xFFFF;

    /// <summary>Half the word: a count that much past another or more reads with its sign as behind it.</summary>
    private const int Half = 0x8000;

    /// <summary>The count, 0 through 65535.</summary>
    private int _count;

    /// <summary>The count kept for <paramref name="session"/>.</summary>
    public static EscapeAndDrainCount Of(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Service<EscapeAndDrainCount>();
    }

    /// <summary>Starts a crystal flash's countdown of the drains left of a kind of its ammunition.</summary>
    public void StartDrainCountdown(int drains)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(drains);
        _count = drains & Word;
    }

    /// <summary>Counts one drain down, wrapping past nought, and says whether the countdown has run out: at nought or below.</summary>
    public bool CountDrain()
    {
        _count = (_count - 1) & Word;
        return _count == 0 || _count >= Half;
    }

    /// <summary>Puts the count at the stage <paramref name="stage"/> of the light that puts a suit on her.</summary>
    public void TakeSuitLightStage(int stage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stage);
        _count = stage & Word;
    }

    /// <summary>Clears the count, as a grip does as it seizes her.</summary>
    public void ClearStruggles() => _count = 0;

    /// <summary>Counts one struggle, wrapping past the most the word holds.</summary>
    public void CountStruggle() => _count = (_count + 1) & Word;

    /// <summary>Whether the struggles have reached <paramref name="target"/>, read by the sign of their difference from it.</summary>
    public bool StrugglesReach(int target) => ((_count - target) & Word) < Half;

    /// <inheritdoc/>
    public void BeginAgain() => _count = 0;

    /// <summary>It has nothing to do in play.</summary>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
