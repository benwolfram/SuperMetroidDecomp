namespace Engine.Actors;

/// <summary>
/// What the player carries: equipment owned and switched on, and amounts with their capacities, such as energy and
/// each kind of ammunition. The engine keeps the books; the game says which equipment and amounts exist.
/// </summary>
/// <remarks>
/// What the player carries into a world begun again (<see cref="CarryOver"/>) is theirs to use, but not the world's
/// doing: the world's questions about what it has given them (<see cref="Collected"/>, <see cref="CollectedCapacity"/>)
/// leave it out until the world gives it again (<see cref="Collect"/>, <see cref="Expand"/>). A capacity carried over is
/// given back by the world's expansions before they add to it, so the player never holds more than the world has.
/// <para>
/// Equipment is what the player owns and switches; an ability is what it lets them do, and what is asked for wherever
/// something is done (<see cref="Can"/>). Which equipment grants which is the game's data (<see cref="EquipmentAbilities"/>),
/// so that another piece may grant the same, or a new one a part of it (#4977).
/// </para>
/// </remarks>
public sealed class Inventory
{
    /// <summary>The name of the amount that is the player's health.</summary>
    public const string Energy = "energy";

    private readonly HashSet<string> _owned = new(StringComparer.Ordinal);
    private readonly HashSet<string> _switchedOn = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _amounts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _capacities = new(StringComparer.Ordinal);
    private readonly HashSet<string> _needs = new(StringComparer.Ordinal);
    private readonly HashSet<string> _carriedOver = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _carriedCapacities = new(StringComparer.Ordinal);

    private readonly HashSet<string> _abilities = new(StringComparer.Ordinal);

    /// <summary>Equipment held on or off over the player's own switches (<see cref="HoldSwitches"/>), by its name.</summary>
    private readonly Dictionary<string, bool> _held = new(StringComparer.Ordinal);
    private EquipmentAbilities _grants = EquipmentAbilities.ByName;

    /// <summary>Whether anything switched on lets the player do what <paramref name="ability"/> names.</summary>
    public bool Can(string ability) => _abilities.Contains(ability);

    /// <summary>Whether anything switched on lets the player do any of what is named.</summary>
    public bool CanAny(IEnumerable<string> abilities) => abilities.Any(_abilities.Contains);

    /// <summary>Whether <paramref name="equipment"/>, switched on or not, is what lets the player do what <paramref name="ability"/> names.</summary>
    public bool Grants(string equipment, string ability) => _grants.Of(equipment).Contains(ability);

    /// <summary>Goes by <paramref name="grants"/> for what each piece of equipment lets the player do.</summary>
    public void GoBy(EquipmentAbilities grants)
    {
        ArgumentNullException.ThrowIfNull(grants);
        _grants = grants;
        WorkOutAbilities();
    }

    private void WorkOutAbilities()
    {
        _abilities.Clear();
        foreach (string equipment in _switchedOn.Where(equipment => _held.GetValueOrDefault(equipment, true)).Concat(_held.Where(held => held.Value).Select(held => held.Key)))
            _abilities.UnionWith(_grants.Of(equipment));
    }

    /// <summary>
    /// Holds each piece of equipment <paramref name="switches"/> names on or off, owned or not, in place of the player's
    /// own switch of it, until the next call; an empty one lets every switch go back to the player's. Held, a piece is on
    /// or off for what the player can do and for <see cref="IsOn"/>, and nothing else changes: not what they own, not
    /// their own switches (<see cref="SwitchedOn"/>), and so nothing of it is in a save. For a tester's tool, the glitch
    /// beams (#5327).
    /// </summary>
    public void HoldSwitches(IReadOnlyDictionary<string, bool> switches)
    {
        ArgumentNullException.ThrowIfNull(switches);
        _held.Clear();
        foreach ((string equipment, bool on) in switches)
            _held[equipment] = on;
        WorkOutAbilities();
    }

    /// <summary>Whether the player is in the named need: short of something, and not yet recovered.</summary>
    public bool IsInNeed(string need) => _needs.Contains(need);

    /// <summary>Records that the player has fallen into the named need, or has recovered from it.</summary>
    public void SetInNeed(string need, bool inNeed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(need);
        if (inNeed)
            _needs.Add(need);
        else
            _needs.Remove(need);
    }

    /// <summary>The equipment owned, for saving.</summary>
    public IReadOnlyCollection<string> Owned => _owned;

    /// <summary>The equipment switched on, for saving.</summary>
    public IReadOnlyCollection<string> SwitchedOn => _switchedOn;

