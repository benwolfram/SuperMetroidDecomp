using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The flames of a swooper's tail (<see cref="Swooper"/>), an enemy of their own as the cartridge has them: placed
/// right after their swooper, they take their turn after it, and only within the window enemies take their turns in,
/// by where the flames themselves last stood, unless the room lists them to act out of it. On a turn they draw a
/// random number nothing uses and then go to their swooper: unseen while it shows no flames, and otherwise put as far
/// below it as it says, playing the flames it says. Out of the window they stay where they were and draw nothing,
/// though their swooper flies on. No shot meets them and they touch nothing; a power bomb's blast reaches them as it
/// reaches any enemy, by where they stand, and hurts them: the hurt holds their turns off as it would their swooper's,
/// and they act out of the window from then on. Emptied of energy so, they die as their swooper would.
/// </summary>
/// <remarks>
/// Under a frozen swooper they are unseen and stay where they were, and are not frozen themselves: they go on
/// taking their turns within the window and drawing their number on each, as the cartridge's flames copy their
/// swooper's freeze time and nothing else of its being frozen. Their data is their swooper's: its energy, its hurt
/// and what it leaves, and its pictures, of which they play the timelines "flames_down" and "flames_up".
/// </remarks>
public partial class SwooperFlames : Enemy, IReachedByBlast
{
    /// <summary>The swooper they are the flames of.</summary>
    [Export]
    public NodePath Leader { get; set; } = new();

    private Swooper? _swooper;

    /// <summary>Their data file is their swooper's, read as the swooper reads it.</summary>
    protected override SwooperValues NewValues() => new();

    /// <summary>A blast reaches them while they live, whatever passes them by otherwise.</summary>
    public bool IsReachedByBlast => !IsDead;

    /// <summary>No shot meets them.</summary>
    public override bool IsHitBy(HitSide side) => false;

    /// <summary>They touch nothing.</summary>
    protected override void Touch(Collider part)
    {
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _swooper = GetNodeOrNull<Swooper>(Leader)
            ?? throw new InvalidOperationException($"The flames \"{Name}\" name no swooper they are the flames of.");
        Show(false);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Swooper swooper = _swooper ?? throw new InvalidOperationException($"The flames \"{Name}\" are in no room.");
        Room.Session.Random.Next();
        if (swooper.IsDead)
        {
            Room.Remove(this);
            return;
        }

        if (swooper.IsFrozen || swooper.FlamesShown is not { } flames)
        {
            Show(false);
            return;
        }

        if (Playing != flames)
            Play(flames);
        Position = PixelPosition.FromWhole(swooper.Position.X.Whole, swooper.Position.Y.Whole + swooper.FlamesBelow);
        Show(true);
    }

    private void Show(bool shown)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.SetShown(shown);
    }
}
