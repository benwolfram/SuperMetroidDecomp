using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture), or a low haze lying
/// over its floors (#4407), in the look of <see cref="HazeLook"/>, anchored in the room so it stays where it is as the
/// view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's
/// lights, whose shadows would show in it. With fog switched off (<see cref="Look.InDepth"/>) the overlay's own pictures
/// show, and a low haze, which the cartridge has not, shows nothing. Presentation alone: nothing of play reads it.
/// </summary>
public partial class RealFog : OverlayEffect
{
    private Room? _room;
    private ShaderMaterial? _look;

    /// <summary>Whether it is a low haze lying over the room's floor, not fog through the whole room.</summary>
    [Export]
    public bool Low { get; set; }

    /// <inheritdoc/>
    protected override Look? Own => Look.InDepth;

    /// <summary>A low haze is not the cartridge's: with fog switched off nothing of it shows (#4629).</summary>
    protected override bool ShowsPictures => !Low;

    /// <inheritdoc/>
    protected override Material? OwnMaterial => _look;

    /// <summary>Over what a room keeps hidden, too: fog reveals nothing of what lies behind the dark that hides it.</summary>
    protected override int OwnDepth => RoomDepth.Fog;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        OverlayLookData look = ReadLook(room.Content, LookFile);
        _look = Low ? HazeLook.LowHaze(look, GroundOf(room.Terrain), room.Terrain.TileSize) : HazeLook.Fog(look);
        // It takes no light of the room's (its own light mask is none): a light's shadows fall on all it lights, so a
        // closed door's would show in it as a dark box.
        base.OnSetup(room);
    }

    /// <summary>
    /// Where the ground lies beneath each tile of the room, for a low haze: the top of the first solid tile below it in
    /// its column, or for a solid tile the top of the rock it is part of (the solid tiles above it in its column, and
    /// itself), in the room's pixels, far above the room where there is none (no haze lies over a pit, nor on rock that
    /// reaches the room's top, with no air over it, which a haze lying there drew along the screen's top edge, #5183); a slope's top
    /// as its surface falls across it, so the haze lies along a stair, not in steps a tile wide (#4589); by the room's own collision (its
    /// shadows are not yet built as it is set up). One floor for the whole room, found down its middle, left the haze
    /// of a room of several floors ending in a straight line in the air across it, over the floor its middle stood on
    /// (the Wrecked Ship's Basement, #4407).
    /// </summary>
    private static ImageTexture GroundOf(Terrain terrain)
    {
        int size = terrain.TileSize, columns = terrain.WidthInPixels / size, rows = terrain.HeightInPixels / size;
        Image ground = Image.CreateEmpty(columns, rows, false, Image.Format.Rgf);
        var none = new Color(HazeLook.NoGround, 0, 0);
        for (int column = 0; column < columns; column++)
        {
            var solid = new bool[rows];
            for (int row = 0; row < rows; row++)
                solid[row] = terrain.IsSolidIn(new PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Climb);

            // The top of a tile of rock: where it lies at the tile's first pixel across, and how far it falls for each
            // pixel across, along a floor slope's surface, level at the tile's top elsewhere.
            Color TopOf(int row)
            {
                int first = column * size, last = first + size - 1;
                return terrain.SlopeRestRow(first, row * size, ceiling: false) is int left && terrain.SlopeRestRow(last, row * size, ceiling: false) is int right
                    ? new Color(left + 1, (right - left) / (float)(size - 1), 0)
                    : new Color(row * size, 0, 0);
            }

            // Rock takes the top of the rock it is part of: a tile buried in the floor is no ground of its own, and rock
            // that reaches the room's top has no top within it.
            Color top = none;
            for (int row = 0; row < rows; row++)
            {
                if (solid[row])
                {
                    if (row > 0 && !solid[row - 1])
                        top = TopOf(row);
                    ground.SetPixel(column, row, top);
                }
            }

            // The open takes the top of the first rock below it.
            Color below = none;
            for (int row = rows - 1; row >= 0; row--)
            {
                if (solid[row])
                    below = row == 0 || !solid[row - 1] ? TopOf(row) : below;
                else
                    ground.SetPixel(column, row, below);
            }
        }

        return ImageTexture.CreateFromImage(ground);
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => QueueRedraw();

    /// <inheritdoc/>
    protected override void DrawOwn()
    {
        if (_room is not { } room || !IsActive)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Rect2 area = new(shown.Left, shown.Top, shown.Width, shown.Height);
        // A low haze lies within the room, not over the dark about it.
        if (Low)
            area = area.Intersection(room.DrawnArea);
        DrawRect(new Rect2(area.Position.X - Position.X, area.Position.Y - Position.Y, area.Size.X, area.Size.Y), Colors.White);
    }
}
