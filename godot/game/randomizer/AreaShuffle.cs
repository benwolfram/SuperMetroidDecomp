using Engine.World;

namespace Game.Randomizer;

/// <summary>
/// Shuffles the doors between areas, as VARIA's area randomizer does: the pairs of doors VARIA has between its areas
/// (<see cref="Crossings"/>) are parted, and each door is joined anew to another of its kind, a door Samus leaves by going
/// right to one she leaves by going left, one up to one down. It shuffles the authored world, as
/// ROOM RANDOMIZE's AREAS; never a world of MAP, whose doors between areas are those laid touching the room they lead
/// to (#4930). The doors of the areas the
/// settings keep as they are (<see cref="RandomizerSettings.KeptAreas"/>), and every door within an area, stay as
/// they were; a further block of a door's own doorway follows the door.
/// <para>
/// While a player holding everything does not reach every room, two pairs of a kind trade partners, a door reached
/// taking one that is not, as the maps of the pool are repaired as they are made: many doors between areas are passable
/// one way alone, and a pairing at random may leave rooms no player reaches.
/// </para>
/// </summary>
public static class AreaShuffle
{
    /// <summary>
    /// The pairs of doors between areas, VARIA's own (its <c>vanillaTransitions</c>, #5051), as they lead in the authored
    /// world. Its areas are parted by how the world plays and not by the maps: both doors of a pair may be on one map, as
    /// the Green Pirates Shaft's to the hallway before Tourian is, and an elevator from one map to another is in none.
    /// </summary>
    public static IReadOnlyList<(ExitRef One, ExitRef Other)> Crossings { get; } =
    [
        Pair("crateria/lower_mushrooms", "ToGreenBrinstarElevator", "crateria/green_brinstar_elevator", "ToLowerMushrooms"),
        Pair("brinstar/morph_ball", "ToGreenHillZone", "brinstar/green_hill_zone", "ToMorphBall"),
        Pair("crateria/moat", "ToWestOcean", "crateria/west_ocean", "ToMoat"),
        Pair("crateria/crateria_kihunter", "ToRedBrinstarElevator", "crateria/red_brinstar_elevator", "ToCrateriaKihunter"),
        Pair("brinstar/noob_bridge", "ToRedTower", "brinstar/red_tower", "ToNoobBridge"),
        Pair("crateria/crab_maze", "ToForgottenHighwayElbow", "crateria/forgotten_highway_elbow", "ToCrabMaze"),
        Pair("norfair/kronic_boost", "ToLavaDive", "norfair/lava_dive", "ToKronicBoost"),
        Pair("norfair/crocomire_speedway", "ToCrocomire", "norfair/crocomire", "ToCrocomireSpeedway"),
        Pair("norfair/three_musketeers", "ToSingleChamber", "norfair/single_chamber", "ToThreeMusketeers"),
        Pair("brinstar/warehouse_entrance", "ToEastTunnel", "maridia/east_tunnel", "ToWarehouseEntrance"),
        Pair("maridia/east_tunnel", "ToCrabHole", "maridia/crab_hole", "ToEastTunnel"),
        Pair("brinstar/caterpillar", "ToRedFish", "maridia/red_fish", "ToCaterpillar"),
        Pair("maridia/glass_tunnel", "ToMainStreet", "maridia/main_street", "ToGlassTunnel"),
        Pair("crateria/green_pirates_shaft", "ToStatuesHallway", "crateria/statues_hallway", "ToGreenPiratesShaft"),
        Pair("brinstar/warehouse_entrance", "ToWarehouseZeela", "brinstar/warehouse_zeela", "ToWarehouseEntrance"),
        Pair("maridia/crab_shaft", "ToAqueduct", "maridia/aqueduct", "ToCrabShaft"),
    ];

    /// <summary>Every door of <see cref="Crossings"/>.</summary>
    private static readonly HashSet<ExitRef> CrossingDoors = [.. Crossings.SelectMany(pair => new[] { pair.One, pair.Other })];

    private static (ExitRef One, ExitRef Other) Pair(string room, string exit, string otherRoom, string otherExit) =>
        (new ExitRef(PoolMap.SceneOf(room), exit), new ExitRef(PoolMap.SceneOf(otherRoom), otherExit));

    /// <summary>How many trades of partners are tried for each room more reached, before the shuffle is left as it is.</summary>
    private const int TradesTried = 40;

