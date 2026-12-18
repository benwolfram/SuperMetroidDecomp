using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The Zebetites: the living barriers before Mother Brain. Only one stands at a time. It mends itself a little every
/// update, so it falls only to a quick run of missiles. A hit that empties its health fells it, and it falls on its
/// next turn of its own, which the hit's hurt holds off, standing as it is until then; then the next one along takes
/// its place, and how many have fallen is remembered for good. Some are a single column, some a pair of stubs, one
/// above and one below: the upper is the Zebetite, and it makes the lower on its first turn, as an enemy of its own,
/// as the cartridge's makes its linked half. The two share their health: a hit on either leaves both at what it left
/// the one struck, and both mend; the lower, emptied, simply falls, and the upper's fall brings on the next.
/// </summary>
/// <remarks>
/// Its data lists its "barriers" in the order they stand, each with where its middle is ("x", "y"), half its height
/// ("half_height") and whether it is a "pair", whose stubs sit "pair_offset" pixels above and below the middle; and
/// "health_pictures" for a single one and "pair_health_pictures" for a stub of a pair, each with the least "health" a
/// "picture" is shown from, highest first. Its visual is "Visual", its hurtbox "Hurtbox" and its solid "Solid".
/// </remarks>
public partial class Zebetite : Enemy
{
    /// <inheritdoc/>
    public override ZebetiteValues Values => (ZebetiteValues)base.Values;

    /// <inheritdoc/>
    protected override ZebetiteValues NewValues() => new();

    /// <summary>The fact recorded for each one that has fallen, with its number after it.</summary>
    [Export]
    public string FallenFact { get; set; } = "zebetite_destroyed_";

    private sealed record Barrier(int X, int Y, int HalfHeight, bool Pair);

    private readonly List<Barrier> _barriers = [];
    private readonly List<(int Health, string Picture)> _pictures = [];
    private readonly List<(int Health, string Picture)> _pairPictures = [];
    private int _standing;

    /// <summary>The upper stub of the pair this is the lower stub of; none for the Zebetite itself.</summary>
    private Zebetite? _upper;

    /// <summary>The other stub of its pair, while both stand.</summary>
    private Zebetite? _partner;

