using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs
/// it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to
/// dust, row by row, and is gone.
/// </summary>
/// <remarks>Its data file names the timeline it lies in, "look", and how many "rows" of it there are to crumble.</remarks>
public partial class Corpse : Enemy
{
    /// <inheritdoc/>
    public override CorpseValues Values => (CorpseValues)base.Values;

    /// <inheritdoc/>
    protected override CorpseValues NewValues() => new();

    /// <summary>
    /// A drained husk that crumbles to dust gives off no light, the faint glow of every enemy included (the owner's,
    /// 2026-12-03, #4437: "the "dusted" enemies that crumble when you touch them should not emit light").
    /// </summary>
    protected override bool GlowsFaintly => false;

    /// <summary>Where its dust rises from, from its middle, in pixels.</summary>
    [Export]
    public Vector2I DustFrom { get; set; } = new(-14, 16);

    private RowCrumble? _crumble;

    /// <summary>
    /// A hit starts it crumbling and lands as on any enemy that nothing harms: the shot goes on as from such an enemy,
    /// a shot that pierces enemies through it and any other ended, as the cartridge's ordinary shot reaction has it.
    /// </summary>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        Crumble();
        return HitResult.Hurt;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part) => Crumble();

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _crumble = null;
        Play(Values.LiesIn);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_crumble is null)
        {
            if (PlayerRestsAgainstIt())
                _crumble = new RowCrumble(Values.Rows, Values.DisturbedUpdates);
            return;
        }

        if (!_crumble.Step(LeaveDust))
            return;
        // Once it has started to go, nothing touches it.
        AlwaysActive = true;
        foreach (Collider part in GetChildren().OfType<Collider>())
            part.Enabled = false;
        Visual?.ShowRows(_crumble.Rows);
        if (_crumble.IsOver)
            Vanish();
    }

    /// <summary>Starts it crumbling at once.</summary>
    private void Crumble()
    {
        _crumble ??= new RowCrumble(Values.Rows);
        _crumble.StartNow();
    }

    /// <summary>
    /// Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one
    /// of the room's places while it plays and is not made with none free.
    /// </summary>
    private void LeaveDust()
    {
        RandomDraw roll = Random.Last;
        int spread = roll.Part(1, 1) * 2 + roll.Part(3, 2) * 8;
        if (Values.DustEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.DustEffect), Position + PixelOffset.FromWhole(DustFrom.X + spread, DustFrom.Y), holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        if (Room.Session.EnemyPasses % 8 == 0)
            Sound(Values.DustSound);
    }
}
