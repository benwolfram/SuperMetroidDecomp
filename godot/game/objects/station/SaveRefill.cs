using Engine.Actors;
using Engine.World.Objects;

namespace Game;

/// <summary>
/// What a save station that fills Samus does with her before it asks to save
/// (<see cref="SaveStationValues.FillsBeforeAsking"/>): she is held in the saving pose, the low-energy warning is
/// turned off, and on each update each amount it fills is filled by its own step, no further than full. It asks on the
/// first update that finds all of them full, which is the first when she comes full, and so before the save is written.
/// </summary>
public sealed class SaveRefill : IStationPrelude
{
    private readonly Inventory _inventory;
    private readonly IReadOnlyList<SaveRefillData> _refills;

    /// <summary>The refill of <paramref name="samus"/> by <paramref name="refills"/>, her warning turned off as it
    /// begins.</summary>
    public SaveRefill(Player samus, IReadOnlyList<SaveRefillData> refills)
    {
        ArgumentNullException.ThrowIfNull(samus);
        ArgumentNullException.ThrowIfNull(refills);
        _inventory = samus.Inventory;
        _refills = refills;
        ((IWarnsOfLowEnergy)samus).SilenceLowEnergyWarning();
    }

    /// <inheritdoc/>
    public bool Continues()
    {
        bool filling = false;
        foreach (SaveRefillData refill in _refills)
        {
            if (_inventory.IsFull(refill.Amount))
                continue;
            _inventory.Add(refill.Amount, refill.EachUpdate);
            filling = true;
        }

        return filling;
    }
}