    /// <summary>The names of the amounts that have a capacity, for saving.</summary>
    public IReadOnlyCollection<string> Amounts => _capacities.Keys;

    /// <summary>Gives the player a piece of equipment, switched on. One they already own stays as they have it switched.</summary>
    public void Grant(string equipment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equipment);
        if (!_owned.Add(equipment))
            return;
        _switchedOn.Add(equipment);
        WorkOutAbilities();
    }

    /// <summary>
    /// The world gives the player a piece of equipment: owned and switched on, and no longer carried over from another
    /// world, if it was.
    /// </summary>
    public void Collect(string equipment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equipment);
        _owned.Add(equipment);
        _switchedOn.Add(equipment);
        _carriedOver.Remove(equipment);
        WorkOutAbilities();
    }

    /// <summary>Whether the player owns a piece of equipment.</summary>
    public bool Owns(string equipment) => _owned.Contains(equipment);

    /// <summary>Whether the world has given the player a piece of equipment: owned, and not carried over from another world.</summary>
    public bool Collected(string equipment) => _owned.Contains(equipment) && !_carriedOver.Contains(equipment);

    /// <summary>The equipment owned that was carried over from another world and that this one has not given, for saving.</summary>
    public IReadOnlyCollection<string> CarriedOver => _carriedOver;

    /// <summary>How much of the most of an amount was carried over from another world and not given by this one.</summary>
    public int CarriedCapacity(string amount) => _carriedCapacities.GetValueOrDefault(amount);

    /// <summary>How much of the most of an amount the world has given the player: all of it but what was carried over.</summary>
    public int CollectedCapacity(string amount) => Capacity(amount) - CarriedCapacity(amount);

    /// <summary>Whether a piece of equipment is switched on: owned and switched on, or lent (<see cref="Lend"/>).</summary>
    public bool IsOn(string equipment) => _held.TryGetValue(equipment, out bool held) ? held : _switchedOn.Contains(equipment);

    /// <summary>
    /// Switches a piece of equipment on whether or not the player owns it: one they do not own is lent, theirs to use
    /// and not to keep. It is on and still not owned, so nothing counts it among what they have collected, and a save
    /// keeps nothing of it.
    /// </summary>
    public void Lend(string equipment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equipment);
        _switchedOn.Add(equipment);
        WorkOutAbilities();
    }

    /// <summary>Switches a piece of owned equipment on or off.</summary>
    /// <exception cref="InvalidOperationException">The player does not own it.</exception>
    public void Switch(string equipment, bool on)
    {
        if (!_owned.Contains(equipment))
            throw new InvalidOperationException($"The player does not own \"{equipment}\".");
        if (on)
            _switchedOn.Add(equipment);
        else
            _switchedOn.Remove(equipment);
        WorkOutAbilities();
    }

    /// <summary>How much of an amount the player has.</summary>
    public int Amount(string amount) => _amounts.GetValueOrDefault(amount);

    /// <summary>The most of an amount the player can hold; zero for an amount they cannot hold at all.</summary>
    public int Capacity(string amount) => _capacities.GetValueOrDefault(amount);

    /// <summary>Whether the player can hold no more of an amount, which includes not being able to hold any.</summary>
    public bool IsFull(string amount) => Amount(amount) >= Capacity(amount);

    /// <summary>Sets the most of an amount the player can hold. What they have is cut down to it if it is more.</summary>
    public void SetCapacity(string amount, int capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(amount);
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _capacities[amount] = capacity;
        _amounts[amount] = Math.Min(Amount(amount), capacity);
    }

    /// <summary>
    /// The world raises the most of an amount the player can hold by <paramref name="by"/>: as much of it as was carried
    /// over from another world is given back first, and only the rest raises it.
    /// </summary>
    public void Expand(string amount, int by)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(amount);
        ArgumentOutOfRangeException.ThrowIfNegative(by);
        int given = Math.Min(by, CarriedCapacity(amount));
        SetCarriedCapacity(amount, CarriedCapacity(amount) - given);
        SetCapacity(amount, Capacity(amount) + by - given);
    }

    /// <summary>
    /// Takes everything <paramref name="other"/> holds into a world begun again, in place of what this one held: what it
    /// owns beyond what this one owned, and the most of each amount beyond this one's, is carried over, the player's to
    /// use and not the world's doing (see the remarks).
    /// </summary>
    public void CarryOver(Inventory other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(other, this))
            throw new InvalidOperationException("An inventory cannot carry itself over into a world begun again.");
        var begunWith = new HashSet<string>(_owned, StringComparer.Ordinal);
        var begunCapacities = new Dictionary<string, int>(_capacities, StringComparer.Ordinal);
        TakeAllOf(other);
        _carriedOver.Clear();
        _carriedOver.UnionWith(_owned.Where(equipment => !begunWith.Contains(equipment)));
        _carriedCapacities.Clear();
        foreach ((string amount, int capacity) in _capacities)
            SetCarriedCapacity(amount, Math.Max(0, capacity - begunCapacities.GetValueOrDefault(amount)));
    }

    /// <summary>Puts back what a saved game says was carried over from another world (<see cref="CarryOver"/>).</summary>
    public void RestoreCarriedOver(IEnumerable<string> equipment, IReadOnlyDictionary<string, int> capacities)
    {
        ArgumentNullException.ThrowIfNull(equipment);
        ArgumentNullException.ThrowIfNull(capacities);
        foreach (string owned in equipment)
        {
            if (!_owned.Contains(owned))
                throw new InvalidOperationException($"\"{owned}\" is carried over, and the player does not own it.");
            _carriedOver.Add(owned);
        }

        foreach ((string amount, int carried) in capacities)
        {
            if (carried > Capacity(amount))
                throw new InvalidOperationException($"{carried} of the most of \"{amount}\" is carried over, more than the {Capacity(amount)} held.");
            SetCarriedCapacity(amount, carried);
        }
    }

    private void SetCarriedCapacity(string amount, int carried)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(carried);
        if (carried == 0)
            _carriedCapacities.Remove(amount);
        else
            _carriedCapacities[amount] = carried;
    }

    /// <summary>Adds to an amount, up to its capacity, and returns how much was added.</summary>
    public int Add(string amount, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        int added = Math.Min(quantity, Capacity(amount) - Amount(amount));
        if (added > 0)
            _amounts[amount] = Amount(amount) + added;
        return Math.Max(added, 0);
    }

    /// <summary>Fills an amount to its capacity.</summary>
    public void Fill(string amount) => _amounts[amount] = Capacity(amount);

    /// <summary>
    /// Takes from an amount if the player has that much, and returns whether they did. A count run below nought
    /// (<see cref="TakeOneRunningBelowZero"/>) still has some to spend, and runs on below it by what is taken.
    /// </summary>
    public bool Spend(string amount, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        if (Amount(amount) < 0)
        {
            for (int each = 0; each < quantity; each++)
                TakeOneRunningBelowZero(amount);
            return true;
        }

        if (Amount(amount) < quantity)
            return false;
        _amounts[amount] = Amount(amount) - quantity;
        return true;
    }

    /// <summary>
    /// Takes one of an amount whether any is left or not, as the cartridge takes one from a count it keeps in a
    /// signed word: below nought it runs on, down to the least such a word holds, and past that it comes round to the
    /// most. A count run below nought still has some: it can be spent (<see cref="Spend"/>), and what is added to it
    /// is added to what it is.
    /// </summary>
    public void TakeOneRunningBelowZero(string amount)
    {
        int left = Amount(amount);
        _amounts[amount] = left == short.MinValue ? short.MaxValue : left - 1;
    }

    /// <summary>Takes from an amount, stopping at nothing left.</summary>
    public void Lose(string amount, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        _amounts[amount] = Math.Max(0, Amount(amount) - quantity);
    }

    /// <summary>
    /// Puts an amount back to a saved value, up to its capacity. A count saved run below nought
    /// (<see cref="TakeOneRunningBelowZero"/>) comes back as it was saved.
    /// </summary>
    public void Restore(string amount, int quantity) => _amounts[amount] = Math.Min(quantity, Capacity(amount));

    /// <summary>
    /// Takes everything <paramref name="other"/> holds in place of what this one held: what is owned and what is
    /// switched on, each amount and the most of it, each need, and what of it was carried over from another world. For a
    /// player made anew who carries what the one before carried.
    /// </summary>
    public void TakeAllOf(Inventory other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(other, this))
            return;
        _owned.Clear();
        _owned.UnionWith(other._owned);
        _switchedOn.Clear();
        _switchedOn.UnionWith(other._switchedOn);
        GoBy(other._grants);
        _needs.Clear();
        _needs.UnionWith(other._needs);
        _capacities.Clear();
        foreach ((string amount, int capacity) in other._capacities)
            _capacities[amount] = capacity;
        _amounts.Clear();
        foreach ((string amount, int quantity) in other._amounts)
            _amounts[amount] = quantity;
        _carriedOver.Clear();
        _carriedOver.UnionWith(other._carriedOver);
        _carriedCapacities.Clear();
        foreach ((string amount, int carried) in other._carriedCapacities)
            _carriedCapacities[amount] = carried;
    }
}
