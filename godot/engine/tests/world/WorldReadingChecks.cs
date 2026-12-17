using Engine.Tests.Core;
using Engine.World;

namespace Engine.Tests.World;

/// <summary>Checks of the world read from its rooms' scenes, at once or a few rooms an update ahead of play.</summary>
public sealed class WorldReadingChecks
{
    [Check]
    public void AGameOfNoRoomsHasAnEmptyWorld()
    {
        using var game = new StandInGame();
        var definition = new TwoRoomDefinition { Rooms = [] };
        WorldIndex index = WorldIndex.Of(definition, game.Session.Content);
        Expect.Equal(0, index.Exits.Count);
    }

    [Check]
    public void AWorldReadIsKeptUntilItsContentIsForgotten()
    {
        using var game = new StandInGame();
        var definition = new TwoRoomDefinition();
        WorldIndex first = WorldIndex.Of(definition, game.Session.Content);
        Expect.True(ReferenceEquals(first, WorldIndex.Of(definition, game.Session.Content)));
        WorldIndex.Forget(game.Session.Content);
        Expect.False(ReferenceEquals(first, WorldIndex.Of(definition, game.Session.Content)));
    }

    [Check]
    public void AWorldThatCannotBeReadIsNotReadAheadAgainButFailsWhereItIsAskedFor()
    {
        // Out of play, as the title is, so the world is not yet read.
        using var game = new StandInGame(() => new StandInMode());
        // Two rooms of one scene make no world.
        ((TwoRoomDefinition)game.Session.Definition).Rooms = ["a", "a"];
        for (int i = 0; i < 3; i++)
            game.Session.ReadWorldAhead(TimeSpan.FromSeconds(1));
        Expect.Throws<ArgumentException>(() => _ = game.Session.WorldIndex);
    }

    [Check]
    public void AWorldReadAheadIsReadFromTheRoomsAsTheyWereWhenReadingBegan()
    {
        using var game = new StandInGame(() => new StandInMode());
        var definition = (TwoRoomDefinition)game.Session.Definition;
        int rooms = definition.Rooms.Length;
        WorldIndex.Reading reading = WorldIndex.ReadingOf(definition, game.Session.Content);
        reading.Step(TimeSpan.Zero);
        // Rooms that would make no world, set as the world is read: they are not read into it.
        definition.Rooms = ["a", "a"];
        while (reading.Read is null)
            reading.Step(TimeSpan.MaxValue);
        Expect.Equal(rooms, reading.Read.Rooms.Count);
    }
}
