using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the bombs Mother Brain spits. It drops to the floor and bounces along it, each bounce lower than the
/// last, turning back at the far wall; after its last bounce it bursts, and fire races away along the floor both
/// ways. Only the burst of one of Samus's bombs destroys it, and then it may leave something behind.
/// </summary>
/// <remarks>
/// Its data names the shot of its "flare", the fire it leaves, the "flame_damage" that fire's flames deal, and the
/// effects of its "dust_effect" and "explosion_effect". Its settings say what it may leave when destroyed.
/// </remarks>
public partial class MotherBrainBomb : Projectile
{
    private MotherBrainBombValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public MotherBrainBombValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private static readonly Pixels FallAcceleration = Pixels.FromNumber(7 / 256.0);
    private static readonly Pixels FallDrag = Pixels.FromNumber(1 / 128.0);
    private static readonly Pixels BounceRise = Pixels.FromWhole(-2);
    private static readonly Pixels BounceSpeed = Pixels.FromNumber(7 / 16.0);

    /// <summary>How hard each bounce in turn is pulled back down.</summary>
    private static readonly Pixels[] BounceGravities =
    [
        Pixels.FromNumber(1 / 16.0), Pixels.FromNumber(1 / 8.0), Pixels.FromNumber(1 / 4.0), Pixels.FromNumber(7 / 16.0),
        Pixels.FromNumber(11 / 16.0), Pixels.FromNumber(15 / 16.0), Pixels.FromNumber(19 / 16.0), Pixels.FromNumber(23 / 16.0),
    ];

    private PixelVelocity _speed;
    private int _bounce = -1;

    /// <summary>How many flames follow one another each way from its burst.</summary>
    public int Flames { get; set; }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (!hit.Carries(new HitKind(HitKinds.Bomb)))
            return HitResult.Ignored;
        // It is gone first, giving back the place it held; then its dust, one of the enemies' shots on the cartridge,
        // takes the highest free place, and is not made with none free; and what it drops comes last.
        Room room = Room;
        End(room);
        if (Values.DustEffect.Length > 0)
            room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.DustEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        if (Settings.Drops is { } drops)
            Pickup.Dropped(room, drops, Position);
        return HitResult.Destroyed;
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_bounce >= BounceGravities.Length)
        {
            Burst(room);
            return;
        }

        Pixels pull;
        if (_bounce >= 0)
        {
            pull = BounceGravities[_bounce];
        }
        else
        {
            // On its first fall it loses its speed across as it goes.
            Pixels across = _speed.X.Abs() - FallDrag;
            _speed = _speed.WithX(across.IsNegative ? Pixels.Zero : _speed.X.IsNegative ? -across : across);
            pull = FallAcceleration;
        }

        _speed = _speed.WithY(_speed.Y + pull);
        Position += _speed.OverOneUpdate;
        if (Position.X.Whole >= Values.RightWall)
            _speed = _speed.WithX(-_speed.X);
        if (Position.Y.Whole < Values.Floor)
            return;
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(Values.Floor));
        _speed = new PixelVelocity(_speed.X.IsNegative ? -BounceSpeed : BounceSpeed, BounceRise);
        _bounce++;
    }

    /// <summary>Bursts where it is, and sends its fire along the floor.</summary>
    private void Burst(Room room)
    {
        // It is gone before its fire and its explosion are left, which may so take the place it held; the explosion
        // is one of the enemies' shots on the cartridge, and is not made with no place free. Its fire is what it goes
        // on into, playing its first update in this same turn, as the cartridge's place goes on with the fire.
        Leave(room);
        if (Values.Flare.Length > 0)
        {
            var fire = (RidleyFireball)ShotType.Read(room.Content, Values.Flare).Launch(Position, PixelVelocity.Zero, Side, Launcher, Hit.Source);
            (fire.Afterburns, fire.RunsAcross, fire.FlameDamage) = (Flames, true, Values.FlameDamage);
            GoOnInto(room, fire);
        }

        if (Values.ExplosionEffect.Length > 0)
            room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.ExplosionEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        if (Values.ExplosionSound.Length > 0)
            room.Session.Sounds.Request(Values.ExplosionSound, priority: SoundPriority.Low, from: this);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new MotherBrainBombValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
