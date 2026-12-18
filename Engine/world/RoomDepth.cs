namespace Engine.World;

/// <summary>
/// Where what a room shows is drawn against the rest of it, from the back to the front: the depths a room's
/// pictures lie at. Things at one depth are drawn in the order they stand in the room. A thing with a place of its
/// own against the room's tiles takes one of these in place of the depth of the room's things.
/// </summary>
public static class RoomDepth
{
    /// <summary>The colour shown wherever nothing of the room is drawn: behind everything.</summary>
    public const int BackdropColour = -200;

    /// <summary>The picture behind the room.</summary>
    public const int Backdrop = -100;

    /// <summary>In front of the backdrop and behind the room's tiles and everything standing in the room.</summary>
    public const int BehindRoom = -20;

    /// <summary>
    /// The room's mid-ground: its open tiles with pictures, walls the player walks in front of, behind its wall tiles
    /// and in front of what lies behind the room (<see cref="TerrainLayer"/>).
    /// </summary>
    public const int MidGround = -12;

    /// <summary>The room's wall tiles, which the room gives its terrain: what is solid, slopes and blocks.</summary>
    public const int Tiles = -10;

    /// <summary>
    /// The room's air, as a lamp's beam shows in it (<see cref="AirLight"/>): in front of all its tiles, mid-ground and
    /// wall, so it glows over the open part of a rock's edge tile as over the mid-ground beside it (it glows nowhere in
    /// rock, by how deep in rock each pixel lies), and behind everything that stands in the room.
    /// </summary>
    public const int Air = -9;

    /// <summary>
    /// In front of the room's tiles and behind everything standing in the room: where a thing puts what it shows
    /// behind the player and the rest, whatever order they stand in.
    /// </summary>
    public const int BehindThings = -5;

    /// <summary>
    /// In front of the room's tiles and behind everything standing in the room, what stands rearmost too: where
    /// something launched lies that all the room's own things are drawn over.
    /// </summary>
    public const int BehindAllThings = -7;

    /// <summary>Behind the things standing in the room at their own depth, and in front of what is behind them all.</summary>
    public const int FarBehindThings = -3;

    /// <summary>
    /// Everything standing in the room, in the order it stands there: the depth a thing has unless it says otherwise.
    /// The player is in front of it.
    /// </summary>
    public const int Things = 0;

    /// <summary>Behind the player and in front of the things standing in the room at their own depth.</summary>
    public const int JustBehindPlayer = 3;

    /// <summary>
    /// The player, whom the room gives this depth as it takes them in: so what stands behind them or in front of
    /// them does so whenever it came into the room.
    /// </summary>
    public const int Player = 5;


    /// <summary>In front of the player: what they pass behind, as a door's shutter or an enemy that stands in front of them.</summary>
    public const int InFrontOfThings = 10;

    /// <summary>In front of what stands in front of the player.</summary>
    public const int Frontmost = 12;

    /// <summary>
    /// What is launched and left in the room in play: shots, and what a shot or a death leaves. In
    /// front of everything standing in the room, what stands frontmost too, and behind the room's own front. A thing
    /// of these kinds that is told where it stands takes that place in its stead.
    /// </summary>
    public const int Launched = 13;

    /// <summary>
    /// In front of what is launched and left in the room, and behind the room's own front: where something lies that is
    /// drawn over Samus and over what is launched and still under the tiles drawn in front of the room's things, as
    /// Kraid's grown body is, which the ledge hides as he grows and the floor as he sinks.
    /// </summary>
    public const int OverLaunched = 14;

    /// <summary>
    /// The part of the picture behind the room that lies in front of the things standing in it, which a backdrop
    /// draws again there: behind the tiles' own such part.
    /// </summary>
    public const int BackdropInFront = 15;

    /// <summary>The part of the room's tiles that lies in front of the things standing in it.</summary>
    public const int TilesInFront = 20;

