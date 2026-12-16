using System.Collections.Immutable;
using Engine.Content;
using Engine.Shared;

namespace Engine.World;

/// <summary>
/// A kind of reactive tile, as a combination of the block rules and nothing else: whether it is solid, what breaks
/// it, whether it comes back, what hides it, and what touching it does. The rules are the engine's; the hit kinds a
/// block type names are the game's.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "solid": true,
///   "broken_by": ["beam", "missile"],
///   "breaks_when_stood_on": false,
///   "regrows_after": 240,
///   "records": "wall_broken",
///   "hidden_until": ["bomb"],
///   "revealed_by_sight": true,
///   "contact": "nothing", "contact_hit": 0, "contact_speed": 0, "carries_only_level": false, "spares_body_powers": false,
///   "hurts_only_under": "heavy_spikes_hurt_unpowered",
///   "pictures": { "intact": "tiles/{graphics}/87.png" },
///   "hides_again": true,
///   "breaking": { "steps": [ { "picture": "tiles/{graphics}/83.png", "updates": 4 } ] },
///   "regrowing": { "steps": [ { "picture": "tiles/{graphics}/85.png", "updates": 4 } ] },
///   "break_sound": "enemy_block_crumble",
///   "break_sound_by_kind": { "power_bomb": "enemy_block_crumble:low" }
/// }
/// </code>
/// A block is drawn with the picture of the tile it lies on, at each tile it covers. One whose type gives an "intact"
/// picture starts hidden and shows that picture, at each of its tiles, once it has been revealed or has broken and
/// come back; a "hidden" picture is shown in place of its tiles' own until then. A block of several tiles whose
/// tiles differ once it is known gives, in place of "intact", "intact_parts": a picture for each tile, row by row.
/// One that "hides_again" comes back from breaking looking like plain terrain once more. "breaking" is the timeline shown,
/// at each of its tiles, from the moment it breaks, and "regrowing" the one whose end is the moment it comes back;
/// "regrows_after" counts from the break to the return and takes in both. One that "blocks_while_crumbling" goes on
/// blocking for as long as either timeline's pictures show, and lets things through only between them. One that
/// "stays_solid" goes on blocking for good once broken: only what it shows changes, and nothing strikes it again. A
/// step of "breaking" may give "pictures" in place of "picture": one for each of the block's tiles, row by row, for a
/// block of several tiles whose tiles differ as it breaks. The fact a type "records" is recorded on the update after
/// the last picture of its breaking has shown, and at once where it has no breaking. "break_sound" is heard as it breaks,
/// unless the hit that broke it carries a kind "break_sound_by_kind" names, the first listed of them: then that
/// kind's sound is.
/// A block that pulls down may say more, as quicksand does: "moving_contact_speed" for what is rising or falling in
/// it, "rise_limit", "holds_up", "stops_vertical_speed", "feet_only", "stops_momentum", "stops_body_powers" for the body
/// powers whose bearer it stops outright, "standing_limit" for the most one who stands still
/// is pressed down into it on an update, and under "eased" the equipment ("by") that eases it with the three numbers
/// it has for one who wears it.
/// </remarks>
public sealed class BlockType
{
    /// <summary>The data file this type was read from.</summary>
    public string File { get; private init; } = "";

    /// <summary>Whether an intact block is solid.</summary>
    public bool Solid { get; private init; }

    /// <summary>The hit kinds that break it. A hit carrying any of them does.</summary>
    public ImmutableHashSet<HitKind> BrokenBy { get; private init; } = [];

    /// <summary>Whether being stood on breaks it.</summary>
    public bool BreaksWhenStoodOn { get; private init; }

    /// <summary>
    /// Whether the block stands only by a room object it raises as it is met: it takes one of the room's object places
    /// as it is touched or struck, and with none free and none held it is as air ("held_by_room_object"). This game's
    /// crumble, Speed Booster and bomb blocks are, as the cartridge's special and bombable blocks fall back to air when
    /// no PLM can be spawned for them.
    /// </summary>
    public bool HeldByRoomObject { get; private init; }

    /// <summary>
    /// Whether what the block does to whoever is in it is done by a room object it raises for one turn at each point of
    /// them it is found at, on every update ("acts_by_room_object"): with none of the room's object places free there,
    /// it does nothing there. This game's sand is, as the cartridge's sand is a PLM.
    /// </summary>
    public bool ActsByRoomObject { get; private init; }

