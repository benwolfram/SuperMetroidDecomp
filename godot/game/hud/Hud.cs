using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The strip across the top of the screen during play: Samus's energy tanks and energy, her missiles, super missiles
/// and power bombs, which of her selectable things is selected, whether her reserves refill by themselves, the map
/// around where she is, and, during an escape, the countdown. It shows; it changes none of them. In the other styles
/// than CLASSIC her energy is drawn in the weapon readout's figures and what she carries in the weapon readout at the
/// bottom right (<see cref="WeaponReadout"/>), in place of the strip's icons and counts, unless WEAPON is OFF
/// (<see cref="PlayerSettings.Weapon"/>).
/// </summary>
/// <remarks>
/// Its data names its pictures and places. "template" is its background. "digits" and "ammo_digits" are ten pictures
/// each, nought to nine. "tank_full" and "tank_empty" are an energy tank, and "tank_places" where each of the
/// fourteen goes. "energy_at" is where the two digits of her energy go. "counters" gives, for "missiles",
/// "super_missiles" and "power_bombs", where its digits go ("x", "y"), how many "digits", and the "most_digits" it
/// widens to, a digit to the left, for a count that needs them. "max_counters" gives the same for the most she can
/// carry of each, VARIA's max ammo display (#3031), drawn in "max_digits" or, while it is what she has selected,
/// "selected_max_digits", ten pictures each. "icons" gives, for each of those three, "grapple_beam" and
/// "xray_scope", where it goes and its "picture" and "selected_picture".
/// "auto_reserve" gives where the reserves' sign goes and its "full" and "empty" pictures, and "cleared", shown when
/// she has reserves that do not refill by themselves; with the weapon readout shown the energy readout shows them. "minimap_at" is the top-left of the map, whose areas'
/// files are in "area_folder"; "minimap_backing" is the picture of a cell of it that shows nothing, which lies under
/// every cell, and is all that shows of the map in a room whose map is hidden. "timer" gives the countdown: its "label", the words written over it ("label_words"), the lettering of
/// its "figures", and where each lies from the countdown's place ("label_at", "minutes_at", "seconds_at",
/// "hundredths_at": the first of each pair of figures). Its child "Canvas" draws the pictures, its child "Timer" the
/// countdown's words and figures (#4829); its child "Minimap" is the map.
/// Its controls, which the pointer presses (#4627), are its parts: her energy's part of the strip pauses on the equipment
/// page, the map's part pauses as the pause button does, and each of her items' icons chooses that item.
/// </remarks>
public partial class Hud : GameHud
{
    private HudValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public HudValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private sealed record Counter(string Amount, Vector2I At, int Digits, int MostDigits);

    private sealed record Icon(string Selects, Vector2I At, string Picture, string SelectedPicture);

    /// <summary>How much energy a tank holds, how many tanks are shown, and how wide a digit is.</summary>
    private const int EnergyPerTank = 100, MostTanks = 14, DigitWidth = 8;

    /// <summary>How many cells of the map are shown, across and down, and how many updates its mark of where Samus is shows and hides for.</summary>
    private static readonly Vector2I MinimapCells = new(5, 3);

    private const int BlinkUpdates = 8;

    private readonly List<string> _digits = [];
    private readonly List<string> _ammoDigits = [];
    private readonly List<Vector2I> _tankPlaces = [];
    private readonly List<Counter> _counters = [];
    private readonly List<Counter> _maxCounters = [];
    private readonly List<string> _maxDigits = [];
    private readonly List<string> _selectedMaxDigits = [];
    private readonly List<Icon> _icons = [];
    private List<Rebirth.Values.PlacedWordsData> _timerLabelWords = [];
    private string _timerFigures = "";
    private Node2D? _timer;
    private Engine.Ui.PixelText? _minutes, _seconds, _hundredths;
    private string _template = "";

    /// <summary>How tall the HUD's strip at the top of the screen is, in pixels: its background's height.</summary>
    public override int StripHeight => _template.Length == 0 ? 0 : _content?.LoadTexture(_template).GetHeight() ?? 0;

    /// <summary>How many rows at the top of the screen the strip covers: all of it in the CLASSIC style, none in the others, where the room shows there.</summary>
    public int CoveredRows => _style == PlayerSettings.ClassicHud ? StripHeight : 0;

    /// <inheritdoc/>
    /// <remarks>
    /// In the styles other than CLASSIC it takes the escape countdown's place, the countdown resting while it shows: at
    /// the top of the display's middle, the top of its letters level with the countdown's words, or with WEAPON OFF,
    /// whose items lie there, under the map, its right edge at the countdown's, which keeps to the display's right edge.
    /// </remarks>
    public override Vector2I TopReadoutAt(ShownView display)
    {
        ArgumentNullException.ThrowIfNull(display);
        if (_style == PlayerSettings.ClassicHud)
            return base.TopReadoutAt(display);
        if (_weapon != PlayerSettings.NoReadout)
            return new Vector2I(display.Size.X / 2 - display.Margin.X, VisorCountdownTop);
        int countdownRight = Escape.SettledX + display.Size.X - display.Standard.X - display.Margin.X + CountdownCorner.X + CountdownSize.X;
        return new Vector2I(countdownRight - (int)StationReadout.Shown.End.X, CountdownUnderMapY - CountdownInkAbove);
    }

