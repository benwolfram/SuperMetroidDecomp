using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.Tests;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The weapon readout (<see cref="WeaponReadout"/>): its parts centre in its column, its meter's sections fill the
/// column, a count climbs and empties as it should, and the last shot's nought shows before the beam does.
/// </summary>
public sealed class WeaponReadoutChecks
{
    private static readonly string[] Ring = ["", Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Equipment.XrayScope];

    private static ReadoutInput Input(string selected, int missiles, int capacity = 50, int firings = 0, int powerBombs = 0) => new(
        selected, Ring, new Dictionary<string, (int, int)> { [Amounts.Missiles] = (missiles, capacity), [Amounts.SuperMissiles] = (5, 10), [Amounts.PowerBombs] = (powerBombs, 5) },
        "power", (firings, Arsenal.Missile), -1, false, false);

    [Check]
    public void EveryCountCentresInTheColumn()
    {
        for (int slots = 1; slots <= 3; slots++)
            Expect.Equal(WeaponReadoutRules.Column, 2 * WeaponReadoutRules.FiguresFrom(slots) + slots * WeaponReadoutRules.FigurePitch - 1);
        Expect.Equal(3, WeaponReadoutRules.Slots(7, 230));
        Expect.Equal(2, WeaponReadoutRules.Slots(7, 50));
        Expect.Equal(3, WeaponReadoutRules.Slots(1500, 5000));
    }

    [Check]
    public void TheMeterHasAtMostEightSectionsAndFillsTheColumn()
    {
        foreach (int capacity in new[] { 5, 10, 40, 45, 100, 230, 400, 401, 999, 5000 })
        {
            (int From, int Width)[] sections = WeaponReadoutRules.Sections(capacity);
            Expect.True(sections.Length is >= 1 and <= WeaponReadoutRules.MostSections);
            Expect.True(sections.All(section => section.Width > 0));
            Expect.Equal(0, sections[0].From);
            Expect.Equal(WeaponReadoutRules.Column, sections[^1].From + sections[^1].Width);
            for (int index = 1; index < sections.Length; index++)
                Expect.Equal(sections[index - 1].From + sections[index - 1].Width + 1, sections[index].From);
        }
        Expect.Equal(5, WeaponReadoutRules.PerSection(40));
        Expect.Equal(10, WeaponReadoutRules.PerSection(45));
        Expect.Equal(50, WeaponReadoutRules.PerSection(230));
    }

    [Check]
    public void ACountIsLowAtAQuarterAndEmptyAtNought()
    {
        Expect.Equal(WeaponReadoutRules.Level.Full, WeaponReadoutRules.LevelOf(13, 50));
        Expect.Equal(WeaponReadoutRules.Level.Low, WeaponReadoutRules.LevelOf(12, 50));
        Expect.Equal(WeaponReadoutRules.Level.Empty, WeaponReadoutRules.LevelOf(0, 50));
    }

    [Check]
    public void ColoursKeepToFiveBitsAChannel()
    {
        Color snapped = WeaponReadoutRules.Snap(Color.Color8(0xff, 0x5c, 0x6c));
        Expect.Equal(Color.Color8(0xff, 0x5a, 0x6b), snapped);
    }

