using Engine.Content;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Wrecked Ship's low haze lying over the floor of the title's lab (#4536), in the look of a room's low haze
/// (<see cref="HazeLook"/>): thick over each floor and gone a little way up, thinning off a floor's ends. It is placed
/// on the title's floor and turns with it. Not the cartridge's, whose title has none. Presentation alone.
/// </summary>
/// <remarks>
/// Its data, the title's "haze", names the fog's "look" it drifts as, and its "floors", each a floor's top ("y") and
/// where it reaches across ("left" to "right"), in the floor's own points.
/// </remarks>
public partial class TitleHaze : Node2D
{
    /// <summary>How big a column of its ground is, in the floor's points: a quarter of a tile, so it keeps to a floor's ends.</summary>
    private const int ColumnSize = 4;

    /// <summary>How far above its highest floor it reaches, past where the haze is gone, in the floor's points.</summary>
    private const int Above = 80;

    /// <summary>How far beyond its floors it reaches, across and below, past where the haze is gone, in the floor's points.</summary>
    private const int Beyond = 32;

    /// <summary>What it covers, in its own points.</summary>
    private Vector2 _size;

    /// <summary>
    /// The haze over the floors in <paramref name="haze"/>, the title's haze data, drifting as the look it names in
    /// <paramref name="content"/> does.
    /// </summary>
    public static TitleHaze Over(ContentLibrary content, TitleHazeData haze)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(haze);
        (int Left, int Right, int Y)[] floors = [.. haze.Floors.Select(floor => (floor.Left, floor.Right, floor.Y))];
        if (floors.Length == 0)
            throw new InvalidOperationException("The title's haze names no floor to lie over.");
        int left = floors.Min(floor => floor.Left) - Beyond, right = floors.Max(floor => floor.Right) + Beyond;
        int top = floors.Min(floor => floor.Y) - Above, bottom = floors.Max(floor => floor.Y) + Beyond;
        int columns = (right - left + ColumnSize - 1) / ColumnSize, rows = (bottom - top + ColumnSize - 1) / ColumnSize;

        // Where the ground lies beneath each of its tiles: the floor its column's middle stands over, the same all the
        // way down; none where no floor is.
        Image ground = Image.CreateEmpty(columns, rows, false, Image.Format.Rgf);
        for (int column = 0; column < columns; column++)
        {
            int middle = left + column * ColumnSize + ColumnSize / 2;
            float at = HazeLook.NoGround;
            foreach ((int floorLeft, int floorRight, int y) in floors)
            {
                if (middle >= floorLeft && middle <= floorRight)
                    at = y - top;
            }

            for (int row = 0; row < rows; row++)
                ground.SetPixel(column, row, new Color(at, 0, 0));
        }

        return new TitleHaze
        {
            Name = "Haze",
            Position = new Vector2(left, top),
            _size = new Vector2(columns, rows) * ColumnSize,
            Material = HazeLook.LowHaze(Engine.World.OverlayEffect.ReadLook(content, haze.Look), ImageTexture.CreateFromImage(ground), ColumnSize),
        };
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawRect(new Rect2(Vector2.Zero, _size), Colors.White);
}
