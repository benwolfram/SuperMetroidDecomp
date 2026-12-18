using System.Collections.Immutable;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// Kraid's three eyes as they glow and fade after a hit (#1512, #1552), counted on the game's fade scale
/// (<see cref="FadeLevelColour"/>), the levels the game authored and steps them in.
/// </summary>
/// <remarks>
/// <para>
/// Gameplay behaviour reproduced: a glow raises each eye's red and green one level an update, a glow that starts mid-fade
/// starting from the levels the fade left, and has peaked on the update every red and green reaches full; the fade lowers
/// each red and green that differs from his health band's eyes one level an update, a channel at none wrapping to full,
/// and ends on the first update no channel differs. When the glow peaks ends his eye glow, and when the eyes show the
/// band's again starts his roar, so the levels, the wrap and both tests time the roar. A health colour update shows the
/// band's eyes at once.
/// </para>
/// <para>
/// Consulted on every update of Kraid's eye glow and of its fade, the two head behaviours his head's cues run after
/// a body hit, and set by his health colour updates during his enemy update. Evidence: the original glow and fade
/// routines step the eye colours' channels one level an update, test them for the peak and for the band's colours, and
/// wrap a channel decremented from none; the Kraid replays confirm the roar's timing.
/// </para>
/// <para>
/// A value Kraid's colours own; each operation gives the eyes after it.
/// </para>
/// </remarks>
public readonly partial struct KraidEyeGlow
{
    /// <summary>The eyes Kraid has.</summary>
    public const int Eyes = 3;
}
