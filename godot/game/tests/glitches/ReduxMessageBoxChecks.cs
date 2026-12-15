using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's quicker item messages as an option of the project's mod <c>redux</c>, MESSAGE BOXES: how many
/// updates an item's message holds before a press closes it, given in each item's data.
/// </summary>
public sealed class ReduxMessageBoxChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its message boxes on and its other options off.</summary>
    private static readonly ProjectMod Quick = new("redux", "message_boxes");

    /// <summary>The project's mod of Super Metroid Redux, with its message boxes off.</summary>
    private static readonly ProjectMod Without = new("redux", "one_shot_doors");

    /// <summary>The cartridge's hold of an item's message ($85:8490 LDX #$0168).</summary>
    private const int CartridgeHold = 360;

    /// <summary>Redux's hold of it, the operand it writes at $85:8491.</summary>
    private const int ReduxHold = 32;

    /// <summary>
    /// Every item's message holds 32 updates with the option, as Redux's, and the cartridge's 360 without it; the
    /// fanfare is the cartridge's either way.
    /// </summary>
    [Check]
    public void EveryItemsMessageHoldsAsReduxs()
    {
        foreach ((ProjectMod mod, int hold) in new[] { (Quick, ReduxHold), (Without, CartridgeHold) })
        {
            using var play = new GlitchPlay("res://game/rooms/brinstar/morph_ball.tscn", PixelPosition.FromWhole(1360, 680), Facing.Right,
                projectMods: [mod], tasSync: false);
            GameSession session = play.Session;
            string[] items = [.. session.Content.DataNamesIn("items").Where(name => !name.EndsWith("_looks", StringComparison.Ordinal))];
            Expect.Equal(21, items.Length, $"the items {string.Join(", ", items)}");
            foreach (string item in items)
            {
                string file = $"items/{item}.json";
                ItemAnnouncement announced = session.Definition.AnnouncesItem(session, ItemType.Read(session.Content, file));
                Expect.Equal(hold, announced.MessageHoldUpdates, $"{file} {(mod == Quick ? "with" : "without")} the option");
                Expect.Equal("item_fanfare", announced.Fanfare, $"{file}'s fanfare");
            }
        }
    }

    /// <summary>
    /// Samus walks into the Morph Ball and holds jump from the update its message shows: with the option the message
    /// hands play back 328 updates sooner than without it, the difference between the cartridge's hold and Redux's.
    /// </summary>
    [Check]
    public void APressClosesAnItemsMessageSooner()
    {
        int redux = UpdatesShown(Quick);
        int stock = UpdatesShown(Without);
        Expect.True(stock > CartridgeHold, $"without the option the message shows {stock} updates, past the cartridge's hold");
        Expect.Equal(CartridgeHold - ReduxHold, stock - redux, $"the message shows {redux} updates with the option, {stock} without");
    }

    /// <summary>
    /// Takes the Morph Ball with <paramref name="mod"/> laid, holding jump from the update its message shows: how many
    /// updates the message is shown for.
    /// </summary>
    private static int UpdatesShown(ProjectMod mod)
    {
        using var play = new GlitchPlay("res://game/rooms/brinstar/morph_ball.tscn", PixelPosition.FromWhole(1360, 680), Facing.Right,
            projectMods: [mod], tasSync: false);
        Item ball = play.Room.Objects.OfType<Item>().Single(item => item.RememberedAs == "morph_ball_exposed_morph_ball");
        int x = ball.Position.X.Whole - 40;
        play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, ball.Position.Y.Whole / 16 - 2)), Facing.Right);
        play.Steps(2);
        for (int update = 0; update < 300 && play.Session.Mode is not MessageBoxMode; update++)
            play.Step(GameAction.Right);
        Expect.True(play.Session.Mode is MessageBoxMode, "the Morph Ball's message shows");

        int shown = 0;
        for (; shown < 1000 && play.Session.Mode is MessageBoxMode; shown++)
            play.Step(GameAction.Jump);
        Expect.True(play.Session.Mode is PlayingMode, "the message hands play back");
        return shown;
    }
}