    private string _tankFull = "";
    private string _tankEmpty = "";
    private Vector2I _energyAt;
    private Vector2I _reserveAt;
    private string _reserveFull = "";
    private string _reserveEmpty = "";
    private string _reserveCleared = "";
    private Vector2I _minimapAt;
    private string _minimapBacking = "";
    private string _timerLabel = "";
    private Vector2I _timerLabelAt, _minutesAt, _secondsAt, _hundredthsAt;
    private ContentLibrary? _content;

    /// <summary>The strip's picture cut where its three parts begin, made the first time it is drawn.</summary>
    private (Texture2D Picture, int From)[]? _templateParts;

    /// <summary>The strip's controls (#4627): her energy's part of the strip, the map's, and each item's icon by the item.</summary>
    private readonly AreaControl _energyControl = new() { Name = "EnergyControl", Presses = new HashSet<GameAction> { GameAction.Pause, Actions.PauseOnEquipment } };
    private readonly AreaControl _mapControl = new() { Name = "MapControl", Presses = new HashSet<GameAction> { GameAction.Pause } };
    private readonly Dictionary<string, AreaControl> _iconControls = new(StringComparer.Ordinal);

    /// <summary>The controls laid over play on a touch screen (#4814).</summary>
    private TouchOverlay? _overlay;

    /// <inheritdoc/>
    protected override IEnumerable<ScreenControl> Controls =>
        [_energyControl, _mapControl, _readoutControl, .. _iconControls.Values];

    /// <inheritdoc/>
    protected override GameInput WithTouchControls(GameInput input) => _overlay?.WithFingers(input) ?? input;

    /// <summary>
    /// How many digits a count of <paramref name="value"/> is shown in, where it has <paramref name="digits"/> and
    /// widens, for a count that needs them, as far as <paramref name="mostDigits"/>: VARIA's max ammo display (#3031)
    /// shows a Super Missile or Power Bomb count in two digits and a third from a hundred.
    /// </summary>
    public static int DigitsShown(int value, int digits, int mostDigits)
    {
        int shown = digits;
        for (int reach = (int)Math.Pow(10, digits); shown < mostDigits && value >= reach; reach *= 10)
            shown++;
        return shown;
    }

    /// <summary>
    /// The countdown's words and figures, written in text nodes over the HUD (#4829): TIME and the marks of its minutes
    /// and seconds over its label, and its figures in their lettering. Made when first shown.
    /// </summary>
    private Node2D Timer(GameSession session)
    {
        if (_timer is not null)
            return _timer;
        _timer = new Node2D { Name = "Timer" };
        var label = new Node2D { Name = "Label", Position = _timerLabelAt };
        Engine.Ui.PlacedWords.Lay(label, _timerLabelWords, session.Content, session.Text);
        _timer.AddChild(label);
        Engine.Ui.PixelFont figures = Engine.Ui.PixelFont.Read(session.Content, _timerFigures);
        Engine.Ui.PixelText Figures(string name, Vector2I at)
        {
            var written = new Engine.Ui.PixelText { Name = name, Font = figures, Position = at };
            _timer!.AddChild(written);
            return written;
        }

        (_minutes, _seconds, _hundredths) = (Figures("Minutes", _minutesAt), Figures("Seconds", _secondsAt), Figures("Hundredths", _hundredthsAt));
        // The countdown lies with the pictures, on the visor where they are, so its words and its label move together.
        HudCanvasNode.GetParent().AddChild(_timer);
        return _timer;
    }

    /// <summary>Takes what it shows from its values, once they are read.</summary>
    private void ReadValues()
    {
        HudValues data = Values;
        _template = data.Template;
        // The strip's parts and the energy label are cut from its picture again, which may now be another.
        (_templateParts, _energyLabel) = (null, null);
        Fill(_digits, data.Digits, "digits");
        Fill(_ammoDigits, data.AmmoDigits, "ammo_digits");
        _tankFull = data.TankFull;
        _tankEmpty = data.TankEmpty;
        _tankPlaces.Clear();
        _tankPlaces.AddRange(data.TankPlaces.Select(Place));
        if (_tankPlaces.Count != MostTanks)
            throw new InvalidDataException($"The HUD must place {MostTanks} energy tanks.");
        _energyAt = Place(data.EnergyAt);
        _counters.Clear();
        foreach ((string amount, HudCounterData counter) in data.Counters)
            _counters.Add(new Counter(amount, new Vector2I(counter.X, counter.Y), counter.Digits, counter.MostDigits));
        _maxCounters.Clear();
        foreach ((string amount, HudCounterData counter) in data.MaxCounters)
            _maxCounters.Add(new Counter(amount, new Vector2I(counter.X, counter.Y), counter.Digits, counter.MostDigits));
        Fill(_maxDigits, data.MaxDigits, "max_digits");
        Fill(_selectedMaxDigits, data.SelectedMaxDigits, "selected_max_digits");
        _icons.Clear();
        foreach ((string selects, HudIconData icon) in data.Icons)
            _icons.Add(new Icon(selects, new Vector2I(icon.X, icon.Y), icon.Picture, icon.SelectedPicture));
        HudReserveData reserve = data.AutoReserve;
        (_reserveAt, _reserveFull, _reserveEmpty, _reserveCleared) = (new Vector2I(reserve.X, reserve.Y), reserve.Full, reserve.Empty, reserve.Cleared);
        (_minimapAt, _minimapBacking) = (Place(data.MinimapAt), data.MinimapBacking);
        HudTimerData timer = data.Timer;
        (_timerLabel, _timerLabelWords, _timerFigures, _timerLabelAt) = (timer.Label, timer.LabelWords, timer.Figures, Place(timer.LabelAt));
        if (_timer is not null)
        {
            _timer.GetParent()?.RemoveChild(_timer);
            _timer.QueueFree();
            _timer = null;
        }
        (_minutesAt, _secondsAt, _hundredthsAt) = (Place(timer.MinutesAt), Place(timer.SecondsAt), Place(timer.HundredthsAt));

        static void Fill(List<string> pictures, List<string> given, string name)
        {
            pictures.Clear();
            pictures.AddRange(given);
            if (pictures.Count != 10)
                throw new InvalidDataException($"The HUD must list ten pictures as its \"{name}\".");
        }

        static Vector2I Place(Point at) => new(at.X, at.Y);
    }

