using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World.Objects;
using Game.Data;
using Rebirth.Values;

namespace Game.Settings;

/// <summary>
/// The difficulties a new game may begin on (#3038), each a file of <see cref="Folder"/> (<see cref="DifficultyData"/>):
/// the game's own NORMAL, the cartridge's game, and any a mod adds, as the VARIA Hard Mode mod adds HARD. A game is on
/// the one whose fact it recorded as it began, kept with its save; what that one changes holds while the mod that gives
/// it is on and play is not held to the cartridge's (<see cref="CartridgePlay"/>): then the game is the cartridge's.
/// </summary>
public sealed record Difficulty(string Name, string Words, DifficultyData Data)
{
    /// <summary>The folder of the difficulties, a file for each.</summary>
    public const string Folder = "difficulties";

    /// <summary>How many 65536ths of a point of energy one point is: the cartridge keeps parts of a point so.</summary>
    private const int PartsPerPoint = 0x10000;

    private static (ContentLibrary? Content, int Layings, IReadOnlyList<Difficulty> All) _read;

    /// <summary>The facts a new game begun on it records: its own, or none.</summary>
    public IReadOnlyList<string> Facts => Data.Fact is { } fact ? [fact] : [];

    /// <summary>The difficulties <paramref name="content"/> offers, in order of their order, then of their names.</summary>
    /// <exception cref="InvalidDataException">One cannot be taken: the message says which, and why.</exception>
    public static IReadOnlyList<Difficulty> All(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (ReferenceEquals(_read.Content, content) && _read.Layings == content.Layings)
            return _read.All;
        IReadOnlyList<Difficulty> all = [.. content.FilesWithin(Folder)
            .Where(file => !file.Contains('/', StringComparison.Ordinal) && file.EndsWith(".json", StringComparison.Ordinal))
            .Select(file => Read(content, file[..^".json".Length]))
            .OrderBy(each => each.Data.Order ?? 0).ThenBy(each => each.Name, StringComparer.Ordinal)];
        _read = (content, content.Layings, all);
        return all;
    }

    /// <summary>Reads every difficulty of <paramref name="content"/>, as the mods are laid, so that one it cannot take switches its mod off.</summary>
    /// <exception cref="InvalidDataException">One cannot be taken.</exception>
    public static void Check(ContentLibrary content) => _ = All(content);

    /// <summary>What the difficulty the game is on changes in <paramref name="session"/> now; none on the cartridge's game, or where play is held to it.</summary>
    public static DifficultyData? InForce(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (CartridgePlay.Holds(session))
            return null;
        foreach (Difficulty each in All(session.Content))
        {
            if (each.Data.Fact is { } fact && session.Progress.Has(fact))
                return each.Data;
        }

        return null;
    }

    /// <summary>The difficulty the game saved as <paramref name="save"/> is on: the one whose fact it recorded, or whose old setting it kept as on; none for the cartridge's.</summary>
    public static Difficulty? Of(ContentLibrary content, SaveData save)
    {
        ArgumentNullException.ThrowIfNull(save);
        return All(content).FirstOrDefault(each =>
            (each.Data.Fact is { } fact && save.Facts.Contains(fact))
            || (each.Data.OldSetting is { } old && save.OldSettings.GetValueOrDefault(old) == SettingValues.Written(true)));
    }

