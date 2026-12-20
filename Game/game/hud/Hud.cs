using Engine.Configuration;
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
/// than CLASSIC (<see cref="PlayerSettings.HudStyle"/>) there is no strip: it is drawn over the room, or with VISOR as light
/// on Samus's visor (<see cref="VisorHud"/>), her energy in the weapon readout's figures and what she carries in the weapon
/// readout at the bottom right (<see cref="WeaponReadout"/>), in place of the strip's icons and counts, unless WEAPON SELECT
/// is CLASSIC or WEAPON is OFF (<see cref="DisplaySettings.ReadoutShown"/>). With VISOR it shows a station's work too (<see cref="StationBar"/>).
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
/// What the other styles draw is in a data file of their own (<see cref="StylesFile"/>, <see cref="HudStylesData"/>), and the
/// readouts' in another (<see cref="ReadoutLook"/>).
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
    public int StripHeight => _template.Length == 0 ? 0 : _content?.LoadTexture(_template).GetHeight() ?? 0;

    /// <summary>How tall the strip of the HUD over <paramref name="session"/>'s play is, whatever lies over play now; nought while there is no play.</summary>
    public static int HeightOf(GameSession session) => Over(session)?.StripHeight ?? 0;

    /// <summary>Whether the HUD over <paramref name="session"/>'s play has words for the work of a station whose message that it is done is <paramref name="doneMessage"/> (<see cref="StationBar"/>).</summary>
    public static bool TellsOfWork(GameSession session, string doneMessage) =>
        Over(session) is { } hud && HasWordsFor((hud._styles ??= StylesOf(session.Content)).Station, doneMessage);

    /// <summary>
    /// Whether <paramref name="station"/> gives the bar words for the work of a station whose message that it is done is
    /// <paramref name="doneMessage"/>: the one test of whether a station has a bar, and so whether the bar may tell in place
    /// of its message (#5162). Any other station shows its message in every style.
    /// </summary>
    private static bool HasWordsFor(HudStationData station, string doneMessage) => station.Works.ContainsKey(doneMessage);

    /// <summary>
    /// The picture the HUD over <paramref name="session"/>'s play is drawn in, which is shown over the game's picture after
    /// the player's filter (#5174); none in CLASSIC, drawn in the game's picture, or while there is no play.
    /// </summary>
    public static Texture2D? OwnPictureOf(GameSession session) => Over(session)?._ownPicture?.GetTexture();

    /// <summary>The HUD over <paramref name="session"/>'s play, whatever lies over play now; none while there is no play.</summary>
    private static Hud? Over(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        for (GameMode? mode = session.Mode; mode is not null; mode = mode.Keeps)
        {
            if (mode is PlayingMode { Hud: Hud hud })
                return hud;
        }

        return null;
    }

    /// <summary>How many rows at the top of the screen the strip covers: all of it in the CLASSIC style, none in the others, where the room shows there.</summary>
    public int CoveredRows => _style == HudStyle.Classic ? StripHeight : 0;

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

    /// <summary>The data file of what the styles other than CLASSIC draw.</summary>
    public const string StylesFile = "hud/styles.json";

    private HudStylesData? _styles;
    private ReadoutLook? _look;
    private StationBarLook? _barLook;

    /// <summary>What the styles other than CLASSIC draw, as <paramref name="content"/> holds it.</summary>
    public static HudStylesData StylesOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        HudStylesData styles = content.Data<HudStylesData>(StylesFile);
        return styles;
    }

    /// <summary>The controls laid over play on a touch screen (#4814).</summary>
    private TouchOverlay? _overlay;

    /// <inheritdoc/>
    protected override IEnumerable<ScreenControl> Controls =>
        [_energyControl, _mapControl, _readoutControl, .. _iconControls.Values];

    /// <inheritdoc/>
    protected override GameInput WithTouchControls(GameInput input) => _overlay?.WithFingers(input) ?? input;

    /// <summary>How much further in from the display's edges the HUD lies in <paramref name="style"/> than FLOATING lays it, in pixels: on the visor, by <paramref name="styles"/>' inset; nothing otherwise.</summary>
    public static int EdgeInsetOf(HudStyle style, HudStylesData styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return style == HudStyle.Visor ? styles.VisorInset : 0;
    }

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
        LaidIn.AddChild(_timer);
        return _timer;
    }

    /// <summary>Takes what it shows from its values, once they are read.</summary>
    private void ReadValues()
    {
        HudValues data = Values;
        _template = data.Template;
        // The strip's parts are cut from its picture again, which may now be another.
        (_templateParts, _styles, _look, _barLook) = (null, null, null, null);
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
        VisibilityChanged += () => _visor?.ShowGlass(Visible);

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
        DisplaySettings shown = session.Configuration.Get<DisplaySettings>();
        (HudStyle style, ReadoutSize weapon) = (shown.HudStyle, shown.ReadoutShown);
        bool classic = style == HudStyle.Classic, readout = !classic && weapon != ReadoutSize.Off;
        HudStylesData styles = _styles ??= StylesOf(content);
        ReadoutLook look = _look ??= ReadoutLook.Read(content);
        var drawing = new HudDrawing { Edge = new Color(styles.Edge) };

        // On a display wider than the standard screen her energy keeps to its left edge and the map to its right;
        // what she carries stays in the middle. Each part of the strip moves with what lies on it.
        ShownView display = session.Shown;
        // On the visor the HUD keeps further in from the edges, inside the visor's rim. Where the weapon readout leaves nothing
        // in the middle, the parts move in and down. Else the strip's three parts are cut flush with each other: her energy and
        // the map stay in the items' row, and move in only as far as the display's room beside the standard screen lets them
        // without reaching the items.
        int visorInset = EdgeInsetOf(style, styles);
        Vector2I inset = readout ? new Vector2I(visorInset, visorInset) : new Vector2I(Math.Clamp(display.Margin.X, 0, visorInset), 0);
        var left = new Vector2I(-display.Margin.X + inset.X, inset.Y);
        var right = new Vector2I(display.Size.X - display.Standard.X - display.Margin.X - inset.X, inset.Y);
        Vector2I[] sides = [left, Vector2I.Zero, right];
        (Texture2D Picture, int From)[] parts = _templateParts ??= CutTemplate(content);
        Rect2I PartArea(int part) => new(new Vector2I(parts[part].From, 0) + sides[part], (Vector2I)parts[part].Picture.GetSize());
        ShowStyle(style);
        // On the visor her energy and what she carries bring their own glow, their pictures' and their rectangles' (#5157);
        // the map and what is at the top, drawn as they come, are given theirs by the glass.
        bool onVisor = style == HudStyle.Visor;
        drawing.Glows = onVisor;
        if (classic)
        {
            for (int part = 0; part < parts.Length; part++)
                drawing.Picture(parts[part].Picture, PartArea(part).Position);
        }

        // Her energy's part of the strip and the map's are controls, where they lie on the display.
        (_energyControl.Position, _energyControl.Size) = (PartArea(0).Position, PartArea(0).Size);
        (_mapControl.Position, _mapControl.Size) = (PartArea(2).Position, PartArea(2).Size);

        // Her selectable things: each she has shows, and the one selected shows lit. In the other styles than CLASSIC
        // the weapon readout at the bottom right shows them instead, unless WEAPON is OFF, and her energy is drawn in its
        // figures.
        string selected = ((IHoldsItems)samus).ShownSelected;
        foreach (Icon icon in _icons)
        {
            bool has = inventory.Capacity(icon.Selects) > 0 || inventory.Owns(icon.Selects);
            if (has && !readout)
                Draw(icon.Selects == selected ? icon.SelectedPicture : icon.Picture, icon.At);

            // An icon is a control while it shows.
            _iconControls[icon.Selects].Visible = has && !readout;
        }

        // The readouts start afresh when WEAPON or the style changes, so what changed while they were not shown is not
        // played over as they are shown. They step once an update, however often the HUD is shown in it.
        if ((style, weapon) != _readoutsFor)
            (_readoutsFor, _readout, _energyReadout, _readoutFrame) = ((style, weapon), new WeaponReadout(), new EnergyReadout(), long.MinValue);
        bool steps = session.Clock.Updates != _readoutFrame;
        _readoutFrame = session.Clock.Updates;

        // Her energy: a tank for each hundred she can hold beyond the first, and what is left over as two digits.
        int energy = inventory.Amount(Inventory.Energy);
        int tanks = Math.Min(inventory.Capacity(Inventory.Energy) / EnergyPerTank, MostTanks);
        Rect2I itemsArea = PartArea(1);
        _readoutControl.Visible = readout;
        if (readout)
        {
            itemsArea = DrawReadouts(session, samus, drawing, look, left, visorInset, (energy, tanks), selected, weapon, steps);
        }
        else
        {
            // Off the strip, her energy's word is a picture of its own.
            if (!classic)
                drawing.EdgedPicture(content.LoadTexture(styles.EnergyLabel.Picture), new Vector2I(styles.EnergyLabel.X, styles.EnergyLabel.Y) + left, Colors.White,
                    glow: content.LoadMapOf(styles.EnergyLabel.Picture, "glow"));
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

            // Reserves that refill by themselves show their sign, full or empty; on the strip, those that do not show its
            // place cleared.
            if (inventory.Can(Abilities.AutoReserves))
                Draw(inventory.Amount(Amounts.ReserveEnergy) > 0 ? _reserveFull : _reserveEmpty, _reserveAt + left);
            else if (classic && inventory.Capacity(Amounts.ReserveEnergy) > 0)
                Draw(_reserveCleared, _reserveAt + left);
        }

        // Under the map lies a cell that shows nothing, in every place of it; off the strip, the edges of the map the strip
        // draws, its top and its right, lie about them.
        drawing.Glows = false;
        Texture2D backing = content.LoadTexture(_minimapBacking);
        if (!classic)
        {
            Texture2D border = content.LoadTexture(styles.MapBorder.Picture);
            Vector2I at = new Vector2I(styles.MapBorder.X, styles.MapBorder.Y) + right;
            drawing.Fill(new Rect2I(at, (Vector2I)border.GetSize()), Colors.Black, edge: 1);
            drawing.Picture(border, at);
        }

        for (int row = 0; row < MinimapCells.Y; row++)
        {
            for (int column = 0; column < MinimapCells.X; column++)
                drawing.Picture(backing, _minimapAt + right + new Vector2I(column * backing.GetWidth(), row * backing.GetHeight()));
        }

        ShowMinimap(session, room, _minimapAt + right);

        Escape escape = session.Service<Escape>();
        // What the visor shows at the top of the display, in its middle, where the weapon readout leaves the strip's items'
        // place free, and else under the map, which the cartridge's countdown settles under: a station's work, or while there
        // is none the escape's countdown, which powers on again as that goes.
        var top = new Vector2I(readout ? display.Size.X / 2 - display.Margin.X : Escape.SettledX + right.X, right.Y);
        Vector2I countdownAt = top + new Vector2I(0, readout ? styles.Countdown.Top : styles.Countdown.UnderMap);
        Rect2I countdownArea = new(countdownAt + new Vector2I(styles.Countdown.Corner.X, styles.Countdown.Corner.Y), new Vector2I(styles.Countdown.Width, styles.Countdown.Height));
        VisorPart? centre = null;
        if (onVisor)
        {
            // Read as the visor is first shown, not as a station first works, which would hold that frame up.
            StationBarLook barLook = _barLook ??= StationBarLook.Read(content, styles.Station);
            StepStationBar(session, room, barLook, steps);
            if (_stationBar is { } bar)
            {
                var barAt = new Vector2I(readout ? top.X : countdownArea.End.X - styles.Station.Bar.Half, top.Y + (readout ? styles.Station.Top : styles.Station.UnderMap));
                bar.DrawOn(drawing, barAt);
                centre = new VisorPart(new Rect2I(bar.Covers.Position + barAt, bar.Covers.Size), bar.Clock.Updates / 60f, bar.Clock.OffSince / 60f);
            }
        }

        bool countdownShows = escape.IsShown && _stationBar is null;
        if (countdownShows)
        {
            Vector2I at = countdownAt;
            if (!onVisor)
            {
                // On a display larger than the standard screen it waits in the display's middle and settles under the map,
                // which keeps to the display's right edge: each way, it moves as far on the display as it moves between the
                // two on the standard screen.
                (int x, int y) = escape.ScreenPlace;
                at = new Vector2I(
                    x + right.X * (x - Escape.CentreX) / (Escape.SettledX - Escape.CentreX),
                    y + display.Margin.Y * (y - Escape.SettledY) / (Escape.CentreY - Escape.SettledY));
            }

            _countdownFrom ??= session.Clock.Updates;
            drawing.Picture(content.LoadTexture(_timerLabel), at + _timerLabelAt);
            Node2D timer = Timer(session);
            timer.Position = at;
            int hundredths = escape.Remaining;
            Write(_minutes, hundredths / 6000);
            Write(_seconds, hundredths / 100 % 60);
            Write(_hundredths, hundredths % 100);
            centre = new VisorPart(countdownArea, (session.Clock.Updates - _countdownFrom.Value) / 60f);
        }
        else
        {
            _countdownFrom = null;
        }

        if (_timer is not null)
            _timer.Visible = countdownShows;

        if (_visor is { } visor)
        {
            // The mark is about what she carries, and brings its own glow as that does.
            drawing.Glows = true;
            visor.Mark(drawing, readout ? null : MarkAbout(content, styles, selected), new Color(styles.Selection), VisorOptics.Moves(session.Configuration));
            // It lights its parts in turn: her energy, the weapon readout or the strip's items, and the map; and what is at the top as that comes.
            visor.Light(session, samus, [(PartArea(0), true), (itemsArea, true), (PartArea(2), false)], centre, countdownShows ? centre?.On : null,
                countdownShows && escape.Remaining <= styles.Countdown.RedFromHundredths, styles.LightMargin);
        }

        HudCanvasNode.Show(drawing);
        (_overlay ?? throw new InvalidOperationException("The HUD has not been presented.")).Refresh(session, ShowsControls);
        ShowWhiteOut(escape.Whitened);

        // A picture of the strip's: on the strip as it is, and off it the copy of it made for that.
        void Draw(string picture, Vector2I at)
        {
            if (classic)
                drawing.Picture(content.LoadTexture(picture), at);
            else
            {
                string copy = styles.Pictures.TryGetValue(picture, out string? copied) ? copied
                    : throw new ContentException(StylesFile, $"has no copy of the strip's picture {picture}.");
                drawing.EdgedPicture(content.LoadTexture(copy), at, Colors.White, glow: content.LoadMapOf(copy, "glow"));
            }
        }

        static void Write(Engine.Ui.PixelText? figures, int value) =>
            (figures ?? throw new InvalidOperationException("The countdown has not been made.")).Text = value.ToString("00", System.Globalization.CultureInfo.InvariantCulture);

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

    private HudCanvas HudCanvasNode => LaidIn.GetNode<HudCanvas>("Canvas");

    private MapView? MinimapNode => LaidIn.GetNodeOrNull<MapView>("Minimap");

    /// <summary>What its pictures, its map and its countdown are laid in: itself, or the visor while that is made.</summary>
    private Node LaidIn => _visor?.Drawn ?? this;

    /// <summary>The strip's black, shown in the CLASSIC style alone; the style shown; and the visor, while that is VISOR.</summary>
    private ScreenCover? _band;
    private HudStyle _style = HudStyle.Classic;
    private VisorHud? _visor;

    /// <summary>The update the escape's countdown was first shown on, since it last was not; none while it is not.</summary>
    private long? _countdownFrom;

    /// <summary>
    /// Shows <paramref name="style"/>: the strip's black with CLASSIC alone, and the visor, made for it, with VISOR alone, the
    /// pictures, the map and the countdown laid in it or taken out as it comes and goes.
    /// </summary>
    private void ShowStyle(HudStyle style)
    {
        if (style == _style)
            return;
        _style = style;
        ScreenCover band = _band ?? throw new InvalidOperationException("The HUD has not been presented.");
        band.Visible = style == HudStyle.Classic;
        DrawOwnPicture(style != HudStyle.Classic);
        _stationBar?.QueueFree();
        _stationBar = null;
        bool onVisor = style == HudStyle.Visor;
        if (onVisor == _visor is not null)
            return;
        Node?[] laid = [HudCanvasNode, MinimapNode, _timer];
        VisorHud? gone = _visor;
        if (onVisor)
        {
            _visor = new VisorHud(Layer);
            AddChild(_visor);
            _visor.ShowGlass(Visible);
            MoveChild(_visor, band.GetIndex() + 1);
        }
        else
        {
            _visor = null;
        }

        // Out of the visor they lie where the scene has them: the pictures and the map under the controls and the countdown.
        int at = band.GetIndex() + 1;
        foreach (Node child in laid.OfType<Node>())
        {
            // What is laid in the visor is no longer the scene's own.
            child.Owner = null;
            child.Reparent(LaidIn, keepGlobalTransform: false);
            if (_visor is null && child != _timer)
                MoveChild(child, at++);
        }

        gone?.QueueFree();
    }

    /// <summary>
    /// The picture the HUD is drawn in, with its visor's glass, in every style but CLASSIC: shown over the game's picture
    /// after the player's filter, which leaves it alone (#5174). None in CLASSIC, whose HUD is drawn in the game's picture
    /// and filtered with the room, as the cartridge's strip is part of its screen.
    /// </summary>
    private SubViewport? _ownPicture;

    /// <summary>Has the HUD drawn in a picture of its own, or in the game's picture.</summary>
    private void DrawOwnPicture(bool own)
    {
        if (own == _ownPicture is not null)
            return;
        if (_ownPicture is { } drawn)
        {
            // Back in the game's picture, the one it is in: the engine refuses no picture at all, and kept the one freed
            // below, which left CLASSIC with no HUD and crashed the game with VISOR.
            CustomViewport = GetViewport();
            _visor?.DrawGlassIn(null);
            drawn.QueueFree();
            _ownPicture = null;
            FollowAgain();
            return;
        }

        _ownPicture = new SubViewport
        {
            Name = "OwnPicture",
            TransparentBg = true,
            Disable3D = true,
            Size2DOverrideStretch = true,
            CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        AddChild(_ownPicture);
        FitOwnPicture();
        CustomViewport = _ownPicture;
        FollowAgain();
    }

    /// <summary>
    /// Keeps the HUD's own picture the size of the game's and laid out as it is, the standard screen where the display
    /// places it, and the visor's glass drawn in it.
    /// </summary>
    /// <remarks>Out of the tree, as its style is first shown, it has no picture yet, and is fitted as it is next processed.</remarks>
    /// <exception cref="InvalidOperationException">The HUD is not in a picture of the game's own.</exception>
    private void FitOwnPicture()
    {
        if (_ownPicture is not { } own || !IsInsideTree())
            return;
        var picture = GetViewport() as SubViewport
            ?? throw new InvalidOperationException("The HUD is drawn in a picture of its own only within the game's picture.");
        if (own.Size != picture.Size)
            own.Size = picture.Size;
        if (own.Size2DOverride != picture.Size2DOverride)
            own.Size2DOverride = picture.Size2DOverride;
        if (own.CanvasTransform != picture.CanvasTransform)
        {
            own.CanvasTransform = picture.CanvasTransform;
            FollowAgain();
        }

        _visor?.DrawGlassIn(own);
    }

    /// <summary>
    /// Has the HUD's layer take up its picture's layout again: a layer that follows its picture takes that up only as it is
    /// set to follow, not as the picture it is drawn in or that picture's layout changes.
    /// </summary>
    private void FollowAgain()
    {
        FollowViewportEnabled = false;
        FollowViewportEnabled = true;
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => FitOwnPicture();

    /// <summary>What marks the strip's item <paramref name="selected"/> on the visor goes about: its icon, and its count under it where it has one.</summary>
    private (int Left, int Right, int Top, int Bottom)? MarkAbout(ContentLibrary content, HudStylesData styles, string selected) =>
        _icons.Find(icon => icon.Selects == selected) is { } icon
            ? (icon.At.X - 2, icon.At.X + content.LoadTexture(icon.Picture).GetWidth() + 1, styles.Marker.Top,
                _counters.Exists(counter => counter.Amount == icon.Selects) ? styles.Marker.CountedBottom : styles.Marker.Bottom)
            : null;

    /// <summary>The bar of a station's work, while the visor shows one.</summary>
    private StationBar? _stationBar;

    /// <summary>
    /// Follows the stations of <paramref name="room"/> for an update: one at work that the bar has words for has a bar, a new
    /// one in place of another's that is done; and the bar goes once it has powered off, or at once where it is ending as a
    /// pause takes over play, which would hold it as it is under the pause's screen (#5151).
    /// </summary>
    private void StepStationBar(GameSession session, Room room, StationBarLook look, bool steps)
    {
        if (!steps)
            return;
        Engine.World.Objects.IShowsWork? working = room.Objects.OfType<Engine.World.Objects.IShowsWork>()
            .FirstOrDefault(thing => thing.WorkDone is not null && HasWordsFor(look.Data, thing.DoneMessage));
        if (working is { WorkDone: < 1 } && _stationBar is { Clock.Ending: true })
            End();
        if (_stationBar is null)
        {
            if (working is null)
                return;
            _stationBar = new StationBar(session.Text, look, working.DoneMessage);
            (_visor ?? throw new InvalidOperationException("A station's bar is shown on the visor alone.")).Drawn.AddChild(_stationBar);
            _barTells = Menus.StationMessages.BarReplacesMessage(session, working.DoneMessage);
        }

        _stationBar.Step(working?.WorkDone, _barTells, VisorOptics.Moves(session.Configuration));
        if (_stationBar.Clock.Gone || (_stationBar.Clock.Ending && session.PauseIsAsked))
            End();

        void End()
        {
            _stationBar?.QueueFree();
            _stationBar = null;
        }
    }

    /// <summary>Whether the bar shown tells that its station is done, in place of the station's message.</summary>
    private bool _barTells;

    // The weapon readout and her energy in its figures, for the other styles than CLASSIC; the style and the WEAPON they were
    // begun for; and the update they were last stepped on.
    private WeaponReadout _readout = new();
    private EnergyReadout _energyReadout = new();
    private (HudStyle Style, ReadoutSize Weapon) _readoutsFor;
    private long _readoutFrame = long.MinValue, _readoutHurt = long.MinValue / 2;
    private readonly AreaControl _readoutControl = new() { Name = "ReadoutControl", Presses = new HashSet<GameAction> { Actions.ItemSelect }, Visible = false };

    /// <summary>The channels of the readout's own sounds, one each, so that a tick does not cut off a count coming to nought.</summary>
    private const string TickChannel = "hud_count_tick", EmptiedChannel = "hud_count_emptied";

    /// <summary>
    /// Has the readouts read play, where it <paramref name="steps"/>, and draws them: her energy at the top left, and what
    /// she has selected at the bottom right, at the size <paramref name="weapon"/> sets, <paramref name="visorInset"/> further in on the visor, clear of the touch controls. Gives the
    /// column's place.
    /// </summary>
    private Rect2I DrawReadouts(
        GameSession session, Player samus, HudDrawing drawing, ReadoutLook look, Vector2I left, int visorInset, (int Energy, int Tanks) energy, string selected, ReadoutSize weapon, bool steps)
    {
        Inventory inventory = samus.Inventory;
        int scale = weapon == ReadoutSize.Large ? 2 : 1;
        Vector2I size = new Vector2I(WeaponReadoutRules.Column, WeaponReadoutRules.Height) * scale;
        int inset = look.Data.Inset + visorInset;
        Rect2I place = new(new Vector2I(session.Shown.Size.X - session.Shown.Margin.X - inset, session.Shown.Size.Y - inset) - size, size);
        place = _overlay?.Clear(place) ?? place;
        // The readout is a control too: pressing it steps what she has selected, as Select does.
        (_readoutControl.Position, _readoutControl.Size) = (place.Position, place.Size);
        if (steps)
        {
            // A hit flashes her figures, once; energy lost any other way does not.
            _energyReadout.Step(samus.HurtAt != _readoutHurt && session.Clock.Updates - samus.HurtAt <= 1);
            _readoutHurt = samus.HurtAt;
            ReadoutCues cues = _readout.Step(ReadingOf(samus, selected));
            if (cues.HasFlag(ReadoutCues.Emptied))
                session.Sounds.PlayMade(EmptiedChannel, session.Content.LoadSound(look.Data.EmptiedSound));
            if (cues.HasFlag(ReadoutCues.Tick))
                session.Sounds.PlayMade(TickChannel, session.Content.LoadSound(look.Data.TickSound));
        }

        _readout.Draw(drawing, look, place.Position, scale, inventory.Can, VisorOptics.Moves(session.Configuration));
        _energyReadout.Draw(drawing, look, left, energy.Energy, energy.Tanks, inventory.Amount(Amounts.ReserveEnergy),
            inventory.Capacity(Amounts.ReserveEnergy) / EnergyPerTank, inventory.Can(Abilities.AutoReserves));
        return place;
    }

    /// <summary>What the weapon readout reads of <paramref name="samus"/>: the things Select steps through are the game's own list of them, in its order.</summary>
    private static ReadoutInput ReadingOf(Player samus, string selected)
    {
        Inventory inventory = samus.Inventory;
        IReadOnlyDictionary<string, HandItemData> items = ((IHoldsItems)samus).HandItems;
        Dictionary<string, (int, int)> ammo = items.Keys.Where(item => inventory.Capacity(item) > 0)
            .ToDictionary(item => item, item => (inventory.Amount(item), inventory.Capacity(item)), StringComparer.Ordinal);
        Dictionary<string, string> fires = items.Where(item => (item.Value.FiresInBall ?? item.Value.Fires) is { Length: > 0 })
            .ToDictionary(item => item.Key, item => item.Value.FiresInBall ?? item.Value.Fires!, StringComparer.Ordinal);
        int chargeUpdates = samus.Weapons.All.FirstOrDefault(weapon => weapon.Name == Arsenal.Beam)?.ChargeUpdates ?? 0;
        float charge = chargeUpdates > 0 && samus.Weapons.ChargedFor > 0 ? Math.Min(1f, samus.Weapons.ChargedFor / (float)chargeUpdates) : -1;
        return new ReadoutInput(
            selected, ["", .. items.Keys.Where(item => ammo.ContainsKey(item) || inventory.Owns(item))], ammo, fires, samus.Weapons.Firings, charge,
            samus is IGrapples { LineIsOut: true } || samus is ILooksByXray { XrayIsOpen: true });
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
        HudValues values = content.Data<HudValues>(DataFile);
        _values = values;
        ContentLibrary.Made(DataFile, ReadValues);
    }
}