    /// <summary>How many updates it lasts once stood on, the update it is first stood on being the first, before it breaks.</summary>
    public int StoodOnUpdates { get; private init; }

    /// <summary>
    /// For a block that can be latched onto once: how many updates after it is first latched onto it breaks, whether
    /// or not it is still held; zero for one that breaks when it is let go of.
    /// </summary>
    public int LatchedUpdates { get; private init; }

    /// <summary>How many updates after breaking it regrows; zero means it stays gone until its room is next set up.</summary>
    public int RegrowsAfter { get; private init; }

    /// <summary>The hit kinds that reveal it while hidden; empty when no hit does.</summary>
    public ImmutableHashSet<HitKind> HiddenUntil { get; private init; } = [];

    /// <summary>Whether a revealing ability shows it for what it is, while hidden, for as long as it sees it.</summary>
    public bool RevealedBySight { get; private init; }

    /// <summary>
    /// Whether it starts hidden: looking like plain terrain until revealed. One that something reveals does, and so does
    /// one with a picture to show for what it is.
    /// </summary>
    public bool StartsHidden => HiddenUntil.Count > 0 || RevealedBySight || IntactPicture.Length > 0;

    /// <summary>What touching it does.</summary>
    public BlockContact Contact { get; private init; }

    /// <summary>For a block that hurts, the damage each update, in hundredths of a point; for one that carries or pulls, unused.</summary>
    public int ContactDamageHundredths { get; private init; }

    /// <summary>
    /// For a block that hurts, the damage of the hit touching it delivers; zero for one that only does ongoing damage.
    /// What was hit is safe for a moment afterwards, as after any hit, so the block does not hit again at once.
    /// </summary>
    public int ContactHit { get; private init; }

    /// <summary>
    /// For a block that hurts, whether it spares a player whose body is an attack on that update: one of its body
    /// powers is at work, as this game's spike air spares Samus in a shinespark, a boost or a screw attack.
    /// </summary>
    public bool SparesBodyPowers { get; private init; }

    /// <summary>
    /// For a block that hurts, the name of the game's rule it hurts under, and under no other; empty for one that
    /// always hurts. It names a decision, answered as any is (<see cref="Decision"/>).
    /// </summary>
    public string HurtsOnlyUnder { get; private init; } = "";

    /// <summary>For a block that carries or pulls, how far each update; rightward or downward when positive.</summary>
    public Pixels ContactSpeed { get; private init; }

    /// <summary>For a block that carries: whether it carries only what is not rising or falling by a whole pixel or more an update.</summary>
    public bool CarriesOnlyLevel { get; private init; }

    /// <summary>For a block that pulls: how far each update it pulls what is rising or falling in it; what stands still it pulls by <see cref="ContactSpeed"/>.</summary>
    public Pixels MovingContactSpeed { get; private init; }

    /// <summary>For a block that pulls: the fastest it lets what is in it rise; zero for no limit.</summary>
    public Pixels RiseLimit { get; private init; }

    /// <summary>
    /// For a block that pulls: the most a player standing still is pressed down on an update whose press would leave
    /// the bottom row of their body in this block; zero for no limit. Sand's surface has one: who stands on it sinks
    /// a little at a time until their feet are through it.
    /// </summary>
    public Pixels StandingLimit { get; private init; }

    /// <summary>For a block that pulls: whether what has its feet in it stands there as on ground, and does not fall through it.</summary>
    public bool HoldsUp { get; private init; }

    /// <summary>
    /// For a block that pulls: whether a move that reaches it, whichever way, ends the speed up and down of what made
    /// it, without holding it up. What is in it is still in the air, and goes down by the block's pull alone.
    /// </summary>
    public bool StopsVerticalSpeed { get; private init; }

    /// <summary>For a block that pulls: whether it pulls only what has its feet in it.</summary>
    public bool PullsFeetOnly { get; private init; }

    /// <summary>For a block that pulls: whether what is in it loses its momentum.</summary>
    public bool StopsMomentum { get; private init; }

    /// <summary>For a block that pulls: the equipment that eases it; empty for none.</summary>
    public IReadOnlyList<string> EasedBy { get; private init; } = [];