    /// <inheritdoc/>
    public override void Present(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _content = session.Content;
        LoadValues(session.Content);
        if (MinimapNode is { } minimap)
            minimap.Window = MinimapCells;

        // The strip is black all the way across a display wider than it, as nothing of the room shows beside it.
        _band = new ScreenCover { Name = "StripBand", Color = Colors.Black, RowsOnly = true, Size = new Vector2(0, StripHeight) };
        AddChild(_band);
        MoveChild(_band, 0);
        MakeVisor();

        AddChild(_energyControl);
        AddChild(_mapControl);
        AddChild(_readoutControl);
        foreach (Icon icon in _icons)
        {
            GameAction chooses = Actions.ItemChoices.Single(choice => choice.Item == icon.Selects).Action;
            var control = new AreaControl
            {
                Name = $"{icon.Selects}Control", Presses = new HashSet<GameAction> { chooses },
                Size = session.Content.LoadTexture(icon.Picture).GetSize(), Position = icon.At,
            };
            _iconControls[icon.Selects] = control;
            AddChild(control);
        }

        // The controls over play on a touch screen lie under the screens laid over play, as play does: on the HUD's own
        // layer, which they keep when the pause raises the strip over its screen.
        _overlay = new TouchOverlay(session) { Name = "TouchOverlay", Layer = Layer };
        AddChild(_overlay);
    }

    /// <inheritdoc/>
    public override void Refresh(GameSession session, Room room)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(room);
        ContentLibrary content = _content ?? throw new InvalidOperationException("The HUD has not been presented.");

        // The strip keeps to the display's top, above the rows a taller display shows more of the room in.
        Offset = new Vector2(0, -session.Shown.Margin.Y);
        Player samus = room.Player;
        Inventory inventory = samus.Inventory;
        var pictures = new List<(Texture2D, Vector2I, Color)>();
        var marks = new List<(Rect2I, Color)>();
        string style = PlayerSettings.HudStyle.In(session.Settings);
        // Off the strip its pictures lie over the room without the strip's black behind them.
        void Draw(string picture, Vector2I at) => pictures.Add((style == PlayerSettings.ClassicHud ? content.LoadTexture(picture) : WithoutBlack(content.LoadTexture(picture)), at, Colors.White));

        // On a display wider than the standard screen her energy keeps to its left edge and the map to its right;
        // what she carries stays in the middle. Each part of the strip moves with what lies on it.
        ShownView display = session.Shown;
        var left = new Vector2I(-display.Margin.X, 0);
        var right = new Vector2I(display.Size.X - display.Standard.X - display.Margin.X, 0);
        Vector2I[] sides = [left, Vector2I.Zero, right];
        (Texture2D Picture, int From)[] parts = _templateParts ??= CutTemplate(content);
        ShowStyle(style);
        if (style == PlayerSettings.ClassicHud)
        {
            for (int part = 0; part < parts.Length; part++)
                pictures.Add((parts[part].Picture, new Vector2I(parts[part].From, 0) + sides[part], Colors.White));
        }

        // Her energy's part of the strip and the map's are controls, where they lie on the display.
        (_energyControl.Position, _energyControl.Size) = (new Vector2I(parts[0].From, 0) + sides[0], parts[0].Picture.GetSize());
        (_mapControl.Position, _mapControl.Size) = (new Vector2I(parts[2].From, 0) + sides[2], parts[2].Picture.GetSize());

        // Her selectable things: each she has shows, and the one selected shows lit. In the other styles than CLASSIC
        // the weapon readout at the bottom right shows them instead, unless WEAPON is OFF, and her energy is drawn in its
        // figures.
        bool classic = style == PlayerSettings.ClassicHud;
        string weapon = PlayerSettings.Weapon.In(session.Settings);
        bool readout = !classic && weapon != PlayerSettings.NoReadout;
        string selected = ((IHoldsItems)samus).ShownSelected;
        foreach (Icon icon in _icons)
        {
            bool has = inventory.Capacity(icon.Selects) > 0 || inventory.Owns(icon.Selects);
            if (has && !readout)
                Draw(icon.Selects == selected ? icon.SelectedPicture : icon.Picture, icon.At);

            // An icon is a control while it shows.
            _iconControls[icon.Selects].Visible = has && !readout;
        }

