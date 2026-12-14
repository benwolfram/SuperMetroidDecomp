using Engine.Core;
using Engine.Ui;
using Engine.World;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun in play, Samus herself in the stand-in room of <see cref="StandInDeathAssets"/>, after the game is saved
/// at a station: for a check to let her die there and walk what follows, as the player meets it. No ROM and no
/// extracted assets: the room is built rather than loaded, Samus reads the stand-in data of hers, and the strip across
/// the top of play is not shown.
/// </summary>
public partial class DeathGame : SuperMetroid
{
    /// <summary>
    /// The game as the project defines it, the stand-in room added to its world, begun in play there once saved: the
    /// world's own rooms are where the map of where the game was saved finds the station.
    /// </summary>
    public static DeathGame Of()
    {
        DeathGame game = Hosting<DeathGame>(ProjectDefinition.Loaded);
        game.Rooms = [.. game.Rooms, StandInDeathAssets.RoomScene];
        (game.FirstRoom, game.FirstEntryPoint) = (StandInDeathAssets.RoomScene, StandInDeathAssets.Start);
        return game;
    }

    /// <inheritdoc/>
    /// <remarks>The game is saved at a station first, as the game over screen's yes leaves for the map of where it was.</remarks>
    public override GameMode CreateFirstMode() =>
        new SavedThen((StandInContinueAssets.StationRoom, StandInContinueAssets.Station), StandInContinueAssets.Explored,
            _ => new PlayingMode(StandInDeathAssets.RoomScene, StandInDeathAssets.Start));

    /// <inheritdoc/>
    public override Room CreateRoom(string scenePath, Engine.Content.ContentLibrary content) =>
        scenePath == StandInDeathAssets.RoomScene ? StandInDeathAssets.Room() : base.CreateRoom(scenePath, content);

    /// <inheritdoc/>
    public override GameHud? CreateHud() => null;

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