    /// <summary>
    /// The body powers whose bearer this block stops outright, by their names: a player with one of them active who
    /// moves down so that the bottom row of their body would end in the block does not move at all, and is stopped
    /// as by ground. None for a block that lets every body in.
    /// </summary>
    public IReadOnlyList<string> StopsBodyPowers { get; private init; } = [];

    /// <summary>What <see cref="ContactSpeed"/>, <see cref="MovingContactSpeed"/> and <see cref="RiseLimit"/> are for one whose equipment eases it.</summary>
    public (Pixels ContactSpeed, Pixels MovingContactSpeed, Pixels RiseLimit) Eased { get; private init; }

    /// <summary>
    /// The pictures shown while intact and revealed: one for every tile of it, or one for each of its tiles, row by
    /// row; none for the pictures of the tiles it lies on.
    /// </summary>
    public IReadOnlyList<string> IntactPictures { get; private init; } = [];

    /// <summary>The picture the first of its tiles shows while intact and revealed; empty for the picture of the tile it lies on.</summary>
    public string IntactPicture => IntactPictures.Count > 0 ? IntactPictures[0] : "";

    /// <summary>The picture one of its tiles shows while intact and revealed, by the tile's place in it, row by row.</summary>
    public string IntactPictureOf(int part) => IntactPictures.Count == 0 ? "" : IntactPictures.Count == 1 ? IntactPictures[0]
        : part >= 0 && part < IntactPictures.Count ? IntactPictures[part]
        : throw new ContentException(File, $"gives {IntactPictures.Count} pictures for the tiles of a block that has more of them");

    /// <summary>Whether it is hidden again when it comes back from breaking.</summary>
    public bool HidesAgain { get; private init; }

    /// <summary>Whether it goes on blocking, broken, for as long as the pictures of its breaking or of its regrowing show.</summary>
    public bool BlocksWhileCrumbling { get; private init; }

    /// <summary>Whether it goes on blocking for good once broken ("stays_solid"): only what it shows changes.</summary>
    public bool StaysSolid { get; private init; }

    /// <summary>
    /// The fact recorded once it has broken, by name ("records"); empty for none: a wall whose breaking the game
    /// remembers. It is recorded on the update after the last picture of its breaking has shown, and as it breaks
    /// where it has no breaking.
    /// </summary>
    public string Records { get; private init; } = "";

    /// <summary>
    /// For each step of its breaking, the pictures the step gives for each of the block's tiles, row by row
    /// ("pictures"); none for a step that gives one picture for every tile.
    /// </summary>
    private IReadOnlyList<IReadOnlyList<string>> BreakingParts { get; init; } = [];

    /// <summary>The picture one of its tiles shows at a step of its breaking, by the step's place and the tile's place in the block, row by row.</summary>
    /// <exception cref="ContentException">The step gives pictures for fewer tiles than the block has.</exception>
    public string BreakingPictureOf(int step, int part)
    {
        FrameTimeline breaking = Breaking ?? throw new InvalidOperationException($"The block type {File} has no breaking.");
        IReadOnlyList<string> parts = BreakingParts[step];
        if (parts.Count == 0)
            return breaking.Steps[step].Picture;
        return part >= 0 && part < parts.Count ? parts[part]
            : throw new ContentException(File, $"gives {parts.Count} pictures at a step of its breaking for the tiles of a block that has more of them");
    }

    /// <summary>The picture shown while hidden; empty for the pictures of the tiles it lies on.</summary>
    public string HiddenPicture { get; private init; } = "";

    /// <summary>The pictures shown from the moment it breaks; null for one that is gone at once.</summary>
    public FrameTimeline? Breaking { get; private init; }

    /// <summary>The pictures shown up to the moment it comes back; null for one that is back at once.</summary>
    public FrameTimeline? Regrowing { get; private init; }

    /// <summary>The sound of it breaking, by name, where what broke it has none of its own here; empty for none.</summary>
    public string BreakSound { get; private init; } = "";

    /// <summary>The sounds of it breaking under a hit of a kind, by name, in the order its data lists them.</summary>
    public IReadOnlyList<(HitKind Kind, string Sound)> BreakSoundsByKind { get; private init; } = [];