        // The readouts start afresh when WEAPON changes, so what changed while they were not shown is not played over as
        // they are shown.
        if (weapon != _weapon)
            (_weapon, _readout, _energyReadout, _readoutFrame) = (weapon, new WeaponReadout(PlayerSettings.ReadoutScaleOf(weapon)), new EnergyReadout(), long.MinValue);
        _readoutControl.Visible = readout;
        Rect2I itemsArea = new(new Vector2I(parts[1].From, 0) + sides[1], (Vector2I)parts[1].Picture.GetSize());
        if (readout)
        {
            // It is drawn at the size the player has set, each of its pixels one screen pixel or two, and it steps at
            // once, so it is never shown before it has been told what to show.
            int scale = _readout.Scale;
            var size = new Vector2I(WeaponReadoutRules.Column, WeaponReadoutRules.Height) * scale;
            // With the touch controls shown it sits above those in its way.
            Rect2I place = new(new Vector2I(display.Size.X - display.Margin.X - 8, display.Size.Y - 8) - size, size);
            Vector2I corner = (_overlay?.Clear(place) ?? place).Position;
            itemsArea = new Rect2I(corner, size);
            // Refresh may run more than once in an update (a room set up, the pause screen's changes): the readouts
            // step once an update.
            _readoutStepped = session.Clock.Updates != _readoutFrame;
            _readoutFrame = session.Clock.Updates;
            // The readout is a control too: pressing it steps what she has selected, as Select does.
            (_readoutControl.Position, _readoutControl.Size) = (corner, size);
            pictures.Add((StepReadout(session, samus, selected), corner - new Vector2I(WeaponReadout.Margin, WeaponReadout.Margin) * scale, Colors.White));
        }


        // Her energy: a tank for each hundred she can hold beyond the first, and what is left over as two digits.
        int energy = inventory.Amount(Inventory.Energy);
        int tanks = Math.Min(inventory.Capacity(Inventory.Energy) / EnergyPerTank, MostTanks);
        if (readout)
        {
            // A hit flashes it, once; energy lost any other way does not.
            bool hit = _readoutStepped && samus.HurtAt != _readoutHurt && session.Clock.Updates - samus.HurtAt <= 1;
            if (_readoutStepped)
                _readoutHurt = samus.HurtAt;
            pictures.Add((_energyReadout.Paint(energy, tanks, _readoutStepped, hit, inventory.Amount(Amounts.ReserveEnergy),
                inventory.Capacity(Amounts.ReserveEnergy) / EnergyPerTank, inventory.Can(Abilities.AutoReserves)), EnergyReadout.Corner + left, Colors.White));
        }
        else
        {
            // Off the strip its energy label is cut from the strip's picture, over the room as the rest is.
            if (!classic)
                pictures.Add((_energyLabel ??= Unblack(ContentLibrary.PixelsOf(content.LoadTexture(_template)).GetRegion(new Rect2I(0, 24, 48, 8))), new Vector2I(0, 24) + left, Colors.White));
            for (int tank = 0; tank < tanks; tank++)
                Draw(tank < energy / EnergyPerTank ? _tankFull : _tankEmpty, _tankPlaces[tank] + left);
            DrawNumber(energy % EnergyPerTank, _energyAt + left, 2, _digits, DigitWidth);

            foreach (Counter counter in _counters)
            {
                if (inventory.Capacity(counter.Amount) > 0)
                    DrawCount(inventory.Amount(counter.Amount), counter, _ammoDigits);
            }

            // The most she can carry of each, over its icon, lit with it while it is selected.
            foreach (Counter counter in _maxCounters)
            {
                if (inventory.Capacity(counter.Amount) > 0)
                    DrawCount(inventory.Capacity(counter.Amount), counter, counter.Amount == selected ? _selectedMaxDigits : _maxDigits);
            }
        }

        // Reserves that refill by themselves show their sign, full or empty; reserves that do not show its place cleared.
        // With the weapon readout shown, the energy readout shows them instead.
        if (!readout)
        {
            if (inventory.Can(Abilities.AutoReserves))
                Draw(inventory.Amount(Amounts.ReserveEnergy) > 0 ? _reserveFull : _reserveEmpty, _reserveAt + left);
            else if (inventory.Capacity(Amounts.ReserveEnergy) > 0)
                Draw(_reserveCleared, _reserveAt + left);
        }

        // Under the map lies a cell that shows nothing, in every place of it.
        Texture2D backing = content.LoadTexture(_minimapBacking);
        for (int row = 0; row < MinimapCells.Y; row++)
        {
            for (int column = 0; column < MinimapCells.X; column++)
                pictures.Add((backing, _minimapAt + right + new Vector2I(column * backing.GetWidth(), row * backing.GetHeight()), Colors.White));
        }

        ShowMinimap(session, room, _minimapAt + right);

