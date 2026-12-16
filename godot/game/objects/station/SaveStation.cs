using Engine.Actors;
using Engine.World.Objects;
using Game.Settings;

namespace Game;

/// <summary>
/// A save station: a station that saves the game. In hard mode it refills Samus before it asks to save, as VARIA's
/// refill does (#3038, <see cref="HardModeRules.SaveRefill"/>); otherwise it asks at once, as the cartridge's does.
/// Through the escape of a randomizer game it does not work, as Map Rando has it: a game saved then would be taken up
/// with no countdown.
/// </summary>
public partial class SaveStation : Station
{
    /// <inheritdoc/>
    protected override bool CanBeUsed(Player player) => !Randomizer.RandomizerEscape.IsUnderWay(Room.Session) && base.CanBeUsed(player);

    /// <inheritdoc/>
    protected override IStationPrelude? PreludeFor(Player player) =>
        HardModeRules.Holds(Room.Session) ? new HardModeRules.SaveRefill((Samus)player) : null;
}