    /// <summary>Whether the pair standing has yet to make its lower stub: on its first turn of its own.</summary>
    private bool _makesLower;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _barriers.Clear();
        _barriers.AddRange(Values.Barriers.Select(barrier => new Barrier(barrier.X, barrier.Y, barrier.HalfHeight, barrier.Pair)));
        foreach ((List<(int, string)> pictures, List<ZebetitePictureData> given, string name) in new[]
        {
            (_pictures, Values.HealthPictures, "health pictures"), (_pairPictures, Values.PairHealthPictures, "pair health pictures"),
        })
        {
            pictures.Clear();
            pictures.AddRange(given.Select(picture => (picture.Health, picture.Picture)));
            if (pictures.Count == 0)
                throw new InvalidDataException($"A Zebetite must be given at least one of its {name}.");
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        if (_upper is { } upper)
        {
            // The lower stub stands under its upper one, as long as it is, with its health.
            (_standing, _partner) = (upper._standing, upper);
            Barrier barrier = _barriers[_standing];
            Position = upper.Position + PixelOffset.FromWhole(0, Values.PairOffset * 2);
            Health.Take(Health.Current - upper.Health.Current);
            Shape(barrier.HalfHeight);
            ShowHealth();
            return;
        }

        _standing = 0;
        while (_standing < _barriers.Count && Room.Session.Progress.Has(FallenFact + _standing))
            _standing++;
        Stand();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Its touch is a hit of no damage, as the cartridge's is the ordinary enemy touch: it knocks her back and leaves her
    /// safe for a while.
    /// </remarks>
    protected override bool TouchesWithoutDamage => true;

    /// <summary>A hit on one stub of a pair leaves the other at the health it left this one, and flashing as it does.</summary>
    protected override void OnHurt(Hit hit, Collider part)
    {
        Sound(Values.ShotSound);
        ShareHealth();
    }

    /// <summary>
    /// A shot that strikes it and does it no harm, a beam's, is heard as any shot on it is and still leaves the other
    /// stub at its health, as the cartridge's answer to any shot does: one into an emptied lower stub, lying after its
    /// upper has fallen and the next Zebetite stood, empties that Zebetite too.
    /// </summary>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        Sound(Values.ShotSound);
        ShareHealth();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Emptied, it does not fall yet: it stands as it is, solid where it stood, until its next turn of its own, as the
    /// cartridge's main step finds its health gone (<see cref="Behave"/>).
    /// </remarks>
    protected override bool DiesAtOnce(Hit hit)
    {
        Sound(Values.ShotSound);
        ShareHealth();
        return false;
    }

    /// <summary>Gives the other stub of its pair the health it has, and its flash.</summary>
    private void ShareHealth()
    {
        if (_partner is not { IsDead: false } partner || !IsInstanceValid(partner))
            return;
        partner.Health.Take(partner.Health.Current - Health.Current);
        partner.FlashFor(HurtFlashLeft);
        partner.ShowHealth();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // The pair standing makes its lower stub on its first turn, in the room's next free place among its enemies.
        if (_makesLower)
        {
            _makesLower = false;
            MakeLower();
        }

        if (Health.IsEmpty)
        {
            Fall();
            return;
        }

        Health.Restore(1);
        ShowHealth();
    }

    /// <summary>Makes the lower stub of the pair standing, an enemy of its own of this same definition.</summary>
    private void MakeLower()
    {
        var lower = (Zebetite)Room.Content.MakeEnemy(DataFile);
        lower._upper = this;
        if (Room.Spawn(lower))
            _partner = lower;
    }

    /// <summary>
    /// It falls. The lower stub of a pair is simply gone; the Zebetite is remembered fallen, and the next one along
    /// stands in its place, or with none left it is gone.
    /// </summary>
    private void Fall()
    {
        LeaveFallEffect();
        _partner = null;
        if (_upper is not null)
        {
            Die();
            return;
        }

        Room.Session.Progress.Record(FallenFact + _standing);
        _standing++;
        if (_standing >= _barriers.Count)
        {
            Die();
            return;
        }

        Health.Restore(Values.MaxHealth);
        Stand();
    }

    /// <summary>
    /// Stands the barrier whose turn it is where it belongs, or is gone if none is left: at its upper stub where it is a
    /// pair, whose lower stub it makes on its first turn.
    /// </summary>
    private void Stand()
    {
        if (_standing >= _barriers.Count)
        {
            Vanish();
            return;
        }

        Barrier barrier = _barriers[_standing];
        Position = PixelPosition.FromWhole(barrier.X, barrier.Pair ? barrier.Y - Values.PairOffset : barrier.Y);
        _makesLower = barrier.Pair;
        Shape(barrier.HalfHeight);
        ShowHealth();
    }

    /// <summary>Sizes its column.</summary>
    private void Shape(int halfHeight)
    {
        foreach (string name in new[] { "Hurtbox", "Solid" })
        {
            if (GetNodeOrNull<Collider>(name) is not { } collider)
                continue;
            collider.Rect = new PixelRect(collider.Rect.Left, -halfHeight, collider.Rect.Width, halfHeight * 2);
        }
    }

    /// <summary>Shows the picture for its health.</summary>
    private void ShowHealth()
    {
        if (_standing >= _barriers.Count)
            return;
        List<(int Health, string Picture)> pictures = _barriers[_standing].Pair ? _pairPictures : _pictures;
        string picture = pictures[^1].Picture;
        foreach ((int health, string candidate) in pictures)
        {
            if (Health.Current >= health)
            {
                picture = candidate;
                break;
            }
        }

        GetNodeOrNull<ActorVisual>("Visual")?.Show(picture);
    }

    /// <summary>Leaves the effect of its fall where it stood.</summary>
    private void LeaveFallEffect()
    {
        if (Values.FallEffect.Length > 0)
            LeaveEffect(Values.FallEffect, Position);
    }
}
