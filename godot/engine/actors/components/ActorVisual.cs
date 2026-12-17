using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// Shows an actor: the picture gameplay selects, which way it faces, whether it is flashing or tinted. It only shows.
/// Nothing here advances gameplay, and gameplay never reads anything back from it.
/// </summary>
[Tool]
public partial class ActorVisual : Node2D, Ui.IRecoloured
{
    /// <summary>The colours of its pictures shown as others, made the first time any is asked for.</summary>
    private Ui.Recolouring? _recolouring;

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<Shared.ColourSwap> swaps) => (_recolouring ??= new Ui.Recolouring(this)).Recolour(source, swaps);

    /// <summary>Whether it is showing changed colours that <paramref name="source"/> asked for.</summary>
    public bool ShowsColours(string source) => _recolouring?.Shows(source) == true;

    /// <summary>Whether the picture it is showing is at <paramref name="place"/> or in the folder that names.</summary>
    public bool ShowsPicturesIn(string place) =>
        Picture.Length > 0 && _content is { } content && Ui.Recolouring.LiesIn(content.Named(Picture), place);

    /// <summary>The picture shown before gameplay selects one, as a path within the assets tree; empty for none.</summary>
    [Export(PropertyHint.File)]
    public string Picture { get; set; } = "";

    /// <summary>Where the picture's top-left corner lies from the actor's origin, in whole pixels.</summary>
    [Export]
    public Vector2I PictureOffset
    {
        get => _pictureOffset;
        set
        {
            if (_pictureOffset == value)
                return;
            _pictureOffset = value;
            Redraw();
        }
    }

    private Vector2I _pictureOffset;

    /// <summary>
    /// The picture last loaded, and the library it was loaded from: shown again, it is not looked up again, and is drawn
    /// again only if it moved. A visual shows its picture every update, and its every texture was looked up each time (#4439).
    /// </summary>
    private (string Picture, ContentLibrary? From) _loaded = ("", null);

    /// <summary>Where the step of a timeline being shown puts its picture, beyond <see cref="PictureOffset"/>.</summary>
    private Vector2I _stepOffset;

    /// <summary>Where pictures are loaded from.</summary>
    private ContentLibrary? _content;

    /// <summary>The loaded picture being shown.</summary>
    private Texture2D? _texture;

    /// <summary>Whether the picture is mirrored left to right.</summary>
    private bool _mirrored;

    /// <summary>Which row of the picture shows at each row down from its top, when it is shown row by row.</summary>
    private IReadOnlyList<int?>? _rows;

    /// <summary>
    /// Gives the visual where to load pictures from, and loads from there the picture it shows. What it shows and
    /// where is left as it is: a visual that goes on from one room to the next, as the player's does through a door,
    /// is bound again to the next room's library with a timeline's step still showing.
    /// </summary>
    /// <summary>
    /// Whether the pictures it shows are kept by the library for as long as it, never let go of between rooms
    /// (<see cref="ContentLibrary.LoadKeptTexture"/>): the player's own, shown in every room.
    /// </summary>
    public bool KeepsPictures { get; set; }

    public void Bind(ContentLibrary content)
    {
        _content = content;
        Load();
    }

    /// <summary>Shows the picture at <paramref name="path"/>; empty shows nothing.</summary>
    public void Show(string path) => ShowAt(path, Vector2I.Zero);

    /// <summary>Shows the picture at <paramref name="path"/> where a timeline's step puts it, <paramref name="stepOffset"/> from its own offset.</summary>
    private void ShowAt(string path, Vector2I stepOffset)
    {
        ArgumentNullException.ThrowIfNull(path);
        bool moved = stepOffset != _stepOffset;
        (Picture, _stepOffset) = (path, stepOffset);
        if (path != _loaded.Picture || !ReferenceEquals(_content, _loaded.From))
            Load();
        else if (moved)
            Redraw();
    }

    /// <summary>Loads the picture it shows from its library, with the part of it in front if it has one, and has it drawn again.</summary>
    private void Load()
    {
        _loaded = (Picture, _content);
        bool shows = Picture.Length > 0 && _content is not null;
        if (shows)
        {
            ContentLibrary content = _content!;
            Func<string, Texture2D> load = KeepsPictures ? content.LoadKeptTexture : content.LoadTexture;
            _texture = load(Picture);
            _frontTexture = content.FrontOf(Picture) is { } front ? load(front) : null;
            _emissionTexture = content.MapOf(Picture, ContentLibrary.EmissionMap) is { } emission ? load(emission) : null;
        }
        else
        {
            (_texture, _frontTexture, _emissionTexture) = (null, null, null);
        }
        if (_frontTexture is not null && _front is null)
        {
            _front = new VisualFront { Name = "Front", Of = this, ZAsRelative = false, ZIndex = World.RoomDepth.TilesInFront - (FrontUnderCaps ? 1 : 0), UseParentMaterial = true };
            AddChild(_front, forceReadableName: false, InternalMode.Back);
        }

        Redraw();
    }

    /// <summary>
    /// The part of its picture that lies in front of the things standing in a room, where the picture has one beside
    /// it: a picture made from the room's blocks, as a station's display or a door's cap is.
    /// </summary>
    private Texture2D? _frontTexture;

    /// <summary>What draws that part at its own depth, made the first time a picture has one.</summary>
    private VisualFront? _front;

    /// <summary>Has the picture drawn again, the part of it in front too.</summary>
    private void Redraw()
    {
        QueueRedraw();
        _front?.QueueRedraw();
    }

    /// <summary>Shows the picture of a timeline's step, where the step puts it.</summary>
    public void Show(TimelineStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        ShowAt(step.Picture, new Vector2I(step.Offset.X, step.Offset.Y));
    }

    /// <summary>Mirrors the picture left to right, or not.</summary>
    public void Mirror(bool mirrored)
    {
        _mirrored = mirrored;
        Redraw();
    }

    /// <summary>
    /// Shows the picture row by row: at each row down from its top, the row of the picture named there, or nothing.
    /// For something that crumbles or falls apart. Null shows the picture whole again.
    /// </summary>
    public void ShowRows(IReadOnlyList<int?>? rows)
    {
        _rows = rows;
        Redraw();
    }

    /// <summary>Tints the picture; white leaves it as it is.</summary>
    public void Tint(Color colour) => Modulate = colour;

    /// <summary>Shows or hides the whole visual, as a flash does on alternate updates.</summary>
    public void SetShown(bool shown) => Visible = shown;

    /// <inheritdoc/>
    public override void _Ready()
    {
        // In the editor a scene shows its real art through the same path the game uses.
        if (Godot.Engine.IsEditorHint() && Picture.Length > 0 && _content is null)
            Bind(ContentLibrary.ForProject());
    }

    /// <summary>
    /// Whether the thing gives off its own light now (<see cref="SurfaceEmission"/>): then no other light falls on its
    /// picture, which would only pile onto its glow (the experiment of #3999). So while any of what glows of it says it
    /// does (<see cref="GivesOwnLightBy"/>): a jet ripper's flame and eye each glow by a map of their own.
    /// </summary>
    public bool GivesOwnLight => _givingLight.Count > 0;

    /// <summary>What glows of it and says it gives off light now.</summary>
    private readonly HashSet<object> _givingLight = [];

    /// <summary>
    /// Whether its thing throws the light thrown from behind the front (<see cref="World.BehindFront"/>): its beam
    /// does not fall on it, as a lamp worn does not light its wearer (<see cref="World.BehindFront.Thrower"/>).
    /// </summary>
    public bool ThrowsLight { get; set; }

    /// <summary>
    /// Whether part of its picture glows now (an eye, a flame): the rest is lit by the room's lights but not by that
    /// glow's own (<see cref="World.GlowLight"/>), which stands nearer to it than to anything.
    /// </summary>
    public bool GlowsInPart => _glowingInPart.Count > 0;

    /// <summary>What glows of it over part of its picture now.</summary>
    private readonly HashSet<object> _glowingInPart = [];

    /// <summary>Says whether <paramref name="glow"/>, something that glows of it, glows over part of its picture now.</summary>
    public void GlowsInPartBy(object glow, bool glows)
    {
        ArgumentNullException.ThrowIfNull(glow);
        if (glows)
            _glowingInPart.Add(glow);
        else
            _glowingInPart.Remove(glow);
    }

    /// <summary>Says whether <paramref name="giver"/>, something that glows of it, gives off light now.</summary>
    public void GivesOwnLightBy(object giver, bool gives)
    {
        ArgumentNullException.ThrowIfNull(giver);
        if (gives)
            _givingLight.Add(giver);
        else
            _givingLight.Remove(giver);
    }

    /// <summary>
    /// Whether the part of its picture drawn in front of the room's things lies under the doors' caps there, as a Draygon
    /// cannon's sparks do, which the cartridge draws behind the cap beside them.
    /// </summary>
    [Export]
    public bool FrontUnderCaps { get; set; }

    /// <summary>
    /// Whether it is lit as one body with its thing's other pictures wherever it is drawn: drawn in front of the player,
    /// it is still lit all over, not about its outline alone. Kraid's head, arm and foot, drawn over Samus as the
    /// cartridge draws them, are lit as his body behind her is; lit about their outlines, his head showed a flat shade
    /// against his body, flashing grey where his body flashed white. Botwoon's head, drawn in front of the room's things
    /// once out of its hole, took none of her visor's light and flashed grey (#4599).
    /// </summary>
    [Export]
    public bool LitAsOneBody { get; set; }

    /// <summary>
    /// Whether the lights falling on it catch its outline, as they catch a wall's face, whatever depth it is drawn at:
    /// a thing unseen in the dark, its colours shown see-through, whose outline alone the light shows. It takes every
    /// light that would fall on it behind the front, her visor's too, at whatever depth it is drawn: Ceres Ridley is
    /// drawn in front of the room's things. Its colours unseen, the light its outline
    /// catches is the light's own colour, not its colours'. Ridley's, until he has come out of the dark (#4550).
    /// </summary>
    public bool OutlineCatchesLight { get; set; }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (Godot.Engine.IsEditorHint())
            return;
        // The room's lights fall on the picture unless it gives off its own. Drawn in front of the room's things (in
        // front of the player), nearer than every light in the room, it is lit about its outline only, unless it is part
        // of the wall, as a door is (its thing stops light as rock does, BlocksLight): the light falls on
        // its face as on the rock's.
        _partOfWall ??= GetParent()?.GetChildren().OfType<BlocksLight>().Any() == true;
        bool inFront = Depth() >= World.RoomDepth.InFrontOfThings && !_partOfWall.Value && !LitAsOneBody;
        int lit = ThrowsLight ? World.BehindFront.ThrowerLit : World.BehindFront.Lit;
        LightMask = GivesOwnLight || inFront ? 0 : GlowsInPart ? lit & ~World.GlowLight.Mask : lit;
        bool edged = (!GivesOwnLight && inFront) || OutlineCatchesLight;
        if (edged && _edges is null)
        {
            _edges = new World.EdgeLight { Name = "Edges", Draws = on => DrawPicture(on, _texture, Transform2D.Identity), RedrawsEveryUpdate = true };
            AddChild(_edges, forceReadableName: false, InternalMode.Back);
        }

        if (_edges is not null)
        {
            _edges.Visible = edged;
            // An unseen thing's outline takes her visor's light too, however near it is drawn: Ceres Ridley, drawn in front
            // of the room's things, caught none of it (#4550).
            _edges.LightMask = inFront && !OutlineCatchesLight ? World.EdgeLight.FrontLit : ThrowsLight ? World.BehindFront.ThrowerLit : World.BehindFront.Lit;
            _edges.OwnColours = !OutlineCatchesLight;
        }
    }

    /// <summary>Whether its thing is part of the wall, stopping light as rock does; worked out the first time it is drawn.</summary>
    private bool? _partOfWall;

    /// <summary>The light about its outline, made the first time it is drawn in front of the room's things.</summary>
    private World.EdgeLight? _edges;

    /// <summary>The depth it is drawn at among the room's, its own and those above it that it is drawn relative to.</summary>
    private int Depth()
    {
        int depth = 0;
        for (Node? node = this; node is CanvasItem item; node = node.GetParent())
        {
            depth += item.ZIndex;
            if (!item.ZAsRelative)
                break;
        }

        return depth;
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawPicture(this, _texture, Transform2D.Identity);

    /// <summary>Draws the part of its picture that lies in front, for what shows it at that depth.</summary>
    internal void DrawFront(CanvasItem front) => DrawPicture(front, _frontTexture, Transform2D.Identity);

    /// <summary>The picture it is showing now; none while it shows nothing.</summary>
    internal Texture2D? ShownPicture => _texture;

    /// <summary>Whether the picture it is showing is mirrored left to right.</summary>
    internal bool ShownMirrored => _mirrored;

    /// <summary>Where the picture it is showing has its top-left corner from its own origin before it is mirrored: its own offset and its step's.</summary>
    internal Vector2I ShownOffset => PictureOffset + _stepOffset;

    /// <summary>The middle of the picture it is showing, from its own origin, mirrored as the picture is.</summary>
    internal Vector2 ShownMiddle
    {
        get
        {
            Vector2 size = _texture?.GetSize() ?? Vector2.Zero;
            Vector2I offset = ShownOffset;
            return new Vector2(_mirrored ? -offset.X - size.X / 2 : offset.X + size.X / 2, offset.Y + size.Y / 2);
        }
    }

    /// <summary>
    /// Draws the picture it is showing on <paramref name="on"/> where it lies, <paramref name="placed"/> being where it
    /// lies on <paramref name="on"/>, for what shows it again (a surface's glow).
    /// </summary>
    internal void DrawShownOn(CanvasItem on, Transform2D placed) => DrawPicture(on, _texture, placed);

    /// <summary>Whether its picture has a part drawn in front of the room's things (<see cref="VisualFront"/>).</summary>
    internal bool HasFront => _frontTexture is not null;

    /// <summary>The emission map of its picture now: what of it gives off light of its own; none for a picture without one.</summary>
    internal Texture2D? ShownEmission => _emissionTexture;

    private Texture2D? _emissionTexture;

    /// <summary>The map named <paramref name="map"/> of its picture now (<see cref="ContentLibrary.LoadMapOf"/>); none for a picture without one.</summary>
    internal Texture2D? ShownMap(string map) => map == ContentLibrary.EmissionMap ? _emissionTexture
        : Picture.Length > 0 && _content is not null ? _content.LoadMapOf(Picture, map) : null;

    /// <summary>Draws <paramref name="map"/>, a map of its picture, on <paramref name="on"/>, where the picture lies, it lying at <paramref name="placed"/> there.</summary>
    internal void DrawMapOn(CanvasItem on, Texture2D map, Transform2D placed) => DrawPicture(on, map, placed);

    /// <summary>
    /// Draws the part of its picture drawn in front of the room's things on <paramref name="on"/>, where that part lies,
    /// the picture lying at <paramref name="placed"/> there.
    /// </summary>
    internal void DrawFrontOn(CanvasItem on, Transform2D placed) => DrawPicture(on, _frontTexture, placed);

    /// <summary>
    /// Draws <paramref name="texture"/>, a picture the size of the one it shows (a mask of some of its pixels), on
    /// <paramref name="on"/> where its picture lies, it lying at <paramref name="placed"/> there, mirrored and row by row
    /// as the picture is.
    /// </summary>
    internal void DrawOverPicture(CanvasItem on, Texture2D texture, Transform2D placed) => DrawPicture(on, texture, placed);

    /// <summary>The colour <paramref name="pictured"/>, drawn in <paramref name="region"/> of its pictures, is shown as now, its changes of colours applied.</summary>
    internal Color ShownAs(Color pictured, int region) => _recolouring?.ShownAs(pictured, region) ?? pictured;

    /// <summary>
    /// The sides of the screen its picture is shown again beyond, so it reaches on into the wide screen (#4296): repeated,
    /// a picture [ABC] shown beyond both being [ABC][ABC][ABC], as stars are (#4518), or turned over against its own edge,
    /// [CBA][ABC][CBA], where <see cref="TurnsOverBeyond"/>. None until it is told.
    /// </summary>
    public SidesBeyond ShownBeyond
    {
        get => _shownBeyond;
        set
        {
            _shownBeyond = value;
            QueueRedraw();
        }
    }

    /// <summary>Whether what it shows beyond the screen is turned over against its edge rather than repeated.</summary>
    public bool TurnsOverBeyond
    {
        get => _turnsOverBeyond;
        set
        {
            _turnsOverBeyond = value;
            QueueRedraw();
        }
    }

    private SidesBeyond _shownBeyond;
    private bool _turnsOverBeyond;

    /// <summary>
    /// Draws one of its picture's textures where the picture lies, <paramref name="placed"/> being where its own place
    /// lies on <paramref name="on"/>, mirrored and row by row as the picture is, and again beyond each side it is shown
    /// beyond, repeated or turned over.
    /// </summary>
    private void DrawPicture(CanvasItem on, Texture2D? texture, Transform2D placed)
    {
        if (texture is null)
            return;
        var size = texture.GetSize();
        Vector2I offset = ShownOffset;
        DrawPictureAt(on, placed, texture, size, offset.X, offset.Y, turnedOver: false);
        // Its own left and right are the screen's, unless it is shown mirrored.
        SidesBeyond beyond = _shownBeyond;
        if (beyond.HasFlag(_mirrored ? SidesBeyond.Right : SidesBeyond.Left))
            DrawPictureAt(on, placed, texture, size, offset.X - size.X, offset.Y, turnedOver: _turnsOverBeyond);
        if (beyond.HasFlag(_mirrored ? SidesBeyond.Left : SidesBeyond.Right))
            DrawPictureAt(on, placed, texture, size, offset.X + size.X, offset.Y, turnedOver: _turnsOverBeyond);
        on.DrawSetTransformMatrix(placed);
    }

    /// <summary>
    /// Draws <paramref name="texture"/> of <paramref name="size"/> with its left edge at <paramref name="left"/> as the
    /// picture lies before it is mirrored, turned over in itself where <paramref name="turnedOver"/> says, and mirrored
    /// and row by row as the picture is. Turned over, it is drawn through a turn about its own middle, so where it lies
    /// never hangs on where a rectangle of a width below nought is drawn, which put the turned-over copies beyond a
    /// picture's sides one picture's width off (#4299).
    /// </summary>
    private void DrawPictureAt(CanvasItem on, Transform2D placed, Texture2D texture, Vector2 size, float left, float top, bool turnedOver)
    {
        if (_mirrored)
            (left, turnedOver) = (-(left + size.X), !turnedOver);
        Transform2D flip = turnedOver ? new Transform2D(new Vector2(-1, 0), new Vector2(0, 1), new Vector2(2 * left + size.X, 0)) : Transform2D.Identity;
        on.DrawSetTransformMatrix(placed * flip);
        Rect2 Across(float y, float height) => new(left, y, size.X, height);
        if (_rows is { } rows)
        {
            int count = Math.Min(rows.Count, (int)size.Y);
            for (int row = 0; row < count; row++)
            {
                if (rows[row] is { } source)
                    on.DrawTextureRectRegion(texture, Across(top + row, 1), new Rect2(0, source, size.X, 1));
            }

            return;
        }

        if (_bend is { } bend)
            texture = Bent(texture, bend, flip, Across(top, size.Y), bend.From is { } from ? _content?.LoadTexture(from.Picture) : null);

        on.DrawTextureRect(texture, Across(top, size.Y), tile: false);
    }

    /// <summary>
    /// The picture with a limb of it turned (<see cref="PictureBend"/>), on the picture's own pixel grid; none where it is
    /// drawn whole. A player's arm turned to aim between its pictures' ways is drawn so.
    /// </summary>
    public PictureBend? Bend
    {
        get => _bend;
        set
        {
            if (value == _bend)
                return;
            _bend = value;
            Redraw();
        }
    }

    private PictureBend? _bend;

    /// <summary>
    /// Pictures with a limb turned, made as they are asked for, by picture, bend, and how and where the picture is drawn;
    /// at most <see cref="BentKept"/>.
    /// </summary>
    private static readonly Dictionary<(Texture2D Picture, PictureBend Bend, Transform2D Flip, Rect2 Drawn), Texture2D> BentPictures = [];

    /// <summary>How many bent pictures are kept before all are let go and made again as asked.</summary>
    private const int BentKept = 512;

    /// <summary>
    /// <paramref name="picture"/> with the limb <paramref name="bend"/> gives cut out and drawn again turned about its
    /// joint, over the rest, the picture showing over <paramref name="drawn"/> before <paramref name="flip"/>: the turned
    /// limb keeps to the picture's own grid, as pixels and not as a smeared copy, and its colours stay those the palette
    /// knows. It is turned as pixel art is, from the limb's picture made eight times finer with its edges kept
    /// (<see cref="Finer"/>), so its outlines stay whole lines and do not crumble; a limb that leans
    /// (<see cref="PictureBend.Leans"/>) has each row slid whole pixels instead, every pixel of it kept. A limb from
    /// another picture (<paramref name="limbPicture"/>, the bend's <see cref="PictureBend.From"/>) is drawn in place of
    /// the one cut out. A picture with a surface and regions of its own keeps them, bent the same way, the surface's
    /// slopes turned with the limb, so light falls on the turned limb as on the rest of it.
    /// </summary>
    public static Texture2D Bent(Texture2D picture, PictureBend bend, Transform2D flip, Rect2 drawn, Texture2D? limbPicture)
    {
        // Drawn with its own limb for want of the other picture's, it is made again once that is there.
        bool kept = bend.From is null || limbPicture is not null;
        if (kept && BentPictures.TryGetValue((picture, bend, flip, drawn), out Texture2D? made))
            return made;
        if (BentPictures.Count >= BentKept)
            BentPictures.Clear();
        Image source = Pixels(picture);
        int width = source.GetWidth(), height = source.GetHeight();

        // The bend in the picture's own pixels: unflipped, and scaled from where it is drawn to its file.
        Transform2D unflip = flip.AffineInverse();
        Vector2 scale = new(width / drawn.Size.X, height / drawn.Size.Y);
        Vector2 InPicture(Vector2 at) => (unflip * at - drawn.Position) * scale;
        Vector2 joint = InPicture(bend.Joint);
        Vector2[] limb = [.. bend.Limb.Select(corner => InPicture(bend.Joint + corner))];
        float angle = flip.Determinant() < 0 ? -bend.Angle : bend.Angle;
        float lean = MathF.Tan(angle);

        // The limb drawn: the one cut out, or another picture's, mirrored about its joint where it says so.
        Texture2D limbFrom = picture;
        Vector2 limbJoint = joint;
        Vector2[] limbShape = limb;
        bool mirrored = false;
        if (bend.From is { } other && limbPicture is not null)
            (limbFrom, limbJoint, limbShape, mirrored) = (limbPicture, other.Joint, other.Limb, other.Mirrored);
        Image limbSource = Pixels(limbFrom);
        int limbWidth = limbSource.GetWidth(), limbHeight = limbSource.GetHeight();
        int[]? finer = bend.Leans ? null : Finer(limbFrom, limbSource);

        // For each pixel, whether the limb is cut out of it, and the limb's pixel that turns onto it with its colour.
        var cut = new bool[width * height];
        var turned = new (Vector2I From, Color Colour)?[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var at = new Vector2(x + 0.5f, y + 0.5f);
                cut[(y * width) + x] = Geometry2D.IsPointInPolygon(at, limb);
                // Behind the rest of the picture, it shows only where that is clear.
                if (bend.Behind && !cut[(y * width) + x] && source.GetPixel(x, y).A > 0)
                    continue;
                Vector2 off = at - joint;
                off = bend.Leans ? new Vector2(off.X + MathF.Round(off.Y * lean), off.Y) : off.Rotated(-angle);
                Vector2 from = limbJoint + (mirrored ? new Vector2(-off.X, off.Y) : off);
                int fromX = (int)MathF.Floor(from.X), fromY = (int)MathF.Floor(from.Y);
                if (fromX < 0 || fromY < 0 || fromX >= limbWidth || fromY >= limbHeight || !Geometry2D.IsPointInPolygon(from, limbShape))
                    continue;
                // Made finer, a pixel's corner may be its neighbour's: all its layers are read from that pixel.
                if (finer is not null)
                {
                    int pixel = finer[((int)(from.Y * FinerBy) * limbWidth * FinerBy) + (int)(from.X * FinerBy)];
                    (fromX, fromY) = (pixel % limbWidth, pixel / limbWidth);
                }

                Color colour = limbSource.GetPixel(fromX, fromY);
                if (colour.A > 0)
                    turned[(y * width) + x] = (new Vector2I(fromX, fromY), colour);
            }
        }

        // One layer of the picture bent so; a surface's slopes turn, and mirror, with the limb. Its green is up, so a
        // turn clockwise on the screen turns its slopes the other way about in red and green.
        ImageTexture Layer(Image own, Image? limbs, bool surface)
        {
            Image bent = (Image)own.Duplicate();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (cut[(y * width) + x])
                        bent.SetPixel(x, y, surface ? new Color(0.5f, 0.5f, 1) : Colors.Transparent);
                    if (turned[(y * width) + x] is not { } limbPixel)
                        continue;
                    Color colour = limbs is null ? limbPixel.Colour : limbs.GetPixel(limbPixel.From.X, limbPixel.From.Y);
                    if (surface && !bend.Leans)
                    {
                        var slope = new Vector2((colour.R * 2) - 1, (colour.G * 2) - 1);
                        slope = (mirrored ? new Vector2(-slope.X, slope.Y) : slope).Rotated(-angle);
                        colour = new Color((slope.X + 1) / 2, (slope.Y + 1) / 2, colour.B, colour.A);
                    }

                    bent.SetPixel(x, y, colour);
                }
            }

            return ImageTexture.CreateFromImage(bent);
        }

        ImageTexture? Other(Texture2D? own, Texture2D? limbs, bool surface) =>
            own is null || limbs is null || own.GetWidth() != width || own.GetHeight() != height
                || limbs.GetWidth() != limbWidth || limbs.GetHeight() != limbHeight
                ? null
                : Layer(Pixels(own), Pixels(limbs), surface);

        ImageTexture colours = Layer(source, null, surface: false);
        made = picture is CanvasTexture whole && limbFrom is CanvasTexture limbWhole
            ? new CanvasTexture
            {
                DiffuseTexture = colours,
                NormalTexture = Other(whole.NormalTexture, limbWhole.NormalTexture, surface: true) ?? whole.NormalTexture,
                SpecularTexture = Other(whole.SpecularTexture, limbWhole.SpecularTexture, surface: false) ?? whole.SpecularTexture,
                SpecularColor = whole.SpecularColor,
                SpecularShininess = whole.SpecularShininess,
                TextureFilter = whole.TextureFilter,
                TextureRepeat = whole.TextureRepeat,
            }
            : colours;
        if (kept)
            BentPictures[(picture, bend, flip, drawn)] = made;
        return made;
    }

    /// <summary>How many times finer a limb's picture is made before it is turned (<see cref="Finer"/>).</summary>
    public const int FinerBy = 8;

    /// <summary>Limb pictures made finer, by picture, made once each; at most <see cref="FinerKept"/>.</summary>
    private static readonly Dictionary<Texture2D, int[]> FinerPictures = [];

    /// <summary>How many finer pictures are kept before all are let go and made again as asked.</summary>
    private const int FinerKept = 8;

    /// <summary>
    /// <paramref name="pixels"/>, the colours of <paramref name="picture"/>, <see cref="FinerBy"/> times finer, row by
    /// row, each fine pixel giving the picture's pixel (its row times the picture's width, plus its column) whose colour,
    /// surface and shine it takes: doubled three times, each doubling keeping edges as lines (a pixel's corner takes the
    /// pixel of the two neighbours that meet at it where they agree and the opposite ones differ). Turned from this, a
    /// limb's outline stays whole.
    /// </summary>
    public static int[] Finer(Texture2D picture, Image pixels)
    {
        if (FinerPictures.TryGetValue(picture, out int[]? made))
            return made;
        if (FinerPictures.Count >= FinerKept)
            FinerPictures.Clear();
        int width = pixels.GetWidth(), height = pixels.GetHeight();
        var colours = new Color[width * height];
        var fine = new int[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                (colours[(y * width) + x], fine[(y * width) + x]) = (pixels.GetPixel(x, y), (y * width) + x);
        }

        bool Same(int one, int other) => (colours[one].A == 0 && colours[other].A == 0) || colours[one] == colours[other];
        for (int by = 1; by < FinerBy; by *= 2)
        {
            var doubled = new int[width * 2 * height * 2];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int here = fine[(y * width) + x];
                    int above = y > 0 ? fine[((y - 1) * width) + x] : here, below = y < height - 1 ? fine[((y + 1) * width) + x] : here;
                    int left = x > 0 ? fine[(y * width) + x - 1] : here, right = x < width - 1 ? fine[(y * width) + x + 1] : here;
                    bool edges = !Same(left, right) && !Same(above, below);
                    int at = (y * 2 * width * 2) + (x * 2);
                    doubled[at] = edges && Same(left, above) ? left : here;
                    doubled[at + 1] = edges && Same(above, right) ? right : here;
                    doubled[at + (width * 2)] = edges && Same(left, below) ? left : here;
                    doubled[at + (width * 2) + 1] = edges && Same(below, right) ? right : here;
                }
            }

            (fine, width, height) = (doubled, width * 2, height * 2);
        }

        return FinerPictures[picture] = fine;
    }

    /// <summary>The pixels of <paramref name="picture"/>, its colours' where it has a surface too, uncompressed.</summary>
    private static Image Pixels(Texture2D picture)
    {
        Image pixels = (picture is CanvasTexture { DiffuseTexture: { } colours } ? colours : picture).GetImage();
        if (pixels.IsCompressed())
            pixels.Decompress();
        return pixels;
    }
}
