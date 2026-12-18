namespace Game.Tests.Movies;

/// <summary>
/// Where the cartridge keeps, in its memory, the things a movie's check reads from a record: the oracle's addresses.
/// They are named here for the check alone; the game knows none of them.
/// </summary>
public static class Cartridge
{
    /// <summary>The count of the cartridge's own frames.</summary>
    public const int NmiCounter = 0x05b6;

    /// <summary>
    /// The count of updates played, as a word, which the game's clock counts (<c>GameClock.Updates</c>); and its short
    /// count, as a byte, which a door starts over (<c>GameClock.ShortUpdates</c>).
    /// </summary>
    public const int UpdateCount = NmiCounter, ShortUpdateCount = 0x05b5;

    /// <summary>The random number.</summary>
    public const int Random = 0x05e5;

    /// <summary>The states of the sound handler's three libraries, a byte each: Samus's, the enemies', the room's.</summary>
    public const int SoundStates = 0x0649, SoundLibraries = 3;

    /// <summary>The room, by the address of its header.</summary>
    public const int Room = 0x079b;

    /// <summary>The view's left edge: its part of a pixel, then its whole pixels; and the same of its top edge.</summary>
    public const int ViewX = 0x0911, ViewY = 0x0915;

    /// <summary>What kind of moment it is: the title, play, a pause, a door, a message and the rest.</summary>
    public const int GameState = 0x0998;

    /// <summary>Equipment switched on and owned, then beams switched on and owned, as bits.</summary>
    public const int EquipmentOn = 0x09a2, EquipmentOwned = 0x09a4, BeamsOn = 0x09a6, BeamsOwned = 0x09a8;

    /// <summary>Energy and its capacity; missiles, super missiles and power bombs, each with its capacity; and the reserves' capacity and what they hold.</summary>
    public const int Energy = 0x09c2, EnergyCapacity = 0x09c4, Missiles = 0x09c6, MissileCapacity = 0x09c8,
        SuperMissiles = 0x09ca, SuperMissileCapacity = 0x09cc, PowerBombs = 0x09ce, PowerBombCapacity = 0x09d0,
        ReserveCapacity = 0x09d4, Reserve = 0x09d6;

    /// <summary>Samus's place: whole pixels across, the part of a pixel across, whole pixels down, the part of a pixel down.</summary>
    public const int SamusX = 0x0af6, SamusXPart = 0x0af8, SamusY = 0x0afa, SamusYPart = 0x0afc;

    /// <summary>The enemies' places in the cartridge's list: where the first begins, how far apart they lie, how many there are, and how much of each a record keeps.</summary>
    public const int Enemies = 0x0f78, EnemyStride = 64, EnemyPlaces = 32;

    /// <summary>Within an enemy's place: its kind (nought for an empty place), where it is, and its health.</summary>
    public const int EnemyKind = 0x00, EnemyX = 0x02, EnemyXPart = 0x04, EnemyY = 0x06, EnemyYPart = 0x08, EnemyHealth = 0x14;

    /// <summary>Within an enemy's place: its properties, and their flag that marks it for deletion, which empties the place on the next update.</summary>
    public const int EnemyProperties = 0x0e, EnemyMarkedForDeletion = 0x0200;

    /// <summary>Which way Samus faces: 4 for the left, 8 for the right. Kept by the wider layout and the starting memory only.</summary>
    public const int SamusFacing = 0x0a1e;

    /// <summary>Samus's pose, and the two of her standing at rest, facing right and facing left. Kept by the wider layout and the starting memory only.</summary>
    public const int SamusPose = 0x0a1c, StandingFacingRight = 0x01, StandingFacingLeft = 0x02;

    /// <summary>The words of Samus's speeds: down, as a part of a pixel then whole pixels; across; and across by momentum.</summary>
    public static readonly int[] SamusSpeeds = [0x0b2c, 0x0b2e, 0x0b42, 0x0b44, 0x0b46, 0x0b48];

    /// <summary>
    /// The room's liquid: where its surface lies with no tide, as a part of a pixel then whole pixels; how far its tide
    /// lifts or lowers it, the same; and how far its tide has turned.
    /// </summary>
    public const int LiquidLevelPart = 0x1976, LiquidLevel = 0x1978, TideOffsetPart = 0x1970, TideOffset = 0x1972, TidePhase = 0x1974;

    /// <summary>Within an enemy's place: the first of the six words its kind keeps of its own, A to F.</summary>
    public const int EnemyWords = 0x30;

    /// <summary>Within an enemy's place: how many turns it has taken.</summary>
    public const int EnemyTurns = 0x2c;

    /// <summary>
    /// The music: where its queue's first waiting entry is and where its next will go, each as twice its number (the
    /// queue is empty when the two agree); and the piece of the loaded set that plays, the set's theme being 5.
    /// </summary>
    public const int MusicQueueEnd = 0x0639, MusicQueueStart = 0x063b, MusicPiece = 0x07f5, ThemePiece = 0x05;

