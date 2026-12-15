using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Tests.World;
using Engine.World.Objects;
using Godot;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's save stations that refill her, as an option of the project's mod <c>redux</c>, SAVE REFILL:
/// Redux's patch puts the cartridge's "save?" question ($84:8CF1, at $84:AFEE in the save station's instructions)
/// behind a refill that holds her in the saving pose and fills her energy ($09C2) and reserve ($09D6) by five an update
/// and her Missiles, Super Missiles and Power Bombs by two ($A1:F40D), asking on the update that finds all of them
/// full, so the save written on a yes keeps them full; given in the save station's data.
/// </summary>
public sealed class ReduxSaveRefillChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>The project's mod of Super Metroid Redux, with its save refill on and its other options off.</summary>
    private static readonly ProjectMod Refill = new("redux", "save_refill");

    /// <summary>The project's mod of Super Metroid Redux, with its save refill off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_cooldown");

    /// <summary>Her five amounts, in the order the checks give them.</summary>
    private static readonly string[] Five =
        [Amounts.Energy, Amounts.ReserveEnergy, Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs];

    /// <summary>
    /// With the option Forgotten Highway's save station holds her and fills her energy by five an update from 20 to
    /// 299, the first fill on the update it takes her, as Redux's runs its first on the frame it poses her; it asks
    /// only once all five amounts are full, and the game saved on a yes keeps them full. Without it the station asks on
    /// the update it takes her, as the cartridge's does, and the game saved keeps them as low as they were.
    /// </summary>
    [Check]
    public void ReduxsSaveStationRefillsHerBeforeItSaves()
    {
        Use redux = UseSaveStation(Refill);
        Expect.False(redux.AskedAtOnce, "with the option the station does not ask on the update it takes her");
        Expect.Equal(string.Join(" ", Enumerable.Repeat(5, 54).Append(4)),
            string.Join(" ", redux.Rises.Where(rise => rise != 0)),
            "with the option her energy rises by five on each update after the one it takes her on, "
            + "the last no further than full");
        Expect.Equal("299 100 10 5 4", redux.AtAsking, "her amounts as the station asks, with the option");
        Expect.Equal("299 100 10 5 4", redux.Saved, "her amounts in the game saved, with the option");

        Use stock = UseSaveStation(Without);
        Expect.True(stock.AskedAtOnce, "without the option the station asks on the update it takes her");
        Expect.Equal("20 0 0 0 0", stock.AtAsking, "her amounts as the station asks, without the option");
        Expect.Equal("20 0 0 0 0", stock.Saved, "her amounts in the game saved, without the option");
    }

    /// <summary>
    /// A save station's data is a station's, but it refuses a refill station's keys: it fills only what it fills before
    /// it asks, so data that gives it amounts to refill or has it work for one who is full is refused as it is read.
    /// </summary>
    [Check]
    public void ASaveStationsDataRefusesARefillStationsKeys()
    {
        foreach ((string refills, string full) in new[] { ("[\"energy\"]", "false"), ("[]", "true") })
        {
            using var world = new StandInWorld(
                "................", "................", "................", "................", "................",
                "################").StartAt(100, 80);
            world.Assets.With("objects/save_station.json",
                $$"""{ "fills_before_asking": [], "refills": {{refills}}, "works_when_full": {{full}} }""");
            world.Place(new SaveStation
            {
                Name = "Save", DataFile = "objects/save_station.json", Kind = Station.Does.Saves,
                Size = new Vector2I(32, 48), WorkUpdates = 3,
            }, 84, 32);
            Expect.Throws<ContentException>(() => world.Setup(), $"refills {refills}, works_when_full {full}");
        }
    }

    /// <summary>What a use of the save station found: whether it asked at once, her energy's rise on each update it
    /// held her, and her amounts as it asked and in the game saved.</summary>
    private sealed record Use(bool AskedAtOnce, List<int> Rises, string AtAsking, string Saved);

    /// <summary>
    /// Has her stand still on Forgotten Highway's save station with <paramref name="mod"/> laid, with energy 20 of 299,
    /// an empty reserve of 100, no Missiles of 10, no Super Missiles of 5 and no Power Bombs of 4, until it asks to
    /// save; then answers yes, and reads the game saved.
    /// </summary>
    private static Use UseSaveStation(ProjectMod mod)
    {
        using var play = new GlitchPlay("res://game/rooms/maridia/forgotten_highway_save.tscn",
            PixelPosition.FromWhole(64, 140), Facing.Right, projectMods: [mod], tasSync: false);
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        foreach ((string amount, int capacity) in Five.Zip(new[] { 299, 100, 10, 5, 4 }))
            inventory.SetCapacity(amount, capacity);
        inventory.Lose(Amounts.Energy, inventory.Amount(Amounts.Energy) - 20);
        foreach (string amount in Five.Skip(1))
            inventory.Lose(amount, inventory.Amount(amount));
        string Now() => string.Join(" ", Five.Select(inventory.Amount));

        // The station stands at 120 across, 16 wide and 48 tall, on the floor at 176.
        samus.ChangeState(new StandingState());
        samus.Position = PixelPosition.FromWhole(128, 176 - samus.HalfHeight);
        var rises = new List<int>();
        bool held = false;
        for (int update = 1; update <= Most; update++)
        {
            int before = inventory.Amount(Amounts.Energy);
            play.Step();
            if (play.Session.Mode is not PlayingMode)
                return new Use(!held, rises, Now(), Answer(play));

            if (samus.State is UsingStationState)
            {
                if (held)
                    rises.Add(inventory.Amount(Amounts.Energy) - before);
                held = true;
            }
        }

        throw new CheckFailedException($"The save station did not ask within {Most} updates.");
    }

    /// <summary>Answers yes to the question asked, its first answer, and gives her five amounts in the game
    /// saved.</summary>
    private static string Answer(GlitchPlay play)
    {
        GameSession session = play.Session;
        for (int update = 1; update <= Most; update++)
        {
            // The box reads its buttons only every few updates: Confirm is held for eight and let go for eight.
            play.Step(update / 8 % 2 == 1 ? [GameAction.Confirm] : []);
            if (session.Saves.Has(session.Slot))
            {
                SaveData saved = session.Saves.Read(session.Slot);
                return string.Join(" ", Five.Select(amount => saved.Amounts.GetValueOrDefault(amount)));
            }
        }

        throw new CheckFailedException($"Nothing was saved within {Most} updates of the question.");
    }
}