    /// <summary>
    /// Where every exit of the world leads once the doors between its areas are shuffled by <paramref name="random"/>:
    /// the world in which the exits lead as <paramref name="world"/> says and each room is in the area
    /// <paramref name="areaOf"/> gives, repaired toward a player holding <paramref name="everything"/> reaching every room.
    /// </summary>
    public static Dictionary<ExitRef, ExitRef?> Leads(
        Logic logic, WorldIndex index, IReadOnlyDictionary<ExitRef, ExitRef?> world, Func<string, string> areaOf, RandomizerSettings settings,
        Holdings everything, Random random)
    {
        ArgumentNullException.ThrowIfNull(logic);
        ArgumentNullException.ThrowIfNull(index);
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(areaOf);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(everything);
        ArgumentNullException.ThrowIfNull(random);
        var leads = new Dictionary<ExitRef, ExitRef?>(world);
        List<AuthoredDoor> shuffled = [.. index.Exits.OfType<AuthoredDoor>()
            .Where(door => IsShuffled(door, world, areaOf, settings)).OrderBy(door => door.Ref.Written, StringComparer.Ordinal)];
        HashSet<ExitRef> moved = [.. shuffled.Select(door => door.Ref)];

        // Each pair is a door leaving right or down and the one it meets, of one kind.
        List<(string Kind, AuthoredDoor Leaving, AuthoredDoor Meeting)> pairs = [];
        foreach (IGrouping<string, AuthoredDoor> kind in shuffled.GroupBy(KindOf))
        {
            List<AuthoredDoor> leaving = [.. kind.Where(door => door.Travel is Door.Way.Right or Door.Way.Down)];
            List<AuthoredDoor> meeting = [.. kind.Where(door => door.Travel is Door.Way.Left or Door.Way.Up).OrderBy(_ => random.Next())];
            if (leaving.Count != meeting.Count)
                throw new InvalidOperationException($"The doors between areas of the kind {kind.Key} do not pair: {leaving.Count} one way, {meeting.Count} the other.");
            for (int pair = 0; pair < leaving.Count; pair++)
                pairs.Add((kind.Key, leaving[pair], meeting[pair]));
        }

        // A further block of a door's own doorway leads where the door leads.
        List<(ExitRef Block, ExitRef Door)> follows = [];
        foreach (AuthoredExit exit in index.Exits)
        {
            if (moved.Contains(exit.Ref) || world[exit.Ref] is not { } was)
                continue;
            AuthoredDoor? main = shuffled.FirstOrDefault(door => door.Ref.Room == exit.Ref.Room && world[door.Ref] == was);
            if (main is not null)
                follows.Add((exit.Ref, main.Ref));
        }

        Dictionary<string, int> roomOf = Enumerable.Range(0, logic.Rooms.Count).ToDictionary(room => logic.Rooms[room].Scene, StringComparer.Ordinal);
        Lay();
        Reached reached = Reach();
        while (reached.Rooms.Count < logic.Rooms.Count)
        {
            // Two pairs of a kind trade partners where a door the player can leave by would take one of a room not reached.
            List<(int One, int Other)> trades = [];
            for (int one = 0; one < pairs.Count; one++)
            {
                for (int other = 0; other < pairs.Count; other++)
                {
                    if (one != other && pairs[one].Kind == pairs[other].Kind && ((CanLeave(pairs[one].Leaving) && !IsReached(pairs[other].Meeting)) || (CanLeave(pairs[one].Meeting) && !IsReached(pairs[other].Leaving))))
                        trades.Add((one, other));
                }
            }

            bool better = false;
            foreach ((int one, int other) in trades.OrderBy(_ => random.Next()).Take(TradesTried))
            {
                Trade(one, other);
                Lay();
                Reached after = Reach();
                if (after.Rooms.Count > reached.Rooms.Count)
                {
                    reached = after;
                    better = true;
                    break;
                }

                Trade(one, other);
            }

            if (!better)
                break;
        }

        Lay();
        return leads;

        void Lay()
        {
            foreach ((_, AuthoredDoor leaving, AuthoredDoor meeting) in pairs)
            {
                leads[leaving.Ref] = meeting.Ref;
                leads[meeting.Ref] = leaving.Ref;
            }

            foreach ((ExitRef block, ExitRef door) in follows)
                leads[block] = leads[door];
        }

        Reached Reach() => Traversal.Of(new LogicWorld(logic, exit => leads.TryGetValue(exit, out ExitRef? to) ? to : null), everything, settings);

        bool IsReached(AuthoredDoor door) => roomOf.TryGetValue(door.Ref.Room, out int room) && reached.Rooms.Contains(room);

        bool CanLeave(AuthoredDoor door) => reached.Left.Contains(door.Ref);

        void Trade(int one, int other) =>
            (pairs[one], pairs[other]) = ((pairs[one].Kind, pairs[one].Leaving, pairs[other].Meeting), (pairs[other].Kind, pairs[other].Leaving, pairs[one].Meeting));
    }

    /// <summary>Whether <paramref name="door"/> is one the shuffle joins anew: one of <see cref="Crossings"/>, neither it nor the door it meets in an area kept.</summary>
    private static bool IsShuffled(
        AuthoredDoor door, IReadOnlyDictionary<ExitRef, ExitRef?> world, Func<string, string> areaOf, RandomizerSettings settings) =>
        CrossingDoors.Contains(door.Ref) && world[door.Ref] is { } to
            && !settings.KeptAreas.Contains(areaOf(door.Ref.Room)) && !settings.KeptAreas.Contains(areaOf(to.Room));

    /// <summary>The kind of door <paramref name="door"/> is: across, or up and down.</summary>
    private static string KindOf(AuthoredDoor door) => door.Travel is Door.Way.Right or Door.Way.Left ? "across" : "up and down";
}