    /// <summary>The loaded set of music, by the cartridge's number for it: three times its place in the cartridge's list, counted from one at the title's.</summary>
    public const int MusicSet = 0x07f3;

    /// <summary>The game's names for the cartridge's sets of music, by the cartridge's numbers: built up as the movies meet them.</summary>
    public static readonly IReadOnlyDictionary<int, string> MusicSets = new Dictionary<int, string>
    {
        [0x0f] = "green_brinstar",
        [0x18] = "lower_norfair",
        [0x1b] = "maridia",
        [0x21] = "mother_brain",
    };

    /// <summary>
    /// The game's names for the pieces of the cartridge's sets other than their themes, by the set's number and the
    /// piece's: built up as the movies meet them.
    /// </summary>
    public static readonly IReadOnlyDictionary<(int Set, int Piece), string> MusicPieces = new Dictionary<(int Set, int Piece), string>
    {
        [(0x1b, 0x06)] = "west_maridia",
    };

    /// <summary>
    /// The screen's moving effects: each one's channels (none for an empty place) and the routine it runs each frame,
    /// and how many places there are. The one that moves lava and acid runs <see cref="LiquidEffect"/>; once a boss has
    /// stilled the room's liquid, none does.
    /// </summary>
    public const int ScreenEffectChannels = 0x18b4, ScreenEffectRoutines = 0x18f0, ScreenEffectPlaces = 6, LiquidEffect = 0xb3b0;

    /// <summary>
    /// Mother Brain's own words: her body's routine and its count, her brain's routine, her form, her pose, which of
    /// her parts push Samus away, the angles of her neck's two parts, whether it moves and how each part moves, how fast
    /// it turns, whether she drools and breathes, her walk's count and how long her brain shakes.
    /// </summary>
    public const int MotherBrainBodyRoutine = 0x0fa8, MotherBrainBodyCount = 0x0fb2, MotherBrainBrainRoutine = 0x0fe8,
        MotherBrainForm = 0x7800, MotherBrainPose = 0x7804, MotherBrainTouching = 0x7808, MotherBrainLowerNeck = 0x8040,
        MotherBrainUpperNeck = 0x8042, MotherBrainNeckMoves = 0x8062, MotherBrainLowerNeckMove = 0x8064,
        MotherBrainUpperNeckMove = 0x8066, MotherBrainNeckTurn = 0x8068, MotherBrainDrools = 0x7864,
        MotherBrainBreathes = 0x7868, MotherBrainWalk = 0x780e, MotherBrainBrainShake = 0x7840;

    /// <summary>Whether Mother Brain has had her room's turrets and the Rinkas' sources deleted.</summary>
    public const int MotherBrainTurretsDeleted = 0x783a;

    /// <summary>
    /// The room's blocks, a word each along the rows from its top-left: the block's type in its top four bits, of
    /// which nought is open air.
    /// </summary>
    public const int RoomBlocks = 0x10002, OpenAir = 0;

    /// <summary>
    /// The room's screens: how many across and down, and the scroll of each, a byte each along the rows: nought keeps
    /// the view out, one lets it in resting at the screen's top, two lets it in.
    /// </summary>
    public const int RoomScreensAcross = 0x07a9, RoomScreensDown = 0x07ab, RoomScrolls = 0xcd20;

    /// <summary>How many passes the enemies have had, as a word that wraps.</summary>
    public const int EnemyPasses = 0x0e44;

    /// <summary>The room's width in blocks.</summary>
    public const int RoomWidthInBlocks = 0x07a5;

    /// <summary>
    /// The room's objects (door caps, gates, items and the rest): each one's kind (nought for an empty place), and the
    /// block it stands at, as twice the block's number counted along the rows; and how many places there are.
    /// </summary>
    public const int RoomObjectKinds = 0x1c37, RoomObjectBlocks = 0x1c87, RoomObjectPlaces = 40;

    /// <summary>
    /// The item she has selected on the strip across the top of play, by its place there: nought for the beam alone,
    /// then the missiles, the super missiles, the power bombs, the grapple beam and the X-ray scope.
    /// </summary>
    public const int SelectedItem = 0x09d2;

    /// <summary>The game's names for the items of <see cref="SelectedItem"/>, by their places.</summary>
    public static readonly IReadOnlyList<string> SelectableItems =
        ["", Game.Data.Amounts.Missiles, Game.Data.Amounts.SuperMissiles, Game.Data.Amounts.PowerBombs, Game.Data.Equipment.GrappleBeam, Game.Data.Equipment.XrayScope];

    /// <summary>The game state of ordinary play, and of the pause's screens once they are up.</summary>
    public const int InPlay = 0x08, Paused = 0x0f;

    /// <summary>
    /// Which of the pause's screens is up (nought the map's, one the equipment's), and where the equipment's selector
    /// is: its group in the high byte and its line in the low, the first line of the first group nought.
    /// </summary>
    public const int PauseScreenShown = 0x0763, EquipmentScreen = 1, EquipmentSelector = 0x0755;

    /// <summary>The controller's R button, as the movie's controller word has it.</summary>
    public const int RButton = 0x0010;
}
