using Engine.Content;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// A weapon's definition: the hit it delivers, its speed, cooldown and cost, how many of its shots may be live at once,
/// how its projectiles behave, and how switched-on equipment changes its shots.
/// </summary>
/// <remarks>
/// Equipment changes a weapon's shots in one of two ways. <c>properties</c> add to it: each switched-on piece adds its
/// damage and kinds. <c>variants</c> replace it: the variant that applies is the one whose equipment is all switched
/// on and that names the most of it, and its damage, kinds and projectiles are the shot's; two that name as much and
/// both apply are an error. Each variant has a name, so that a mod changes one by its name and gives only the values
/// it changes. A weapon whose combinations do not add up lists variants. "charged_shots" are the shots its charged
/// shot launches where no variant applies.
/// <para>
/// A weapon that charges counts the updates its attack is held, the first included, and fires a plain shot on the
/// first of them; let go, it fires a charged shot once "charge_updates" were counted, and with "part_charge_fires" a
/// plain one when fewer were. A weapon that does not charge fires on a press; with a "held_cooldown" it also fires
/// while the attack stays held, whenever the cooldown allows, and waits that long after such a shot; with
/// "repeats_every" it fires every so many held updates instead. With "press_carries_over" a press counts once more
/// on the update after it, so one made an update before the weapon could fire still fires it; for a weapon with a
/// "held_cooldown", which fires only while held, the carried press says which wait its shot leaves. A weapon may
/// list pools under "unwaited_with_none_out": while no place of any of them is held, the wait between shots does
/// not hold it back.
/// </para>
/// <para>
/// "max_live" is how many places there are for its shots out at once. Weapons that give the same "pool" share those
/// places. With "places" one firing takes that many of them together, however many projectiles it launches;
/// without, each projectile takes one of its own. A place is given up once the projectile has ended and what it left
/// on ending is gone. "most_out" is how many firings of the weapon itself may be out at once, whatever its pool has
/// free. With "holds_place_unpaid" a firing the player cannot pay for still takes its places, held by nothing, and
/// lengthens the wait by an update; those places come free only as the player's shots are reset on entering a room.
/// </para>
/// <code>
/// {
///   "name": "beam", "damage": 20, "kinds": ["beam"], "speed": 4, "diagonal_speed": 2.668, "cooldown": 15, "max_live": 5,
///   "costs": "", "cost": 0, "requires": "", "inherits_speed": true, "repeats_every": 25,
///   "charge_updates": 60, "charge_needs": "charge_beam", "charged_damage_times": 3, "charged_kind": "charged", "charged_cooldown": 30,
///   "sound": "beam", "charged_sound": "charged_beam",
///   "properties": [ { "equipment": "ice_beam", "kinds": ["ice"], "damage": 10 } ],
///   "projectile": { "width": 8, "height": 4, "picture": "shots/beam.png" },
///   "charged_shots": [ { "side": 0, "projectile": { "width": 16, "height": 16 } } ],
///   "variants": { "wave_ice": { "when": ["ice_beam", "wave_beam"], "damage": 60, "kinds": ["beam", "ice", "wave"],
///                   "shots": [ { "side": 0, "projectile": { "motion": "accelerating" } } ],
///                   "charged_shots": [ { "side": 0, "projectile": { "motion": "accelerating" } } ] } }
/// }
/// </code>
/// </remarks>
public sealed class WeaponStats
{
    /// <summary>The weapon's name.</summary>
    public string Name { get; private init; } = "";

    /// <summary>The damage of its hit before any property adds to it.</summary>
    public int Damage { get; private init; }

    /// <summary>The kinds its hit always carries.</summary>
    public IReadOnlyList<HitKind> Kinds { get; private init; } = [];

    /// <summary>How fast its projectile is launched straight across or straight up or down.</summary>
    public Pixels Speed { get; private init; }

    /// <summary>How fast its projectile is launched along each axis when launched diagonally.</summary>
    public Pixels DiagonalSpeed { get; private init; }

    /// <summary>Whether its projectile is launched with the launcher's own speed across added to its own.</summary>
    public bool InheritsSpeed { get; private init; }

    /// <summary>How many updates must pass between shots.</summary>
    public int Cooldown { get; private init; }

    /// <summary>How many updates must pass after a charged shot.</summary>
    public int ChargedCooldown { get; private init; }

    /// <summary>How many updates pass between shots while the attack is held without charging; zero when holding does not repeat.</summary>
    public int RepeatsEvery { get; private init; }