        Escape escape = session.Service<Escape>();
        Rect2I countdownArea = default;
        long frame = session.Clock.Updates;
        // A readout of play's own at the top, as a station's, takes the countdown's place while it shows: never the two
        // at once. The countdown powers on again as it goes.
        bool countdownShows = escape.IsShown && !TopReadoutShows;
        if (countdownShows)
        {
            Vector2I at;
            if (classic)
            {
                // On a display larger than the standard screen it waits in the display's middle and settles under the map,
                // which keeps to the display's right edge: each way, it moves as far on the display as it moves between the
                // two on the standard screen.
                (int x, int y) = escape.ScreenPlace;
                at = new Vector2I(
                    x + right.X * (x - Escape.CentreX) / (Escape.SettledX - Escape.CentreX),
                    y + display.Margin.Y * (y - Escape.SettledY) / (Escape.CentreY - Escape.SettledY));
            }
            else
            {
                // On the visor it is a part of the HUD from the start: at the top of the display, in its middle, where
                // the strip's icons were before the weapon readout took them. With WEAPON OFF the icons are there, and it
                // is under the map, where the cartridge settles it, a little lower so that its light is clear of the map's.
                at = readout
                    ? new Vector2I(display.Size.X / 2 - display.Margin.X, CountdownTop)
                    : new Vector2I(Escape.SettledX, CountdownUnderMapY) + right;
                countdownArea = new Rect2I(at + CountdownCorner, CountdownSize);
            }

            _countdownFrom ??= frame;
            int shown = (int)(frame - _countdownFrom.Value);
            Draw(_timerLabel, at + _timerLabelAt);
            Node2D timer = Timer(session);
            timer.Position = at;
            // On the visor its figures decode as it powers on, left to right, before they show the time.
            int[] figures = VisorLook.CountdownFigures(escape.Remaining, style == PlayerSettings.VisorHud ? shown : int.MaxValue);

            (_minutes ?? throw new InvalidOperationException("The timer has no minutes.")).Text = $"{figures[0]}{figures[1]}";
            (_seconds ?? throw new InvalidOperationException("The timer has no seconds.")).Text = $"{figures[2]}{figures[3]}";
            (_hundredths ?? throw new InvalidOperationException("The timer has no hundredths.")).Text = $"{figures[4]}{figures[5]}";
        }
        else
            _countdownFrom = null;

        if (_timer is not null)
            _timer.Visible = countdownShows;

        if (!classic)
        {
            // The visor lights its three parts in turn: her energy, the weapon readout or the strip's items, and the map.
            // The escape's countdown is a fourth, lit when it first shows.
            Rect2I[] areas = [new(new Vector2I(parts[0].From, 0) + sides[0], (Vector2I)parts[0].Picture.GetSize()), itemsArea, new(new Vector2I(parts[2].From, 0) + sides[2], (Vector2I)parts[2].Picture.GetSize()), countdownArea];
            DressVisor(session, style, samus, areas, readout ? null : selected, marks, escape, _countdownFrom is { } from ? (frame - from) / 60f : 0f);
        }
        HudCanvasNode.Show(pictures, marks);
        (_overlay ?? throw new InvalidOperationException("The HUD has not been presented.")).Refresh(session, ShowsControls);
        ShowWhiteOut(escape.Whitened);

        // A count is drawn in its digits, or in more, as far as its most, a digit further left for each it needs.
        void DrawCount(int value, Counter counter, List<string> numerals)
        {
            int digits = DigitsShown(value, counter.Digits, counter.MostDigits);
            DrawNumber(value, counter.At - new Vector2I((digits - counter.Digits) * DigitWidth, 0), digits, numerals, DigitWidth);
        }

