using Engine.Configuration;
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
        new Dictionary<string, string> { [Amounts.Missiles] = Arsenal.Missile }, (firings, Arsenal.Missile), -1, false);

    /// <summary>What <paramref name="draw"/> draws, with the look the game's assets give the readouts.</summary>
    private static List<HudDrawing.Drawn> DrawnBy(Action<HudDrawing, ReadoutLook> draw)
    {
        var drawing = new HudDrawing { Edge = Colors.Black };
        draw(drawing, Look());
        return drawing.All;
    }

    private static ReadoutLook Look() => ReadoutLook.Read(Engine.Content.ContentLibrary.ForProject());

    private static bool Fills(List<HudDrawing.Drawn> drawn, int x, int y, Color colour) =>
        drawn.FindLast(each => each.Picture is null && each.Area.HasPoint(new Vector2I(x, y))).Colour == WeaponReadoutRules.Snap(colour);

    /// <summary>
    /// For a player who asked for less motion a count neither kicks at a shot nor shakes as it reaches nought: everything is
    /// drawn where it is at rest (#5152). Where the HUD moves it does.
    /// </summary>
    [Check]
    public void WithReducedMotionACountNeitherKicksNorShakes()
    {
        ReadoutLook look = Look();
        var calm = new WeaponReadout();
        calm.Step(Input(Amounts.Missiles, 0));
        calm.Step(Input(Amounts.Missiles, 0));
        var emptied = new WeaponReadout();
        emptied.Step(Input(Amounts.Missiles, 1));
        emptied.Step(Input(Amounts.Missiles, 0, firings: 1));
        Expect.Equal(Places(calm, moves: false), Places(emptied, moves: false), "drawn where it rests");
        Expect.False(Places(calm, moves: true).SequenceEqual(Places(emptied, moves: true)), "where the HUD moves, it kicks and shakes");

        string Places(WeaponReadout readout, bool moves) =>
            string.Join(" ", DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves)).Where(drawn => drawn.Picture is not null).Select(drawn => drawn.Area));
    }

    /// <summary>An item's meter shows it in use as its data says: from the left as the grapple beam's line runs out, from the middle as the X-ray's cone opens (#5160).</summary>
    [Check]
    public void AnItemsMeterLightsAsItsDataSays()
    {
        ReadoutLook look = Look();
        Expect.Equal(ReadoutMeterData.Left, look.MeterOf(Equipment.GrappleBeam)?.From, "the grapple beam's meter lights from the left");
        Expect.Equal(ReadoutMeterData.Middle, look.MeterOf(Equipment.XrayScope)?.From, "the X-ray scope's meter lights from the middle");
        foreach ((string item, int lit) in new[] { (Equipment.GrappleBeam, 0), (Equipment.XrayScope, WeaponReadoutRules.Column / 2) })
        {
            var readout = new WeaponReadout();
            ReadoutInput resting = Input(item, 10) with { InUse = false };
            readout.Step(resting);
            readout.Step(resting with { InUse = true });
            readout.Step(resting with { InUse = true });
            List<HudDrawing.Drawn> drawn = DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves: true));
            int top = WeaponReadoutRules.Height - 8;
            Expect.True(Fills(drawn, lit, top, WeaponReadoutRules.Mix(look.ColourOf(item, _ => false), Colors.White, 0.45f)), $"{item}'s meter is lit from where its data says");
            Expect.False(Fills(drawn, WeaponReadoutRules.Column - 1, top, WeaponReadoutRules.Mix(look.ColourOf(item, _ => false), Colors.White, 0.45f)), $"{item}'s meter is not yet lit to its right edge");
        }
    }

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
        readout.Step(Input("", 0, firings: 1));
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
    public void AnEmptyItemsDotIsHollowAndTheShownOneLit()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 20));
        ReadoutLook look = Look();
        List<HudDrawing.Drawn> drawn = DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves: true));
        int left = WeaponReadoutRules.DotsFrom(Ring.Length), bottom = WeaponReadoutRules.Height;
        Expect.True(Fills(drawn, left + 3, bottom - 1, look.ColourOf(Amounts.Missiles, _ => false)), "the missiles' dot is lit");
        // Power bombs, the fourth, have none: their dot is hollow at its bottom right.
        Expect.True(Fills(drawn, left + 9, bottom - 2, new Color(look.Data.EmptyDot)), "the power bombs' dot is an empty one's");
        Expect.False(drawn.Exists(each => each.Area.HasPoint(new Vector2I(left + 10, bottom - 1))), "and hollow");
    }

    [Check]
    public void LargeIsDrawnTwiceTheSizeOfSmall()
    {
        var readout = new WeaponReadout();
        readout.Step(Input(Amounts.Missiles, 20));
        List<HudDrawing.Drawn> Sized(ReadoutSize weapon) => DrawnBy((on, look) => readout.Draw(on, look, Vector2I.Zero, new DisplaySettings { WeaponReadout = weapon }.ReadoutScale, _ => false, moves: true));
        List<HudDrawing.Drawn> small = Sized(ReadoutSize.Small), large = Sized(ReadoutSize.Large);
        Expect.Equal(small.Count, large.Count);
        Expect.True(small.Zip(large).All(pair => pair.Second.Area == new Rect2I(pair.First.Area.Position * 2, pair.First.Area.Size * 2)), "each thing drawn is twice as large and twice as far");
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
        (bool Readout, Vector2 Size, bool Items) Shown(HudStyle style, ReadoutSize weapon, WeaponSelectStyle select = WeaponSelectStyle.Modern)
        {
            play.Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = style, WeaponReadout = weapon, WeaponSelect = select });
            play.Steps(2);
            var readout = hud.GetNode<Control>("ReadoutControl");
            if (readout.Visible)
                Expect.True(readout.Position.X >= 0 && readout.Position.Y >= 0 && readout.Position.X + readout.Size.X <= play.Session.Shown.Size.X
                    && readout.Position.Y + readout.Size.Y <= play.Session.Shown.Size.Y, $"the readout at {readout.Position} is inside the screen");
            return (readout.Visible, readout.Size, hud.GetNode<Control>($"{Amounts.Missiles}Control").Visible);
        }

        (bool Readout, Vector2 Size, bool Items) small = Shown(HudStyle.Floating, ReadoutSize.Small);
        Expect.True(small.Readout && !small.Items, "SMALL shows the readout and not the strip's items");
        Expect.Equal(new Vector2(WeaponReadoutRules.Column, WeaponReadoutRules.Height), small.Size);
        (bool Readout, Vector2 Size, bool Items) large = Shown(HudStyle.Floating, ReadoutSize.Large);
        Expect.True(large.Readout && !large.Items, "LARGE shows the readout and not the strip's items");
        Expect.Equal(small.Size * 2, large.Size);
        (bool Readout, Vector2 _, bool Items) off = Shown(HudStyle.Floating, ReadoutSize.Small, WeaponSelectStyle.Classic);
        Expect.True(!off.Readout && off.Items, "WEAPON SELECT CLASSIC shows the strip's items and no readout");
        (bool Readout, Vector2 _, bool Items) classic = Shown(HudStyle.Classic, ReadoutSize.Large);
        Expect.True(!classic.Readout && classic.Items, "CLASSIC shows the strip's items and no readout");
    }

    [Check]
    public void TheEnergyFiguresFlashAtAHitAlone()
    {
        ReadoutLook look = Look();
        var readout = new EnergyReadout();
        readout.Step(hit: false);
        Expect.Equal(Colors.White, readout.FiguresColour(look));
        readout.Step(hit: true);
        Expect.True(readout.FiguresColour(look) != Colors.White, "a hit flashes the figures");
        for (int update = 0; update < 30; update++)
            readout.Step(hit: false);
        Expect.Equal(Colors.White, readout.FiguresColour(look));
    }

    /// <summary>Her energy's leading nought is dimmed, as a count's is; at nought (200 of 299) both noughts are lit.</summary>
    [Check]
    public void OnlyALeadingNoughtOfTheEnergyIsDimmed()
    {
        ReadoutLook look = Look();
        var readout = new EnergyReadout();
        readout.Step(hit: false);
        Color Tens(int energy) => DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, energy, 2, 0, 0, false))
            // Tanks are filled squares; the first picture is the tens figure.
            .Find(each => each.Picture is not null).Colour;
        Color white = WeaponReadoutRules.Snap(Colors.White);
        Expect.True(Tens(205) != white, "205 dims its leading nought");
        Expect.Equal(white, Tens(200));
        Expect.Equal(white, Tens(250));
    }

    /// <summary>The readout steps through what Select does, in the game's own order, and draws every one of them.</summary>
    [Check]
    public void EverythingSelectStepsThroughHasALook()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("looks", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        ReadoutLook look = Look();
        foreach (string item in ((IHoldsItems)play.Samus).HandItems.Keys)
            Expect.True(look.PictureOf(item, true, _ => false).GetWidth() > 0 && look.ColourOf(item, _ => false).A == 1, $"{item} has its pictures and colour");
    }

    /// <summary>
    /// In VISOR the escape's countdown is in place from its first frame: at the top of the display's middle with the
    /// readout shown, at either size, and with WEAPON SELECT CLASSIC, whose items lie there, clear of them and under the map.
    /// </summary>
    [Check]
    public void TheCountdownIsClearOfTheStripsItemsWhateverWeaponIsSet()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("countdown", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        play.Session.Service<Escape>().Begin(18000);

        Vector2 Placed(ReadoutSize weapon, WeaponSelectStyle select = WeaponSelectStyle.Modern)
        {
            play.Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = HudStyle.Visor, WeaponReadout = weapon, WeaponSelect = select });
            play.Steps(2);
            Node2D timer = hud.FindChild("Timer", true, false) as Node2D ?? throw new CheckFailedException("The HUD shows no countdown.");
            Expect.True(timer.IsVisibleInTree(), $"the countdown shows with WEAPON {weapon}");
            return timer.Position;
        }

        float middle = play.Session.Shown.Size.X / 2f - play.Session.Shown.Margin.X;
        Vector2 small = Placed(ReadoutSize.Small);
        Expect.Equal(middle, small.X);
        Expect.Equal(small, Placed(ReadoutSize.Large));
        // With WEAPON SELECT CLASSIC its area, from 20 pixels above its place, lies under the strip's items and the map, its
        // light (6 pixels larger) clear of theirs.
        Vector2 off = Placed(ReadoutSize.Small, WeaponSelectStyle.Classic);
        Control missiles = hud.GetNode<Control>($"{Amounts.Missiles}Control");
        Expect.True(missiles.Visible, "WEAPON SELECT CLASSIC shows the strip's items");
        Expect.True(off.Y - 20 - 6 >= 32 + 6, $"the countdown at {off} lies under the strip");
        Expect.True(off.X > middle, $"the countdown at {off} lies toward the map");
    }

    /// <summary>
    /// WEAPON SELECT MODERN, the default, shows the weapon readout in place of the strip's items on the FLOATING HUD;
    /// CLASSIC shows the strip's items in the top row and no readout, whatever WEAPON's size (#5308, #5324).
    /// </summary>
    [Check]
    public void WeaponSelectClassicShowsTheStripsItemsInPlaceOfTheReadout()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("selector", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Rebirth.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        Expect.Equal(WeaponSelectStyle.Modern, play.Session.Configuration.Get<DisplaySettings>().WeaponSelect);
        bool ItemsShown(bool modern)
        {
            play.Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = HudStyle.Floating, WeaponReadout = ReadoutSize.Large, WeaponSelect = modern ? WeaponSelectStyle.Modern : WeaponSelectStyle.Classic });
            play.Steps(2);
            return hud.GetNode<Control>($"{Amounts.Missiles}Control").Visible;
        }

        Expect.False(ItemsShown(modern: true), "with WEAPON SELECT MODERN the readout shows the items, not the strip");
        Expect.True(ItemsShown(modern: false), "with CLASSIC the strip's items show");
        Expect.False(play.Session.Configuration.Get<DisplaySettings>().ShowsReadout, "with CLASSIC no readout is shown");
    }

    [Check]
    public void TheReservesStandBesideTheEnergyFillingFromTheBottomWithAutoWhileTheyRefill()
    {
        var readout = new EnergyReadout();
        ReadoutLook look = Look();
        Color amber = new(look.Data.Reserve);
        Texture2D auto = look.Picture(look.Data.Auto);
        List<HudDrawing.Drawn> Drawn(int reserve, int tanks, bool refills) => DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 99, 2, reserve, tanks, refills));
        ReadoutEnergyData at = look.Data.Energy;
        int x = at.ReservesX + 2, foot = at.ReservesY + 4;
        // 250 of 300: two squares full, the third half full, from its bottom, hollow above.
        List<HudDrawing.Drawn> drawn = Drawn(250, 3, refills: true);
        Expect.True(Fills(drawn, x, foot - 2, amber) && Fills(drawn, x + at.Pitch, foot - 2, amber), "two squares are full");
        Expect.True(Fills(drawn, x + 2 * at.Pitch, foot - 2, amber) && !Fills(drawn, x + 2 * at.Pitch, foot - 3, amber), "the third is half full from its foot");
        // AUTO follows the last square while they refill by themselves, dimmed while they are empty, and is gone while they do not.
        Expect.Equal(WeaponReadoutRules.Snap(amber), drawn.Find(each => each.Picture == auto).Colour);
        Expect.True(Drawn(0, 3, refills: true).Find(each => each.Picture == auto).Colour != WeaponReadoutRules.Snap(amber), "empty, AUTO is dimmed");
        Expect.False(Drawn(250, 3, refills: false).Exists(each => each.Picture == auto), "AUTO is gone while they do not refill");
        Expect.False(Drawn(0, 0, refills: false).Exists(each => each.Area.HasPoint(new Vector2I(x, at.ReservesY))), "with no reserve tanks nothing stands there");
    }
}
