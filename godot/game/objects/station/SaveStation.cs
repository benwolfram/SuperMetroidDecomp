using Engine.Actors;
using Engine.World.Objects;
using Game.Settings;

namespace Game;

/// <summary>
/// A save station: a station that saves the game. On a difficulty that refills her it does so before it asks to save,
/// as VARIA's hard mode does (#3038, <see cref="Difficulty.SaveStationPrelude"/>); otherwise it asks at once, as the
/// cartridge's does.
/// </summary>
public partial class SaveStation : Station
{
    /// <inheritdoc/>
    protected override IStationPrelude? PreludeFor(Player player) =>
        Difficulty.SaveStationPrelude(Room.Session, (Samus)player);
}