        void DrawNumber(int value, Vector2I at, int digits, List<string> numerals, int width)
        {
            int divisor = 1;
            for (int place = 1; place < digits; place++)
                divisor *= 10;
            for (int digit = 0; digit < digits; digit++)
            {
                // A count drained below nought shows the digits of the word it stands for, as on the cartridge.
                Draw(numerals[(value < 0 ? value + 65536 : value) / divisor % 10], at + new Vector2I(digit * width, 0));
                divisor /= 10;
            }
        }
    }

    /// <summary>
    /// The strip's picture cut into its three parts: under her energy, up to the first of what she carries; under what
    /// she carries, up to the map; and under the map.
    /// </summary>
    private (Texture2D Picture, int From)[] CutTemplate(ContentLibrary content)
    {
        Texture2D template = content.LoadTexture(_template);
        int carried = Math.Min(_icons.Min(icon => icon.At.X), _counters.Min(counter => counter.At.X));
        int[] from = [0, carried, _minimapAt.X, template.GetWidth()];
        if (from[1] <= from[0] || from[2] <= from[1] || from[3] <= from[2])
            throw new InvalidOperationException($"The HUD's strip cannot be cut at {from[1]} and {from[2]}: its parts must lie left to right within its {from[3]} pixels.");
        return [.. Enumerable.Range(0, 3).Select(part => ((Texture2D)new AtlasTexture
        {
            Atlas = template,
            Region = new Rect2(from[part], 0, from[part + 1] - from[part], template.GetHeight()),
        }, from[part]))];
    }

    private ScreenFade? _whiteOut;

    /// <summary>
    /// Shows how far time running out has whitened the screen, in parts of <see cref="Escape.WhiteOutParts"/>: all of
    /// it, this included. It is shown here, over play, and not by the time up, because it stays as it stood when
    /// something takes play from beneath the time up.
    /// </summary>
    private void ShowWhiteOut(int parts)
    {
        if (_whiteOut is null)
        {
            if (parts == 0)
                return;
            _whiteOut = new ScreenFade { Name = "WhiteOut", Colour = Colors.White, Layer = Layer + 1 };
            AddChild(_whiteOut);
        }

        _whiteOut.Cover(parts, Escape.WhiteOutParts);
    }

    private HudCanvas HudCanvasNode => GetNodeOrNull<HudCanvas>("Canvas") ?? GetNode<HudCanvas>("Visor/Canvas");

    private MapView? MinimapNode => GetNodeOrNull<MapView>("Minimap") ?? GetNodeOrNull<MapView>("Visor/Minimap");

    // The other styles than CLASSIC (PlayerSettings.HudStyle): the black strip, the group the pictures and map are drawn
    // through over the room, its own layer's glass that darkens the room's corners under the visor, the energy label cut
    // from the strip's picture, the style shown, how many updates it has shown, how the HUD moves with Samus, and, with
    // WEAPON OFF, the selection marker's place as it glides.
    private ScreenCover? _band;
    private CanvasGroup? _visor;
    private CanvasLayer? _glass;
    private Texture2D? _energyLabel;
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Texture2D, Texture2D> Unblacked = [];

    /// <summary>
    /// <paramref name="picture"/> with its black clear: the strip's pictures are drawn on its black, which off the strip
    /// would be a dark plate over the room. The light's own edge lies round them instead.
    /// </summary>
    internal static Texture2D WithoutBlack(Texture2D picture) => Unblacked.GetValue(picture, static picture => Unblack(ContentLibrary.PixelsOf(picture)));

    // The pixels of image, read at the game's size, with its black clear.
    private static ImageTexture Unblack(Image image)
    {
        image.Convert(Image.Format.Rgba8);
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.R + colour.G + colour.B < 0.06f)
                    image.SetPixel(x, y, Colors.Transparent);
            }
        }
        return ImageTexture.CreateFromImage(image);
    }
    private string _style = PlayerSettings.ClassicHud;
    private int _styleUpdates;
    private long _seenHurt = long.MinValue / 2;

    /// <summary>
    /// In the styles other than CLASSIC, the top of the escape countdown's words, level with the tops of the map and of
    /// her energy's first row of tanks, and the
    /// top of the slot under it at the top of the display's middle, 3 pixels under its figures, for what else shows
    /// there. That slot is under the countdown whether or not it shows, so that nothing moves as it shows or hides.
    /// </summary>
    public const int VisorCountdownTop = 16, VisorSlotUnderCountdown = VisorCountdownTop + CountdownInk + 3;

    // The escape's countdown on the visor: how far its words lie above its place and how tall its words and figures
    // are, where its place lies from the top of the display, its corner and size from there, the update it first showed
    // on, and from how many hundredths it is red.
    internal const int CountdownInkAbove = 10, CountdownInk = 19;
    private const int CountdownTop = VisorCountdownTop + CountdownInkAbove;
    internal static readonly Vector2I CountdownCorner = new(-34, -20), CountdownSize = new(68, 34);
    private long? _countdownFrom;
    private const int CountdownLastHundredths = 1000;
    // With WEAPON OFF, where its place lies from the top of the display: its area's top (20 above it) 12 pixels under
    // the strip's bottom (32), so that its light and the map's, each 6 pixels larger than its area, do not overlap.
    private const int CountdownUnderMapY = 32 + 12 + 20;
    private VisorMotion _motion = new();
    private Vector2 _markFrom, _markTo, _markAt;
    private int _markUpdates = -1;
    private Color? _selectionGreen;

    private void MakeVisor()
    {
        _visor = new CanvasGroup
        {
            Name = "Visor", FitMargin = 30, ClearMargin = 30,
            Material = new ShaderMaterial { Shader = new Shader { Code = VisorLook.GroupShader } },
        };
        AddChild(_visor);
        MoveChild(_visor, 1);

        // The glass lies on a layer of its own just under the HUD's, over the room and under the HUD, which the pause
        // screen covers when it raises the HUD over it. A hidden layer hides no layer within it: the glass hides with it.
        _glass = new CanvasLayer { Name = "Glass", Layer = Layer - 1, Visible = false };
        VisibilityChanged += ShowGlass;
        _glass.AddChild(new ColorRect
        {
            Size = new Vector2(4000, 4000), Position = new Vector2(-2000, -2000), MouseFilter = Control.MouseFilterEnum.Ignore,
            Material = new ShaderMaterial { Shader = new Shader { Code = VisorLook.GlassShader } },
        });
        AddChild(_glass);
    }

    // Shows the style set, moving the pictures and map into the group or out of it as it changes.
    private void ShowStyle(string style)
    {
        if (style == _style)
            return;
        bool classic = style == PlayerSettings.ClassicHud;
        Node parent = classic ? this : _visor!;
        foreach (Node? child in new Node?[] { HudCanvasNode, MinimapNode, _timer })
        {
            if (child is not null && child.GetParent() != parent)
                child.Reparent(parent, false);
        }
        // Back on the strip, the pictures and map lie where the scene has them: under the controls and the countdown.
        if (classic)
        {
            MoveChild(HudCanvasNode, _band!.GetIndex() + 1);
            if (MinimapNode is { } minimap)
                MoveChild(minimap, HudCanvasNode.GetIndex() + 1);
        }
        _band!.Visible = classic;
        (_style, _styleUpdates, _motion, _markUpdates) = (style, 0, new VisorMotion(), -1);
        // The readouts start afresh, so what changed while they were not shown is not played over as it is shown.
        (_readout, _energyReadout, _readoutFrame) = (new WeaponReadout(_readout.Scale), new EnergyReadout(), long.MinValue);
        ShowGlass();
    }

    private void ShowGlass()
    {
        if (_glass is not null)
            _glass.Visible = Visible && _style == PlayerSettings.VisorHud;
    }

    // The visor's light over the parts in areas; with the strip's items shown (WEAPON OFF), the one selected is marked.
    // During the escape the countdown's light and the glass's edges sound its alarm.
    private void DressVisor(GameSession session, string style, Player samus, Rect2I[] areas, string? selected, List<(Rect2I, Color)> marks, Escape escape, float countdownSeconds)
    {
        if (!IsInsideTree())
            return;
        _styleUpdates++;
        Vector2 screen = GetViewport().GetVisibleRect().Size;
        Transform2D toScreen = HudCanvasNode.GetGlobalTransformWithCanvas();
        Vector4[] rects = VisorLook.ScreenParts(areas, toScreen, screen);

        // FLOATING is the HUD's pictures over the room with only a dark edge round them; VISOR is them as the visor's
        // light, moving with Samus.
        bool lit = style != PlayerSettings.FloatingHud;
        // A hit shakes the visor, once; energy lost any other way (the room's heat, a liquid, a shinespark) does not.
        bool hit = samus.HurtAt != _seenHurt && session.Clock.Updates - samus.HurtAt <= 1;
        _seenHurt = samus.HurtAt;
        Vector2I moved = style == PlayerSettings.VisorHud
            ? _motion.Step(samus.Position.ToDisplay(), samus.IsOnGround, hit)
            : Vector2I.Zero;
        var material = (ShaderMaterial)_visor!.Material;
        material.SetShaderParameter("parts", rects);
        material.SetShaderParameter("screen_px", screen);
        material.SetShaderParameter("motion", (Vector2)moved);
        material.SetShaderParameter("lit", lit ? 1f : 0f);
        material.SetShaderParameter("t_on", lit ? _styleUpdates / 60f : 10f);
        material.SetShaderParameter("t_countdown", lit ? countdownSeconds : 10f);

        // The escape's alarm on the visor: the countdown's light turns red and breathes in its last ten seconds, and the
        // glass's edges glow red the whole escape, breathing slowly and then as fast. Both rest while a readout at the top
        // takes the countdown's place, and come back with it.
        bool countdownShows = escape.IsShown && !TopReadoutShows;
        bool last = countdownShows && escape.Remaining <= CountdownLastHundredths;
        material.SetShaderParameter("alarm", lit && last ? 1f : 0f);
        material.SetShaderParameter("alarm_t", countdownSeconds);
        if (_glass?.GetChild<ColorRect>(0).Material is ShaderMaterial glass)
        {
            glass.SetShaderParameter("alarm", countdownShows ? Math.Min(1f, countdownSeconds / 0.5f) : 0f);
            glass.SetShaderParameter("alarm_t", countdownSeconds);
            glass.SetShaderParameter("alarm_rate", last ? 2f : 0.7f);
        }

        if (!lit || selected is null)
        {
            _markUpdates = -1;
            return;
        }

        // The selected column is marked by four corners in the selection green, a pixel clear of its max, icon and count,
        // gliding to the next in whole pixels.
        Icon? icon = _icons.FirstOrDefault(each => each.Selects == selected);
        if (icon is null)
        {
            _markUpdates = -1;
            return;
        }
        int width = (int)session.Content.LoadTexture(icon.Picture).GetWidth();
        bool counted = _counters.Any(counter => counter.Amount == icon.Selects);
        var box = new Vector2(icon.At.X - 2, icon.At.X + width + 1);
        if (_markUpdates < 0 || box != _markTo)
        {
            _markFrom = _markUpdates < 0 ? box : _markAt;
            _markTo = box;
            _markUpdates = 0;
        }
        float k = Math.Min(1f, ++_markUpdates / 10f);
        k = 1 - (1 - k) * (1 - k) * (1 - k);
        _markAt = _markFrom.Lerp(_markTo, k);
        int x0 = Mathf.RoundToInt(_markAt.X), x1 = Mathf.RoundToInt(_markAt.Y), y0 = 6, y1 = counted ? 33 : 25;
        Color green = _selectionGreen ??= GreenOf(session.Content.LoadTexture(icon.SelectedPicture));
        foreach (Rect2I r in new Rect2I[]
        {
            new(x0, y0, 4, 1), new(x0, y0, 1, 4), new(x1 - 3, y0, 4, 1), new(x1, y0, 1, 4),
            new(x0, y1, 4, 1), new(x0, y1 - 3, 1, 4), new(x1 - 3, y1, 4, 1), new(x1, y1 - 3, 1, 4),
        })
            marks.Add((r, green));

        // The brightest green of the selected icon; a set green where its picture cannot be read.
        static Color GreenOf(Texture2D picture)
        {
            Color best = new(0.3f, 0.9f, 0.3f);
            Image image = ContentLibrary.PixelsOf(picture);
            if (image.IsCompressed())
                return best;
            float most = 0;
            for (int y = 0; y < image.GetHeight(); y++)
            {
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    Color c = image.GetPixel(x, y);
                    float g = c.A * (c.G - Math.Max(c.R, c.B)) * c.G;
                    if (g > most)
                        (most, best) = (g, c);
                }
            }
            return best;
        }
    }

    // The weapon readout and her energy in its figures, for the other styles than CLASSIC, and the player of the
    // readout's own sounds: a count's climb ticking, and a count reaching nought.
    private string _weapon = "";
    private WeaponReadout _readout = new();
    private EnergyReadout _energyReadout = new();
    private long _readoutFrame = long.MinValue, _readoutHurt = long.MinValue / 2;
    private bool _readoutStepped;
    private AudioStreamPlayer? _tickSound, _emptiedSound;
    private readonly AreaControl _readoutControl = new() { Name = "ReadoutControl", Presses = new HashSet<GameAction> { Actions.ItemSelect }, Visible = false };
    private static readonly AudioStreamWav TickSound = ReadoutSounds.Tick(), EmptiedSound = ReadoutSounds.Emptied();

    /// <summary>The ring Select steps through: her beam, then each item she has, in the HUD's order.</summary>
    private static readonly string[] RingOrder = ["", Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Equipment.XrayScope];

    /// <summary>Reads play into the weapon readout for this update, sounds what it asks for, and gives its picture.</summary>
    private ImageTexture StepReadout(GameSession session, Player samus, string selected)
    {
        Inventory inventory = samus.Inventory;
        var ammo = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        foreach (string item in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            if (inventory.Capacity(item) > 0)
                ammo[item] = (inventory.Amount(item), inventory.Capacity(item));
        }
        string[] ring = [.. RingOrder.Where(item => item == "" || ammo.ContainsKey(item) || (!Amounts.All.Contains(item) && inventory.Owns(item)))];
        string beam = inventory.IsOn(Equipment.PlasmaBeam) ? "plasma" : inventory.IsOn(Equipment.IceBeam) ? "ice"
            : inventory.IsOn(Equipment.WaveBeam) ? "wave" : inventory.IsOn(Equipment.Spazer) ? "spazer" : "power";
        int chargeUpdates = samus.Weapons.All.FirstOrDefault(weapon => weapon.Name == Arsenal.Beam)?.ChargeUpdates ?? 0;
        float charge = chargeUpdates > 0 && samus.Weapons.ChargedFor > 0 ? Math.Min(1f, samus.Weapons.ChargedFor / (float)chargeUpdates) : -1;
        if (!_readoutStepped)
            return _readout.Paint();
        var hers = samus as Samus;
        ReadoutCues cues = _readout.Step(new ReadoutInput(
            selected, ring, ammo, beam, samus.Weapons.Firings, charge,
            hers?.Grapple is { IsOut: true }, hers?.Xray is { IsOpen: true }));

        // Each sound has a player of its own, so a tick does not cut off a count reaching nought.
        if (cues.HasFlag(ReadoutCues.Emptied))
            Sound(ref _emptiedSound, EmptiedSound, "EmptiedSound");
        if (cues.HasFlag(ReadoutCues.Tick))
            Sound(ref _tickSound, TickSound, "TickSound");
        return _readout.Paint();

        void Sound(ref AudioStreamPlayer? player, AudioStreamWav sound, string name)
        {
            if (player is null)
            {
                player = new AudioStreamPlayer { Name = name, Stream = sound };
                AddChild(player);
            }
            player.VolumeLinear = session.Definition.Volumes(session).Sounds;
            player.Play();
        }
    }

    /// <summary>Shows the map around the cell Samus is in, that cell shown as hers every other while.</summary>
    private void ShowMinimap(GameSession session, Room room, Vector2I at)
    {
        if (MinimapNode is not { } minimap)
            return;
        minimap.Position = at;
        // A room whose map is hidden, as a boss's may be, explores none of it, and its every cell shows blank: the
        // backing beneath, which is the cartridge's own picture of a hidden cell.
        RoomPlace place = room.Place;
        minimap.Visible = room.MapShown && place.Area.Length > 0;
        if (!minimap.Visible)
            return;
        minimap.Reveals = Assists.TesterAssists.Of(session).Now(session).MapReveal;
        // The map shown is the whole world's where it lies on one map (#4928), Samus's cell where her area lies on it.
        Area area = Maps.AreaMaps.Shown(session, Values.AreaFolder, place.Area);
        Player samus = room.Player;
        var within = new Vector2I(samus.Position.X.Whole / room.MapCellSize.X, samus.Position.Y.Whole / room.MapCellSize.Y);
        minimap.Centre = Maps.AreaMaps.ShownCell(session, place) + within;

        // In the lower floor piece of a sloped hallway the cell above is explored with hers, as the cartridge has it
        // as it reads the map around her: the hallway's upper corner is no place she can stand in. Progress keeps her
        // cells as her area's own map has them.
        Vector2I here = place.MapCell + within;
        if (here.Y > 0 && session.Progress.IsExplored(place.Area, here.X, here.Y)
            && area.CellAt(minimap.Centre.X, minimap.Centre.Y) is { ExploresAbove: true })
        {
            session.Progress.MarkExplored(place.Area, here.X, here.Y - 1);
        }
        // The mark blinks by the short count, which a door's scroll starts over.
        minimap.Here = session.Clock.ShortUpdates / BlinkUpdates % 2 == 0 ? minimap.Centre : null;
        minimap.Present(area, session.Progress, session.Content, session.Text);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new HudValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
        ContentLibrary.Made(DataFile, ReadValues);
    }
}
