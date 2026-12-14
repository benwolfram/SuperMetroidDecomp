using Engine.Actors;
using Engine.Core;
using Engine.Ui;
using Engine.World;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun straight in play, in the stand-in room of <see cref="StandInPauseAssets"/>, for a check to pause and
/// walk the real pause screen: no ROM and no extracted assets. The room is built rather than loaded, the player is the
/// engine's stand-in, whose inventory the pause screen shows as it shows Samus's, and the strip across the top of play
/// is not shown, the pause screen being drawn as it is where play shows none.
/// </summary>
public partial class PauseGame : SuperMetroid
{
    /// <summary>The game as the project defines it, its world the stand-in room alone, begun in play there.</summary>
    public static PauseGame Of()
    {
        PauseGame game = Hosting<PauseGame>(ProjectDefinition.Loaded);
        game.Rooms = [StandInPauseAssets.RoomScene];
        (game.FirstRoom, game.FirstEntryPoint) = (StandInPauseAssets.RoomScene, StandInPauseAssets.Start);
        return game;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => new PlayingMode(StandInPauseAssets.RoomScene, StandInPauseAssets.Start);

    /// <inheritdoc/>
    public override Room CreateRoom(string scenePath, Engine.Content.ContentLibrary content) =>
        scenePath == StandInPauseAssets.RoomScene ? StandInPauseAssets.Room() : throw new InvalidOperationException($"The pause walk has no room \"{scenePath}\".");

    /// <inheritdoc/>
    public override Player CreatePlayer() => new Engine.Tests.Core.StandInPlayer();

    /// <inheritdoc/>
    public override GameHud? CreateHud() => null;

    /// <inheritdoc/>
    /// <remarks>As the game's, but for the way away from a wall that Samus's own touch controls hold, which the stand-in has none of.</remarks>
    public override Engine.Input.GameInput InputOfPlay(GameSession session, Engine.Input.GameInput input) => Settings.ControlStyle.Interprets(session, input);

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