    [Check]
    public void APickupClimbsToTheNewCount()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 10));
        readout.Step(Input(Amounts.Missiles, 15, 55));
        var shown = new List<int>();
        for (int update = 0; update < 20; update++)
        {
            readout.Step(Input(Amounts.Missiles, 15, 55));
            shown.Add(readout.ShownCount(Amounts.Missiles));
        }
        Expect.True(shown[0] < 15);
        Expect.True(shown.Zip(shown.Skip(1)).All(pair => pair.First <= pair.Second));
        Expect.Equal(15, shown[^1]);
    }

    [Check]
    public void TheLastShotsNoughtShowsBeforeTheBeam()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 1));
        // The last missile fires and the game puts missiles away at once.
        ReadoutCues cues = readout.Step(Input("", 0, firings: 1));
        Expect.True(cues.HasFlag(ReadoutCues.Emptied));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        for (int update = 1; update < WeaponReadout.PutAwayUpdates; update++)
            readout.Step(Input("", 0, firings: 1));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        readout.Step(Input("", 0, firings: 1));
        Expect.Equal("", readout.Shown);
    }

    [Check]
    public void ASelectWhileTheNoughtShowsIsShownAtOnce()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 1));
        readout.Step(Input("", 0, firings: 1));
        readout.Step(Input("", 0, firings: 1));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        readout.Step(Input(Amounts.SuperMissiles, 0, firings: 1));
        Expect.Equal(Amounts.SuperMissiles, readout.Shown);
    }

    [Check]
    public void TheBeamsColumnIsDrawnSymmetrically()
    {
        var readout = new WeaponReadout();
        readout.Step(Input("", 20, powerBombs: 3));
        readout.Step(Input("", 20, powerBombs: 3));
        readout.Paint();
        PixelSheet sheet = readout.Sheet;
        int drawn = 0;
        for (int y = 0; y < sheet.Height; y++)
        {
            for (int x = 0; x < sheet.Width; x++)
            {
                Expect.Equal(sheet.At(x, y) is null, sheet.At(sheet.Width - 1 - x, y) is null);
                drawn += sheet.At(x, y) is null ? 0 : 1;
            }
        }
        Expect.True(drawn > 100);
    }

    [Check]
    public void ItIsShownAtTwiceItsSizeWithNoEdgeOfItsOwn()
    {
        // Its edge is the HUD light's, as the rest of the HUD's: drawn on its own it would be a black plate.
        var sheet = new PixelSheet(5, 5, 2);
        sheet.Fill(2, 2, 1, 1, Colors.White);
        Image shown = sheet.Picture();
        Expect.Equal(new Vector2I(10, 10), shown.GetSize());
        Expect.Equal(Colors.White, shown.GetPixel(4, 4));
        Expect.Equal(Colors.White, shown.GetPixel(5, 5));
        Expect.Equal(0f, shown.GetPixel(3, 4).A);
        Expect.Equal(0f, shown.GetPixel(6, 5).A);
    }

    [Check]
    public void AnEmptyItemsDotIsHollowAndTheShownOneLit()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 20));
        readout.Paint();
        PixelSheet sheet = readout.Sheet;
        int left = WeaponReadout.Margin + WeaponReadoutRules.DotsFrom(Ring.Length), bottom = WeaponReadout.Margin + WeaponReadoutRules.Height;
        Expect.Equal(WeaponReadoutRules.Snap(WeaponReadout.ItemColours[Amounts.Missiles]), sheet.At(left + 3, bottom - 1));
        // Power bombs, the fourth, have none: their dot is hollow at its bottom right.
        Expect.True(sheet.At(left + 9, bottom - 2) is not null);
        Expect.True(sheet.At(left + 10, bottom - 1) is null);
    }

    [Check]
    public void LargeIsDrawnTwiceTheSizeOfSmall()
    {
        Vector2I small = new WeaponReadout(PlayerSettings.ReadoutScaleOf(PlayerSettings.SmallReadout)).Sheet.Picture().GetSize();
        Vector2I large = new WeaponReadout(PlayerSettings.ReadoutScaleOf(PlayerSettings.LargeReadout)).Sheet.Picture().GetSize();
        Expect.Equal(new Vector2I(WeaponReadoutRules.Column + 2 * WeaponReadout.Margin, WeaponReadoutRules.Height + 2 * WeaponReadout.Margin), small);
        Expect.Equal(small * 2, large);
    }

    /// <summary>
    /// In FLOATING the HUD shows the readout at the size WEAPON sets, LARGE twice SMALL and inside the screen, and with
    /// WEAPON OFF no readout but the strip's own items; in CLASSIC no readout whatever WEAPON is.
    /// </summary>
    [Check]
    public void TheHudShowsTheReadoutAsWeaponIsSetAndTheStripsItemsWhileItIsOff()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("readout", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        Dictionary<string, string> layer = play.Session.Options.Settings;

        (bool Readout, Vector2 Size, bool Items) Shown(string style, string weapon)
        {
            PlayerSettings.HudStyle.Set(layer, style);
            PlayerSettings.Weapon.Set(layer, weapon);
            play.Steps(2);
            var readout = hud.GetNode<Control>("ReadoutControl");
            if (readout.Visible)
                Expect.True(readout.Position.X >= 0 && readout.Position.Y >= 0 && readout.Position.X + readout.Size.X <= play.Session.Shown.Size.X
                    && readout.Position.Y + readout.Size.Y <= play.Session.Shown.Size.Y, $"the readout at {readout.Position} is inside the screen");
            return (readout.Visible, readout.Size, hud.GetNode<Control>($"{Amounts.Missiles}Control").Visible);
        }

        (bool Readout, Vector2 Size, bool Items) small = Shown(PlayerSettings.FloatingHud, PlayerSettings.SmallReadout);
        Expect.True(small.Readout && !small.Items, "SMALL shows the readout and not the strip's items");
        Expect.Equal(new Vector2(WeaponReadoutRules.Column, WeaponReadoutRules.Height), small.Size);
        (bool Readout, Vector2 Size, bool Items) large = Shown(PlayerSettings.FloatingHud, PlayerSettings.LargeReadout);
        Expect.True(large.Readout && !large.Items, "LARGE shows the readout and not the strip's items");
        Expect.Equal(small.Size * 2, large.Size);
        (bool Readout, Vector2 _, bool Items) off = Shown(PlayerSettings.FloatingHud, PlayerSettings.NoReadout);
        Expect.True(!off.Readout && off.Items, "OFF shows the strip's items and no readout");
        (bool Readout, Vector2 _, bool Items) classic = Shown(PlayerSettings.ClassicHud, PlayerSettings.LargeReadout);
        Expect.True(!classic.Readout && classic.Items, "CLASSIC shows the strip's items and no readout");
    }

    [Check]
    public void TheEnergyFiguresFlashAtAHitAloneNotAtEnergyLostAnyOtherWay()
    {
        var steady = new EnergyReadout();
        steady.Paint(80, 1);
        byte[] still = steady.Sheet.Picture().GetData();

        var drained = new EnergyReadout();
        drained.Paint(99, 1);
        drained.Paint(80, 1);
        Expect.True(still.AsSpan().SequenceEqual(drained.Sheet.Picture().GetData()), "energy drained shows no flash");

        var hit = new EnergyReadout();
        hit.Paint(99, 1);
        hit.Paint(80, 1, hit: true);
        Expect.False(still.AsSpan().SequenceEqual(hit.Sheet.Picture().GetData()), "a hit flashes the figures");
    }

    /// <summary>
    /// In FLOATING the escape's countdown is in place from its first frame: at the top of the display's middle with the
    /// readout shown, at either size, and with WEAPON OFF, whose items lie there, clear of them and under the map.
    /// </summary>
    [Check]
    public void TheCountdownIsClearOfTheStripsItemsWhateverWeaponIsSet()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("countdown", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        Dictionary<string, string> layer = play.Session.Options.Settings;
        play.Session.Service<Escape>().Begin(18000);

        Vector2 Placed(string weapon)
        {
            PlayerSettings.HudStyle.Set(layer, PlayerSettings.FloatingHud);
            PlayerSettings.Weapon.Set(layer, weapon);
            play.Steps(2);
            Node2D timer = hud.FindChild("Timer", true, false) as Node2D ?? throw new CheckFailedException("The HUD shows no countdown.");
            Expect.True(timer.IsVisibleInTree(), $"the countdown shows with WEAPON {weapon}");
            return timer.Position;
        }

        float middle = play.Session.Shown.Size.X / 2f - play.Session.Shown.Margin.X;
        Vector2 small = Placed(PlayerSettings.SmallReadout);
        Expect.Equal(middle, small.X);
        Expect.Equal(small, Placed(PlayerSettings.LargeReadout));
        // With WEAPON OFF its area, from 20 pixels above its place, lies under the strip's items and the map, its light
        // (6 pixels larger) clear of theirs.
        Vector2 off = Placed(PlayerSettings.NoReadout);
        Control missiles = hud.GetNode<Control>($"{Amounts.Missiles}Control");
        Expect.True(missiles.Visible, "WEAPON OFF shows the strip's items");
        Expect.True(off.Y - 20 - 6 >= 32 + 6, $"the countdown at {off} lies under the strip");
        Expect.True(off.X > middle, $"the countdown at {off} lies toward the map");
    }

    [Check]
    public void TheReservesStandBesideTheEnergyFillingFromTheBottomWithAutoWhileTheyRefill()
    {
        var readout = new EnergyReadout();
        PixelSheet sheet = readout.Sheet;
        int x = EnergyReadout.ReservesFrom - EnergyReadout.Corner.X, bottom = 30 - EnergyReadout.Corner.Y - 1;
        // 250 of 300: two squares full, the third half full, from its bottom, hollow above.
        readout.Paint(99, 2, reserve: 250, reserveTanks: 3, auto: true);
        Color amber = sheet.At(x + 2, bottom - 2) ?? throw new InvalidOperationException("The first reserve square is not drawn.");
        Expect.Equal(amber, sheet.At(x + 6 + 2, bottom - 2));
        Expect.Equal(amber, sheet.At(x + 12 + 2, bottom));
        Expect.Equal(amber, sheet.At(x + 12 + 2, bottom - 2));
        Expect.True(sheet.At(x + 12 + 2, bottom - 3) is null);
        Expect.True(sheet.At(x + 12 + 2, bottom - 4) is not null);
        // AUTO follows the last square while they refill by themselves, and is gone while they do not.
        int auto = x + 18 + 1;
        Expect.Equal(amber, sheet.At(auto + 1, bottom - 4));
        // Empty, AUTO is dimmed: they will not save her.
        readout.Paint(99, 2, reserve: 0, reserveTanks: 3, auto: true);
        Expect.True(sheet.At(auto + 1, bottom - 4) is { } dim && dim != amber);
        readout.Paint(99, 2, reserve: 250, reserveTanks: 3, auto: false);
        Expect.True(sheet.At(auto + 1, bottom - 4) is null);
        // With no reserve tanks nothing stands there.
        readout.Paint(99, 2);
        Expect.True(sheet.At(x + 2, bottom - 2) is null);
    }
}
