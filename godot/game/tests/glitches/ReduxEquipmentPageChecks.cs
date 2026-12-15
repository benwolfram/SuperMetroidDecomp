using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Equipment Page (#4806): the page shows the share of the world's items she has found,
/// in a box headed ITEMS above the supply box, as Redux's Equipment Percentage Display writes it into the page's tilemap
/// ($82:FA6A, from $82:8F6B): three figures, a stop and a tenth, then a percent sign, from the fifth cell of the page's
/// eighth row ($7E:39C8); nothing of it but the pause screen's data.
/// </summary>
public sealed class ReduxEquipmentPageChecks
{
    /// <summary>
    /// With 45 of the world's 100 places' items found, the option on shows <c>045.0%</c> from the page's cell (4, 7),
    /// shown a pixel higher as the page is, in its box from cell (2, 6); off, the page shows neither. The figures are
    /// those of the places found over the places there are, Redux's count of items picked up over its 100.
    /// </summary>
    [Check]
    public void TheEquipmentPageShowsTheShareOfItemsFoundWithTheOptionOn()
    {
        using (GlitchPlay on = Paused([new ProjectMod("redux", "equipment_page")], found: 45))
        {
            Expect.Equal(100, on.Session.Layout.Items.Count, "the places items lie");
            PixelText figures = Figures(on, "ItemsFound") ?? throw new CheckFailedException("The page shows no share of the items found.");
            Expect.Equal("045.0%", figures.Text, "the share of the items found");
            Expect.Equal(new Vector2(4 * 8, 7 * 8 - 1), figures.Position, "where the figures are written");
            Expect.True(Shows(on, "pause/pause_equipment_items_box.png", new Vector2(2 * 8, 6 * 8 - 1)), "the items' box is shown above the supply box");
        }

        using GlitchPlay off = Paused([new ProjectMod("redux")], found: 45);
        Expect.True(Figures(off, "ItemsFound") is null, "without the option the page shows no share of the items found");
        Expect.False(Shows(off, "pause/pause_equipment_items_box.png", new Vector2(2 * 8, 6 * 8 - 1)), "without the option no items' box is shown");
    }

    /// <summary>The share is written with its hundreds though there are none, and its tenths as the places found give them.</summary>
    [Check]
    public void TheShareOfItemsFoundIsWrittenInThreeFiguresAndATenth()
    {
        Expect.Equal("000.0%", PauseScreen.ItemsFoundFigures(0, 100));
        Expect.Equal("007.0%", PauseScreen.ItemsFoundFigures(7, 100));
        Expect.Equal("100.0%", PauseScreen.ItemsFoundFigures(100, 100));
        Expect.Equal("033.3%", PauseScreen.ItemsFoundFigures(1, 3));
    }

    /// <summary>
    /// Pauses in a room of floor alone with <paramref name="mods"/> laid and TAS SYNC off, the option being one that
    /// may change play, with the items of the first <paramref name="found"/> places found and <paramref name="playUpdates"/>
    /// updates played, and turns to the equipment page.
    /// </summary>
    internal static GlitchPlay Paused(ProjectMod[] mods, int found, long playUpdates = 0)
    {
        GlitchRoom room = GlitchRoom.Open("redux_equipment_page", 16, 16, (_, row) => row == 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: mods, tasSync: false);
        foreach (string place in play.Session.Layout.Items.Keys.Order(StringComparer.Ordinal).Take(found))
            play.Session.Progress.Record(place);
        play.Session.Progress.RestorePlayUpdates(playUpdates);
        play.Step(GameAction.Pause);
        // Up angled turns to the equipment page, which takes its presses once it has slid in.
        for (int update = 0, inUse = 0; inUse < 200; update++)
        {
            if (update == 2000)
                throw new CheckFailedException($"The pause screen did not come into use: {play.Session.Mode?.GetType().Name}, {(play.Session.Mode as PauseScreen)?.Doing}.");
            bool used = play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse };
            inUse += used ? 1 : 0;
            play.Step(used && inUse <= 40 ? [Game.Data.Actions.AngleUp] : []);
        }

        return play;
    }

    /// <summary>The figures named <paramref name="name"/> the equipment page writes; null where it writes none.</summary>
    internal static PixelText? Figures(GlitchPlay play, string name) =>
        ((PauseScreen)play.Session.Mode).FindChild(name, recursive: true, owned: false) as PixelText;

    /// <summary>Whether the equipment page shows the picture <paramref name="picture"/> with its corner at <paramref name="at"/>.</summary>
    internal static bool Shows(GlitchPlay play, string picture, Vector2 at)
    {
        Node equipment = ((PauseScreen)play.Session.Mode).FindChild("Equipment", recursive: true, owned: false)
            ?? throw new CheckFailedException("The pause screen shows no equipment page.");
        Texture2D shown = play.Session.Content.LoadTexture(picture);
        return equipment.FindChildren("*", nameof(Sprite2D), recursive: true, owned: false).OfType<Sprite2D>()
            .Any(sprite => sprite.Position == at && ReferenceEquals(sprite.Texture, shown));
    }
}