    /// <summary>
    /// How many updates must pass after a shot fired by holding the attack down, for a weapon that fires for as long as
    /// it is held; zero for one that does not.
    /// </summary>
    public int HeldCooldown { get; private init; }

    /// <summary>Whether letting the attack go before a full charge fires a plain shot.</summary>
    public bool PartChargeFires { get; private init; }

    /// <summary>Whether a press of the attack counts once more on the update after it, for a weapon that fires on a press.</summary>
    public bool PressCarriesOver { get; private init; }

    /// <summary>
    /// The pools that must have something out for the wait between shots to hold this weapon back: with no place of
    /// any of them held, it fires whatever the wait. Empty for a weapon the wait always holds.
    /// </summary>
    public IReadOnlyList<string> UnwaitedWithNoneOut { get; private init; } = [];

    /// <summary>
    /// How many places its pool has for shots that are out at once; zero for no limit. A shot is out until every
    /// projectile of it has ended and what each left on ending, its effect or its burst, is gone too.
    /// </summary>
    public int MaxLive { get; private init; }

    /// <summary>
    /// The name of the pool its shots take their places in. Weapons that name the same pool share its places, and must
    /// give it the same number of them; a weapon that names none has a pool of its own.
    /// </summary>
    public string Pool { get; private init; } = "";

    /// <summary>
    /// How many firings of this weapon may be out at once, whatever places its pool has free; zero for no limit of
    /// its own. A weapon that shares a pool's places and yet may be out only so many times says so here.
    /// </summary>
    public int MostOut { get; private init; }

    /// <summary>
    /// Whether a firing the player cannot pay for still takes its places in its pool, held by nothing, and lengthens
    /// the wait by an update: those places come free only as the player's shots are reset on entering a room
    /// (<see cref="Weapons.ResetWithRoom"/>). They are not a firing of the weapon out. This game's Power Bomb,
    /// whose place the cartridge counts among the bombs before its routine finds none to lay ($90:C0E7).
    /// </summary>
    public bool HoldsPlaceUnpaid { get; private init; }

    /// <summary>
    /// How many of the pool's places one firing takes, however many projectiles it launches; zero when each
    /// projectile takes a place of its own and gives it up by itself.
    /// </summary>
    public int PlacesTaken { get; private init; }

    /// <summary>
    /// For a firing that takes places together (<see cref="PlacesTaken"/>): how many of them what its projectiles
    /// leave as they end goes on holding, the lowest of them; the rest come free as the projectiles end. All of them
    /// where it says nothing. A super missile's unseen link leaves nothing, so its explosion holds the missile's own
    /// place alone.
    /// </summary>
    public int PlacesLeftHeld { get; private init; }

    /// <summary>The inventory amount a shot costs, by name; empty when it costs nothing.</summary>
    public string Costs { get; private init; } = "";

    /// <summary>How much of that amount a shot costs.</summary>
    public int Cost { get; private init; }

    /// <summary>The equipment that must be switched on to use the weapon; empty when it needs none.</summary>
    public string Requires { get; private init; } = "";

    /// <summary>How many updates the attack must be held to charge a shot; zero for a weapon that does not charge.</summary>
    public int ChargeUpdates { get; private init; }

    /// <summary>The equipment that must be switched on for the weapon to charge; empty when it needs none.</summary>
    public string ChargeNeeds { get; private init; } = "";

    /// <summary>A charged shot does its damage this many times over.</summary>
    public int ChargedDamageTimes { get; private init; } = 1;

    /// <summary>The kind a charged shot also carries; empty for none.</summary>
    public string ChargedKind { get; private init; } = "";

    /// <summary>The sound asked for as a shot is fired, by name; empty for none.</summary>
    public string Sound { get; private init; } = "";

    /// <summary>The sound asked for as a charged shot is fired, by name; empty for the plain shot's.</summary>
    public string ChargedSound { get; private init; } = "";

    /// <summary>The scene of its projectile, when the projectile is a class of its own; empty for a plain projectile.</summary>
    public string Scene { get; private init; } = "";

    /// <summary>What switched-on equipment adds to each shot.</summary>
    public IReadOnlyList<WeaponProperty> Properties { get; private init; } = [];

    /// <summary>The shots that replace the weapon's own when their equipment is switched on.</summary>
    public IReadOnlyList<WeaponVariant> Variants { get; private init; } = [];

    /// <summary>How its projectile behaves.</summary>
    public ProjectileSettings Projectile { get; private init; } = new();

    /// <summary>The projectiles its charged shot launches where no variant applies.</summary>
    public IReadOnlyList<WeaponShot> ChargedShots { get; private init; } = [];