    /// <summary>
    /// The sound of it breaking, by name: under <paramref name="hit"/>, the sound of the first listed kind the hit
    /// carries, and otherwise, or broken by nothing that is a hit, its plain one. Empty for none.
    /// </summary>
    public string BreakSoundFor(Hit? hit)
    {
        if (hit is not null)
        {
            foreach ((HitKind kind, string sound) in BreakSoundsByKind)
            {
                if (hit.Carries(kind))
                    return sound;
            }
        }

        return BreakSound;
    }

    /// <summary>Reads a block type from its data file.</summary>
    public static BlockType Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new BlockTypeData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data, path));
    }

    /// <summary>The kind of block <paramref name="data"/> writes, read from the file <paramref name="file"/>.</summary>
    /// <exception cref="InvalidDataException">It gives a negative number of updates.</exception>
    public static BlockType From(BlockTypeData data, string file)
    {
        ArgumentNullException.ThrowIfNull(data);
        static ImmutableHashSet<HitKind> Kinds(List<string>? kinds) => [.. (kinds ?? []).Select(kind => new HitKind(kind))];

        BlockPicturesData? pictures = data.Pictures;
        BlockEasingData? eased = data.Eased;
        var type = new BlockType
        {
            File = file,
            Solid = data.Solid,
            BrokenBy = Kinds(data.BrokenBy),
            BreaksWhenStoodOn = data.BreaksWhenStoodOn ?? false,
            HeldByRoomObject = data.HeldByRoomObject ?? false,
            ActsByRoomObject = data.ActsByRoomObject ?? false,
            StoodOnUpdates = data.StoodOnUpdates ?? 0,
            LatchedUpdates = data.LatchedUpdates ?? 0,
            RegrowsAfter = data.RegrowsAfter ?? 0,
            BlocksWhileCrumbling = data.BlocksWhileCrumbling ?? false,
            Records = data.Records ?? "",
            HiddenUntil = Kinds(data.HiddenUntil),
            RevealedBySight = data.RevealedBySight ?? false,
            Contact = data.Contact ?? BlockContact.Nothing,
            ContactDamageHundredths = data.ContactDamageHundredths ?? 0,
            ContactHit = data.ContactHit ?? 0,
            SparesBodyPowers = data.SparesBodyPowers ?? false,
            HurtsOnlyUnder = data.HurtsOnlyUnder ?? "",
            ContactSpeed = data.ContactSpeed ?? Pixels.Zero,
            CarriesOnlyLevel = data.CarriesOnlyLevel ?? false,
            MovingContactSpeed = data.MovingContactSpeed ?? data.ContactSpeed ?? Pixels.Zero,
            RiseLimit = data.RiseLimit ?? Pixels.Zero,
            StandingLimit = data.StandingLimit ?? Pixels.Zero,
            HoldsUp = data.HoldsUp ?? false,
            StopsVerticalSpeed = data.StopsVerticalSpeed ?? false,
            StopsBodyPowers = data.StopsBodyPowers ?? [],
            PullsFeetOnly = data.FeetOnly ?? false,
            StopsMomentum = data.StopsMomentum ?? false,
            EasedBy = eased?.By ?? [],
            Eased = eased is null ? default : (eased.ContactSpeed, eased.MovingContactSpeed, eased.RiseLimit),
            IntactPictures = pictures is null ? []
                : pictures.IntactParts is { } parts ? parts
                : pictures.Intact is { } intact ? [intact] : [],
            HidesAgain = data.HidesAgain ?? false,
            HiddenPicture = pictures?.Hidden ?? "",
            StaysSolid = data.StaysSolid ?? false,
            Breaking = data.Breaking is { } breaking ? FrameTimeline.From(breaking) : null,
            BreakingParts = data.Breaking is { } broken
                ? [.. broken.Steps.Select(step => (IReadOnlyList<string>)(step.Pictures ?? []))]
                : [],
            Regrowing = data.Regrowing is { } regrowing ? FrameTimeline.From(regrowing) : null,
            BreakSound = data.BreakSound ?? "",
            BreakSoundsByKind = [.. (data.BreakSoundByKind ?? []).Select(entry => (new HitKind(entry.Key), entry.Value))],
        };
        if (type.RegrowsAfter < 0 || type.StoodOnUpdates < 0 || type.LatchedUpdates < 0)
            throw new InvalidDataException($"The block {file} gives a negative number of updates.");
        return type;
    }
}
