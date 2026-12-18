namespace SuperMetroid.Core.Spatial;

/// <summary>Named conversions between room pixels and the room's block and screen grids.</summary>
public static partial class RoomGridConversions
{
    /// <summary>Blocks per room screen on each axis.</summary>
    public const int BlocksPerScreen = 16;

    /// <summary>The bits of a pixel's offset within its room screen, below the screen index.</summary>
    private const int ScreenPixelBits = 8;

    /// <summary>Pixels along a room screen's side.</summary>
    private const int ScreenPixels = 1 << ScreenPixelBits;

    /// <summary>Pixels along a block's side.</summary>
    public const int BlockPixels = 16;

    /// <summary>The last room pixel coordinate along an axis, 65535: the farthest a block can be read at.</summary>
    public const int LastPixel = ushort.MaxValue;

    /// <summary>Pixels along a half block's side.</summary>
    private const int HalfBlockPixels = 8;

    /// <summary>
    /// The room-pixel top-left corner of a block: each axis multiplied by 16, wrapping at
    /// sixteen bits, as the game's block-to-pixel paths do.
    /// </summary>
    public static Position16<RoomPixels> ToRoomPixels(this Position16<RoomBlocks> block) =>
        new(unchecked((ushort)(block.X * BlockPixels)), unchecked((ushort)(block.Y * BlockPixels)));

    /// <summary>
    /// The room-pixel origin of a screen cell: 256 pixels a screen along each axis, wrapping as room positions do.
    /// </summary>
    public static Position16<RoomPixels> ToRoomPixels(this Position16<RoomScreens> screen) =>
        new(unchecked((ushort)(screen.X * ScreenPixels)), unchecked((ushort)(screen.Y * ScreenPixels)));

    /// <summary>
    /// The room screen holding an unsigned room pixel coordinate, 0 through 65535: the index of its 256-pixel screen
    /// along that axis. A coordinate that wrapped above or left of the room reads as a screen past its far edge.
    /// </summary>
    public static int PixelToScreen(int pixel) => RequirePixel(pixel) >> ScreenPixelBits;

    /// <summary>
    /// A room pixel coordinate's offset within its 16-pixel block, 0 through 15. The coordinate is read as the
    /// sixteen-bit coordinate the game's arithmetic leaves, so a sum that wrapped below zero or past 65535 keeps the
    /// offset of its wrapped coordinate.
    /// </summary>
    public static int OffsetWithinBlock(int pixel) => unchecked((ushort)pixel) % BlockPixels;

    /// <summary>The first pixel of the 16-pixel block holding an unsigned room pixel coordinate.</summary>
    public static int BlockStart(int pixel) => RequirePixel(pixel) - OffsetWithinBlock(pixel);

    /// <summary>
    /// The centre pixel of the 16-pixel block holding an unsigned room pixel coordinate: the block's first pixel plus half
    /// a block.
    /// </summary>
    internal static int BlockCentre(int pixel) => BlockStart(pixel) + HalfBlockPixels;

    /// <summary>The centre pixel of the block holding a room pixel, on each axis.</summary>
    public static Position16<RoomPixels> ToBlockCentre(this Position16<RoomPixels> position) =>
        new(BlockCentre(position.X), BlockCentre(position.Y));

    /// <summary>A room pixel coordinate checked to be an unsigned sixteen-bit coordinate.</summary>
    private static int RequirePixel(int pixel) => Ensure.BetweenInclusive(0, LastPixel, pixel);

    /// <summary>A screen-grid size measured in blocks.</summary>
    public static Extent16<RoomBlocks> ToRoomBlocks(this Extent16<RoomScreens> size) =>
        new(checked((ushort)(size.X * BlocksPerScreen)), checked((ushort)(size.Y * BlocksPerScreen)));
}
