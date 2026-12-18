using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A falling spark, dripped by a Spark: it falls, drifting a little to one side and leaving a trail, and where it
/// meets the floor it skips up and skitters off sideways, four times as fast, until the timeline it skitters by ends.
/// </summary>
public partial class FallingSpark : Projectile
{
    private FallingSparkValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public FallingSparkValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => LoadValues(room.Content);

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!Velocity.Y.IsNegative)
        {
            // Its settings let it through terrain, so that meeting the floor is its own to act on. It feels for the
            // floor as the cartridge's does, by a move of its own before it falls: down by a 256th of a pixel for each
            // whole pixel of its speed, tried as an enemy's shot is, so its bottom edge already in a block is met,
            // and the creep stays where nothing is. Its fall by its own speed then meets nothing.
            if (MoveAgainstTerrain(room, Pixels.FromNumber(Velocity.Y.Whole / 256.0), across: false))
            {
                Velocity = new PixelVelocity(Velocity.X * Values.SkitterTimes, -Pixels.FromNumber(Values.SkipSpeed));
                Position -= PixelOffset.FromWhole(0, Values.SkipLift);
                if (Values.SkitterTimeline.Length > 0)
                    PlayTimeline(Values.SkitterTimeline);
                return;
            }

            // At its fastest its whole speed stands and its part of a pixel still takes gravity's share.
            Pixels faster = Velocity.Y + Pixels.FromNumber(Values.Gravity);
            Velocity = Velocity.WithY(faster.Whole < Values.FallSpeedLimit ? faster : faster.WithWhole(Velocity.Y.Whole));
        }

        // Its trail is timed by the short count, which a door's scroll starts over, as the old game's sparks are, and
        // is left where this update's move takes it.
        if (Values.TrailEffect.Length > 0 && room.Session.Clock.ShortUpdates % Values.TrailEvery == 0)
            room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.TrailEffect), Position + Velocity.OverOneUpdate));
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new FallingSparkValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