    /// <summary>Whether the weapon charges for a player carrying <paramref name="inventory"/>.</summary>
    public bool Charges(Inventory inventory) =>
        ChargeUpdates > 0 && (ChargeNeeds.Length == 0 || inventory.IsOn(ChargeNeeds)) && (VariantFor(inventory)?.Charges ?? true);

    /// <summary>Reads a weapon from its data file.</summary>
    /// <summary>The weapon the data file at <paramref name="path"/> writes.</summary>
    /// <exception cref="ContentException">The file cannot be read, or its values cannot make one.</exception>
    public static WeaponStats Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new WeaponStatsData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data));
    }

    /// <summary>The weapon <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">It gives a negative number, a hit that carries no kind, or a projectile that cannot be.</exception>
    public static WeaponStats From(WeaponStatsData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ProjectileSettings projectile = data.Projectile is { } given ? ProjectileSettings.From(given) : new ProjectileSettings();
        Pixels speed = data.Speed;
        var stats = new WeaponStats
        {
            Name = data.Name,
            Damage = data.Damage,
            Kinds = data.Kinds.Select(kind => new HitKind(kind)).ToList(),
            Speed = speed,
            DiagonalSpeed = data.DiagonalSpeed ?? Diagonal(speed),
            InheritsSpeed = data.InheritsSpeed ?? false,
            Cooldown = data.Cooldown ?? 0,
            ChargedCooldown = data.ChargedCooldown ?? data.Cooldown ?? 0,
            RepeatsEvery = data.RepeatsEvery ?? 0,
            HeldCooldown = data.HeldCooldown ?? 0,
            PartChargeFires = data.PartChargeFires ?? false,
            PressCarriesOver = data.PressCarriesOver ?? false,
            HoldsPlaceUnpaid = data.HoldsPlaceUnpaid ?? false,
            UnwaitedWithNoneOut = data.UnwaitedWithNoneOut ?? [],
            MaxLive = data.MaxLive ?? 0,
            Pool = data.Pool ?? data.Name,
            MostOut = data.MostOut ?? 0,
            PlacesTaken = data.Places ?? 0,
            PlacesLeftHeld = data.PlacesLeftHeld ?? data.Places ?? 0,
            Costs = data.Costs ?? "",
            Cost = data.Cost ?? 0,
            Requires = data.Requires ?? "",
            ChargeUpdates = data.ChargeUpdates ?? 0,
            ChargeNeeds = data.ChargeNeeds ?? "",
            ChargedDamageTimes = data.ChargedDamageTimes ?? 1,
            ChargedKind = data.ChargedKind ?? "",
            Sound = data.Sound ?? "",
            ChargedSound = data.ChargedSound ?? "",
            Scene = data.Scene ?? "",
            Properties = (data.Properties ?? []).Select(property => new WeaponProperty(
                property.Equipment,
                (property.Kinds ?? []).Select(kind => new HitKind(kind)).ToList(),
                property.Damage ?? 0)).ToList(),
            Variants = (data.Variants ?? []).Select(variant => WeaponVariant.From(variant.Key, variant.Value, projectile)).ToList(),
            Projectile = projectile,
            ChargedShots = data.ChargedShots is { } charged ? WeaponShot.ListFrom(charged, projectile) : [new WeaponShot(0, projectile)],
        };
        if (stats.Damage < 0 || stats.Cooldown < 0 || stats.MaxLive < 0 || stats.PlacesTaken < 0 || stats.Cost < 0 || stats.Kinds.Count == 0 || stats.RepeatsEvery < 0 ||
            stats.HeldCooldown < 0)
            throw new InvalidDataException($"The weapon {data.Name} gives a negative number, or a hit that carries no kind.");
        return stats;
    }

    /// <summary>The variant that applies for a player carrying <paramref name="inventory"/>, or null when the weapon's own shot does.</summary>
    public WeaponVariant? VariantFor(Inventory inventory) => VariantFor(inventory.IsOn);

    /// <summary>
    /// The variant that applies with the equipment <paramref name="isOn"/> answers for switched on, or null when the
    /// weapon's own shot does: for a shot of the weapon that goes by equipment other than what the player has on now.
    /// </summary>
    /// <exception cref="InvalidOperationException">Two variants that name as much equipment both apply.</exception>
    public WeaponVariant? VariantFor(Func<string, bool> isOn)
    {
        ArgumentNullException.ThrowIfNull(isOn);
        WeaponVariant? best = null;
        bool tied = false;
        foreach (WeaponVariant variant in Variants)
        {
            if (!variant.When.All(isOn))
                continue;
            if (best is null || variant.When.Count > best.When.Count)
                (best, tied) = (variant, false);
            else if (variant.When.Count == best.When.Count)
                tied = true;
        }

        if (tied)
            throw new InvalidOperationException($"More than one variant of the weapon {Name} naming as much equipment as \"{best!.Name}\" applies.");
        return best;
    }

    /// <summary>The hit one shot delivers for a player carrying <paramref name="inventory"/>.</summary>
    /// <param name="inventory">The player's inventory, which says which equipment is switched on.</param>
    /// <param name="charged">Whether the shot is charged.</param>
    public Hit HitFor(Inventory inventory, bool charged) => HitFor(inventory.IsOn, charged);

    /// <summary>The hit one shot delivers with the equipment <paramref name="isOn"/> answers for switched on.</summary>
    public Hit HitFor(Func<string, bool> isOn, bool charged)
    {
        WeaponVariant? variant = VariantFor(isOn);
        int damage = variant?.Damage ?? Damage;
        var kinds = new List<HitKind>(variant?.Kinds ?? Kinds);
        if (variant is null)
        {
            foreach (WeaponProperty property in Properties)
            {
                if (!isOn(property.Equipment))
                    continue;
                damage += property.Damage;
                kinds.AddRange(property.Kinds);
            }
        }

        if (charged)
        {
            damage = variant?.ChargedDamage ?? damage * ChargedDamageTimes;
            if (ChargedKind.Length > 0)
                kinds.Add(new HitKind(ChargedKind));
        }

        return new Hit(damage, HitSide.Player, [.. kinds.Distinct()]);
    }

    /// <summary>The projectiles one shot launches for a player carrying <paramref name="inventory"/>.</summary>
    public IReadOnlyList<WeaponShot> ShotsFor(Inventory inventory, bool charged) => ShotsFor(inventory.IsOn, charged);

    /// <summary>The projectiles one shot launches with the equipment <paramref name="isOn"/> answers for switched on.</summary>
    public IReadOnlyList<WeaponShot> ShotsFor(Func<string, bool> isOn, bool charged)
    {
        WeaponVariant? variant = VariantFor(isOn);
        if (variant is null)
            return charged ? ChargedShots : [new WeaponShot(0, Projectile)];
        return charged ? variant.ChargedShots : variant.Shots;
    }

    /// <summary>
    /// How fast a shot is launched along each axis it flies on, <paramref name="diagonal"/>ly or straight, for a player
    /// carrying <paramref name="inventory"/>.
    /// </summary>
    public Pixels SpeedFor(Inventory inventory, bool diagonal)
    {
        WeaponVariant? variant = VariantFor(inventory);
        return diagonal ? variant?.DiagonalSpeed ?? DiagonalSpeed : variant?.Speed ?? Speed;
    }

    /// <summary>The cooldown after one shot for a player carrying <paramref name="inventory"/>.</summary>
    public int CooldownFor(Inventory inventory, bool charged) =>
        charged ? ChargedCooldown : VariantFor(inventory)?.Cooldown ?? Cooldown;

    /// <summary>
    /// The cooldown after a shot fired by holding the attack down, for a player carrying <paramref name="inventory"/>;
    /// zero when holding does not fire the weapon.
    /// </summary>
    public int HeldCooldownFor(Inventory inventory) => VariantFor(inventory)?.HeldCooldown ?? HeldCooldown;

    /// <summary>The sound of one shot for a player carrying <paramref name="inventory"/>; empty for none.</summary>
    public string SoundFor(Inventory inventory, bool charged)
    {
        WeaponVariant? variant = VariantFor(inventory);
        string plain = variant is { Sound.Length: > 0 } ? variant.Sound : Sound;
        if (!charged)
            return plain;
        return variant is { ChargedSound.Length: > 0 } ? variant.ChargedSound : ChargedSound.Length > 0 ? ChargedSound : plain;
    }

    /// <summary>The speed along each axis of a shot fired diagonally at <paramref name="speed"/>.</summary>
    private static Pixels Diagonal(Pixels speed)
    {
        // 181/256 is the sine of an eighth of a turn, to the nearest 256th.
        long fractions = ((long)speed.Whole * Pixels.FractionsPerPixel + speed.Fraction) * 181 / 256;
        return Pixels.FromParts((int)(fractions / Pixels.FractionsPerPixel), (int)(fractions % Pixels.FractionsPerPixel));
    }
}