    /// <summary>A game saved before v2.0.0 on a difficulty kept among its old settings records its fact as it is loaded, and keeps it with its next save (#4647).</summary>
    public static void TakeUp(GameSession session, SaveData save)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (Of(session.Content, save)?.Data.Fact is { } fact)
            session.Progress.Record(fact);
    }

    /// <summary>The damage a hit does her before her suit lessens it: so many times over on a difficulty that says so. Spikes are hits here.</summary>
    public static int DamageToSamus(GameSession session, int damage) => damage * (InForce(session)?.DamageToSamusTimes ?? 1);

    /// <summary>
    /// What a liquid that does <paramref name="hundredths"/> adds to the update's ongoing damage, which has gathered
    /// <paramref name="gathered"/> before it. On a difficulty that takes the part of a point so many times over
    /// (<see cref="DifficultyData.LiquidPartTimes"/>), the part the cartridge holds once the liquid's is added is taken
    /// so, what is carried out of it a point added to the whole, and the whole the liquid adds is not: as VARIA's hard
    /// mode shifts the part up a place ($90:81FE for lava, $90:8240 for acid), lava alone does a point an update in place
    /// of half a point, acid two in place of one and a half.
    /// </summary>
    public static int LiquidAdds(GameSession session, int gathered, int hundredths)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gathered);
        ArgumentOutOfRangeException.ThrowIfNegative(hundredths);
        int times = InForce(session)?.LiquidPartTimes ?? 1;
        if (times == 1)
            return hundredths;
        long before = PartsOf(gathered), liquid = PartsOf(hundredths);

        // The parts are added as one word: a point carried out of the addition is lost to the taking that follows it.
        long part = ((before % PartsPerPoint) + (liquid % PartsPerPoint)) % PartsPerPoint;
        long taken = part * times;
        long whole = (before / PartsPerPoint) + (liquid / PartsPerPoint) + (taken / PartsPerPoint);
        long after = whole * PartsPerPoint + (taken % PartsPerPoint);
        return HundredthsOf(after) - gathered;
    }

    /// <summary>
    /// The damage a hit brings to an enemy: one of her shots of a kind the difficulty halves has half of its damage,
    /// rounded down, taken off, as VARIA's hard mode takes it ($A0:A6E4), so it does half, rounded up.
    /// </summary>
    public static int DamageToEnemies(GameSession session, Hit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        if (hit.Side != HitSide.Player || InForce(session)?.HalvedShots is not { Count: > 0 } halved
            || !hit.CarriesAny([.. halved.Select(kind => new HitKind(kind))]))
            return hit.Damage;
        return hit.Damage - hit.Damage / 2;
    }

    /// <summary>What a drop rolled as <paramref name="rolled"/> leaves: none where the difficulty withholds its amount, half, rounded down, where it halves it.</summary>
    public static PickupType? DropLeft(GameSession session, PickupType rolled)
    {
        ArgumentNullException.ThrowIfNull(rolled);
        if (InForce(session) is not { } data)
            return rolled;
        if (data.DropsWithheld?.Contains(rolled.AddsTo) == true)
            return null;
        return data.DropsHalved?.Contains(rolled.AddsTo) == true ? rolled.WithQuantity(rolled.Quantity / 2) : rolled;
    }

    /// <summary>What a save station does with <paramref name="samus"/> before it asks to save: the difficulty's refill, or nothing.</summary>
    public static IStationPrelude? SaveStationPrelude(GameSession session, Samus samus) =>
        InForce(session)?.SaveRefill is { Count: > 0 } refill ? new Refill(samus, refill) : null;

    private static Difficulty Read(ContentLibrary content, string name)
    {
        var data = new DifficultyData();
        content.ReadData($"{Folder}/{name}.json", data.Deserialize);
        string Refused(string why) => $"The difficulty \"{name}\" {why}.";
        foreach ((string what, int? times) in new[] { ("damage_to_samus_times", data.DamageToSamusTimes), ("liquid_part_times", data.LiquidPartTimes) })
        {
            if (times < 1)
                throw new InvalidDataException(Refused($"takes {what} {times}, which is no number of times over"));
        }

        foreach (string kind in data.HalvedShots ?? [])
        {
            if (!HitKinds.All.Contains(kind))
                throw new InvalidDataException(Refused($"halves the shots \"{kind}\", which is none of the game's hit kinds"));
        }

        foreach (string amount in (data.DropsWithheld ?? []).Concat(data.DropsHalved ?? []).Concat(data.SaveRefill?.Keys.AsEnumerable() ?? []))
        {
            if (!Amounts.All.Contains(amount))
                throw new InvalidDataException(Refused($"names the amount \"{amount}\", which is none of the game's"));
        }

        if (data.SaveRefill?.FirstOrDefault(each => each.Value < 1) is { Key: { } none } refill)
            throw new InvalidDataException(Refused($"fills {none} by {refill.Value} an update, which fills nothing"));
        return new Difficulty(name, data.Words ?? $"difficulty_{name}", data);
    }

    /// <summary>
    /// A difficulty's refill at a save station, as VARIA's hard mode refills before it saves: she is held in the saving
    /// pose, the low-energy warning is turned off, and on each update each amount it names fills by its own, no further
    /// than full. It asks on the first update that finds them all full, which is the first when she comes full.
    /// </summary>
    private sealed class Refill : IStationPrelude
    {
        private readonly Inventory _inventory;
        private readonly IReadOnlyDictionary<string, int> _each;

        public Refill(Samus samus, IReadOnlyDictionary<string, int> each)
        {
            ArgumentNullException.ThrowIfNull(samus);
            _inventory = samus.Inventory;
            _each = each;
            samus.SilenceLowEnergyWarning();
        }

        /// <inheritdoc/>
        public bool Continues()
        {
            bool filling = false;
            foreach ((string amount, int by) in _each)
            {
                if (_inventory.IsFull(amount))
                    continue;
                _inventory.Add(amount, by);
                filling = true;
            }

            return filling;
        }
    }

    private static long PartsOf(int hundredths)
    {
        long scaled = (long)hundredths * PartsPerPoint;
        if (scaled % 100 != 0)
            throw new ArgumentOutOfRangeException(nameof(hundredths), hundredths, "Ongoing damage is a whole number of 65536ths of a point.");
        return scaled / 100;
    }

    private static int HundredthsOf(long parts)
    {
        long scaled = parts * 100;
        if (scaled % PartsPerPoint != 0)
            throw new InvalidOperationException($"{parts} 65536ths of a point is no whole number of hundredths.");
        return checked((int)(scaled / PartsPerPoint));
    }
}