    /// <summary>
    /// What sight shows of the room's tiles where it sees them otherwise than they are shown, and the window it shows
    /// them through (the X-ray scope's beam): over every tile, those drawn in front of the room's things too, as it
    /// takes their place, and behind what lies in front of the room. At the player's depth the rock drawn in front of
    /// her covered all it showed, every hidden block being rock (#4514).
    /// </summary>
    public const int Sight = 21;

    /// <summary>In front of every tile of the room, the ones in front of its things too: where a pickup lies, a bomb of the player's, and an enemy whose data says so.</summary>
    public const int InFrontOfRoom = 30;

    /// <summary>
    /// A weapon's blast, drawn in depth or as its picture (what stands <see cref="Standing.Topmost"/>): over every
    /// tile, those drawn in front of the room's things too, so that a burst at a door is not cut by its shell nor one
    /// at a wall by the wall (the cartridge draws the bursts of Samus's shots and bombs over every tile, #4804); under
    /// what lies in front of the room, which the cartridge draws over its bursts, as a Draygon cannon's shield
    /// flashing as a missile strikes it.
    /// </summary>
    public const int Blasts = 25;

    /// <summary>
    /// A backdrop taken from the room's colours (<see cref="Backdrop.DarkensRoom"/>): over the room and everything in
    /// it, which it darkens, under its liquid, which the cartridge lays over the room with it.
    /// </summary>
    public const int TakenFromRoom = 40;

    /// <summary>
    /// What a room keeps hidden under black (<see cref="Objects.HiddenArea"/>) until it is revealed: over
    /// everything of the room, under its liquid and what is laid over the room, which lie over it as over what lies
    /// past the room's edges, so that it looks as that does, with no edge between them (#4605). Over its liquid, a
    /// cover in Halfie Climb's water stood out pure black against the water-tinted dark about it (#4602).
    /// </summary>
    public const int NotThere = 89;

    /// <summary>The room's liquid: over the room and what is in it, under the overlays.</summary>
    public const int Liquid = 90;

    /// <summary>What is laid over the whole room.</summary>
    public const int Overlay = 100;

    /// <summary>The fog laid over the room and what lies past its edges, over the room's overlays and a heat's shimmer near the view.</summary>
    public const int Fog = 201;

    /// <summary>
    /// What a room keeps hidden under a cover of its own rock (<see cref="Objects.HiddenArea.Cover"/>): over the
    /// <see cref="Fog"/> too, as the rock it shows would. Under it, a low haze lying on the hidden floor
    /// showed the hidden way's shape through the cover (#4534).
    /// </summary>
    public const int HiddenUnderRock = 202;

    /// <summary>
    /// Over all that is seen of the room, its liquid, overlays, fog and covers too, whatever draws them: where something
    /// lies that changes how the whole room is seen, as the darkening of a player's scope does. Under it, the scope's
    /// grey darkened the room but not its water drawn in depth, which stood out bright about the beam.
    /// </summary>
    public const int OverRoom = 203;

    /// <summary>The depth of a standing against the player.</summary>
    public static int Of(Standing standing) => standing switch
    {
        Standing.Rearmost => BehindThings,
        Standing.FarBehind => FarBehindThings,
        Standing.Behind => Things,
        Standing.JustBehind => JustBehindPlayer,
        Standing.InFront => InFrontOfThings,
        Standing.Frontmost => Frontmost,
        Standing.Hindmost => BehindAllThings,
        Standing.Foremost => Launched,
        Standing.Topmost => Blasts,
        _ => throw new ArgumentOutOfRangeException(nameof(standing), standing, "Undefined standing."),
    };

    /// <summary>
    /// Has <paramref name="node"/> stand so against the player, whatever it is a part of: a thing of the room, or one
    /// picture of a thing whose other pictures stand elsewhere.
    /// </summary>
    public static void Stand(Godot.Node2D node, Standing standing)
    {
        ArgumentNullException.ThrowIfNull(node);
        node.ZAsRelative = false;
        node.ZIndex = Of(standing);
    }
}
