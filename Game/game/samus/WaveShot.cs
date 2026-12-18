using Engine.Actors;
using Engine.Shared;
using Engine.World;

namespace Game;

/// <summary>
/// A shot of the beams that pass through walls and strike what they pass, the Wave Beam's and the Hyper Beam's. It moves
/// and strikes as any such shot does, but the blocks it strikes as it moves up or down are the ones the cartridge's
/// Wave scan reads (its $94:A3E4): those its leading strip spans, taken in the room's reading order from the strip's
/// first block. A strip past the room's right edge runs on into the next row's first blocks; one starting left of the
/// room starts at the last column of the cartridge's count of columns, rows below. So a shot by a side edge strikes
/// blocks along the far side of the room that it never comes near, and what stands on them, as a door's cap: the
/// cartridge's scan reaches a door cap's block as it reaches any other (Classic #409).
/// </summary>
/// <remarks>
/// The cartridge counts a coordinate within 65,536 pixels, so one left of the room's edge is near the end of that
/// count; takes the row within 256, multiplying it by the room's width with eight-bit operands; and steps the block's
/// place within 32,768. It reacts to no block for a strip spanning more than fifteen blocks after its first, for a shot
/// whose middle lies past the room's last screen across, or one whose leading edge lies past its last screen down.
/// Blocks the reading order finds past the room's grid it leaves alone, as Classic's port does.
/// <para>
/// Moving across, it strikes as any shot does but where its leading strip's top lies above the room's ceiling while its
/// middle does not. Then it reads as the cartridge's horizontal scan does (its $94:A2CA; Classic's WaveScanRead): from
/// the strip's top row, taken within the 256 rows of the count, one row further for each step, its place counted in
/// halves of a block within 65,536, the room's width added twice a step and once more a half when the first addition
/// ran past the count. A place on a block's second half reads halfway through that block (<see cref="Terrain.TakeHitHalfway"/>),
/// which in a room's right half is where the scan lands from the row above the ceiling on: the Speedless Speedway's
/// ceiling, which sets off a reaction on every update a shot reads it and so fills the room's object places (#4123).
/// </para>
/// </remarks>
public partial class WaveShot : Projectile
{
    /// <summary>The pixels within which the cartridge counts a coordinate.</summary>
    private const int CoordinateCycle = 65536;

    /// <summary>The rows within which the scan takes the row it starts from.</summary>
    private const int RowCycle = 256;

    /// <summary>The blocks along the rows within which the scan counts a block's place.</summary>
    private const int PlaceCycle = 32768;

    /// <summary>The most blocks after its first a strip may span for the scan to react to any.</summary>
    private const int LongestReach = 15;

    /// <summary>The pixels of a screen of the room, across and down.</summary>
    private const int ScreenPixels = 256;

    /// <summary>The halves of a block within which the horizontal scan counts its place.</summary>
    private const int HalfPlaces = 65536;

    /// <inheritdoc/>
    protected override void StrikeWithEdge(Room room, PixelRect edge, bool across, PixelRect reached)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (across)
        {
            if (edge.Top < 0 && Position.Y.Whole >= 0)
                StrikePastTheCeiling(room, edge);
            else
                base.StrikeWithEdge(room, edge, across, reached);
            return;
        }

        Terrain terrain = room.Terrain;
        int size = terrain.TileSize;
        int columns = terrain.WidthInPixels / size, rows = terrain.HeightInPixels / size;
        int left = Counted(edge.Left), right = Counted(edge.Right - 1), lead = Counted(edge.Top);
        int span = Counted(right - (left - left % size)) / size;
        if (span > LongestReach || Counted(Position.X.Whole) / ScreenPixels >= Screens(terrain.WidthInPixels) ||
            lead / ScreenPixels >= Screens(terrain.HeightInPixels))
        {
            return;
        }

        int first = lead / size % RowCycle * columns + left / size;
        for (int step = 0; step <= span; step++)
        {
            int place = (first + step) % PlaceCycle;
            (int column, int row) = (place % columns, place / columns);
            if (row >= rows)
                continue;
            var square = new PixelRect(column * size, row * size, size, size);
            if (StrikesTerrainNow)
                terrain.TakeHit(Hit, square);
            HitStandingThings(room, square);
        }
    }

    /// <summary>
    /// Strikes, moving across with the leading strip <paramref name="edge"/> reaching above the room's ceiling, what the
    /// cartridge's horizontal scan reads: a block itself where its place falls on the block's first half, and halfway
    /// through it where it falls on the second.
    /// </summary>
    private void StrikePastTheCeiling(Room room, PixelRect edge)
    {
        Terrain terrain = room.Terrain;
        int size = terrain.TileSize;
        int columns = terrain.WidthInPixels / size, rows = terrain.HeightInPixels / size;
        int top = Counted(edge.Top), bottom = Counted(edge.Bottom - 1), lead = Counted(edge.Left);
        int span = Counted(bottom - (top - top % size)) / size;
        if (span > LongestReach || Position.Y.Whole / ScreenPixels >= Screens(terrain.HeightInPixels) ||
            lead / ScreenPixels >= Screens(terrain.WidthInPixels))
        {
            return;
        }

        int width = columns % RowCycle;
        int place = (top / size % RowCycle * width + lead / size) * 2 % HalfPlaces;
        for (int step = 0; step <= span; step++)
        {
            if (step > 0)
            {
                int first = place + columns;
                place = (first + columns + (first >= HalfPlaces ? 1 : 0)) % HalfPlaces;
            }

            (int column, int row) = (place / 2 % columns, place / 2 / columns);
            if (row >= rows)
                continue;
            if (place % 2 != 0)
            {
                if (StrikesTerrainNow)
                    terrain.TakeHitHalfway(Hit, column, row);
                continue;
            }

            var square = new PixelRect(column * size, row * size, size, size);
            if (StrikesTerrainNow)
                terrain.TakeHit(Hit, square);
            HitStandingThings(room, square);
        }
    }

    /// <summary><paramref name="pixel"/> as the cartridge counts it, within <see cref="CoordinateCycle"/>.</summary>
    private static int Counted(int pixel) => (pixel % CoordinateCycle + CoordinateCycle) % CoordinateCycle;

    /// <summary>How many screens a room <paramref name="pixels"/> long covers.</summary>
    private static int Screens(int pixels) => (pixels + ScreenPixels - 1) / ScreenPixels;
}
