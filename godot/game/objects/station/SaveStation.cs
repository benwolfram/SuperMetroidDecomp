using Engine.Actors;
using Engine.World.Objects;
using Game.Settings;

namespace Game;

/// <summary>
/// A save station: a station that saves the game. In hard mode it refills Samus before it asks to save, as VARIA's
/// refill does (#3038, <see cref="HardModeRules.SaveRefill"/>); otherwise it asks at once, as the cartridge's does.
/// </summary>
public partial class SaveStation : Station
{
    /// <inheritdoc/>
    protected override IStationPrelude? PreludeFor(Player player) =>
        HardModeRules.Holds(Room.Session) ? new HardModeRules.SaveRefill(player) : null;
}
