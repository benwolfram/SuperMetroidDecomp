using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Ki-Hunter's spit of acid: it gathers at the mouth, shoots forward, and falls in an arc. A wall stops it going
/// across; the floor splashes it.
/// </summary>
/// <remarks>
/// Its timeline's cue "launch" has it jump forward on its next update and fly from the one after. The timeline of its splash has the cues "stop", which holds it still,
/// and "end", which removes it; its data names the splash's file ("splash"), which lies in the folder its own
/// timeline is in, since each Ki-Hunter's acid is of that Ki-Hunter's colours. Its settings let it through terrain,
/// which it meets itself.
/// </remarks>
public partial class KiHunterAcid : Projectile
{
    private KiHunterAcidValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public KiHunterAcidValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private PixelVelocity _launch;

    /// <summary>Whether its launch is due: its timeline has asked for it, and its next move is the jump forward.</summary>
    private bool _launchDue;
    private bool _flying;
    private bool _splashed;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        // It waits at the mouth until its timeline launches it.
        _launch = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        switch (cue)
        {
            case "launch":
                _launchDue = true;
                break;
            case "stop":
                Velocity = PixelVelocity.Zero;
                break;
            case "end":
                Leave(room);
                break;
        }
    }

    /// <summary>It is moved by its own class, down and then across, each tried where it ends.</summary>
    protected override bool MovesItself => true;

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // The move after its timeline asked for its launch is the jump forward, and nothing more on that update: it
        // flies from the one after.
        if (_launchDue)
        {
            _launchDue = false;
            Position += PixelOffset.FromWhole(_launch.X.IsNegative ? -Values.LaunchShift : Values.LaunchShift, 0);
            Velocity = _launch;
            _flying = true;
            return;
        }

        if (!_flying || _splashed)
            return;

        // It moves as the cartridge's enemy shots do, down first: stopped there, it splashes where that leaves it.
        if (MoveAgainstTerrain(room, Velocity.Y, across: false))
        {
            _splashed = true;
            Velocity = PixelVelocity.Zero;
            PlayTimeline($"{Settings.Timeline[..Settings.Timeline.LastIndexOf('/')]}/{Values.Splash}");
            return;
        }

        // Then across, where a wall only ends its speed across, and it gains no fall on that update. With no speed
        // across its right side is still tried where it lies.
        if (MoveAgainstTerrain(room, Velocity.X, across: true))
        {
            Velocity = Velocity.WithX(Pixels.Zero);
            return;
        }

        Pixels faster = Velocity.Y + Pixels.FromNumber(Values.Gravity), fastest = Pixels.FromNumber(Values.FastestFall);
        Velocity = Velocity.WithY(faster >= fastest ? fastest : faster);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new KiHunterAcidValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
