using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// What follows a moment (<see cref="Moment"/>), held as data: on the moment, by whom it names if it names one, if its
/// condition holds, it does each of the things it gives, in the order they stand here. A room's file gives rules of its own
/// (<see cref="Room.Rules"/>), and the game's one file of them rules for every room
/// (<see cref="Core.GameDefinition.RulesFile"/>), each by a name, so that a mod adds one beside the others:
/// <code>
/// "rules": { "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" } }
/// </code>
/// </summary>
[Tool]
[GlobalClass]
public partial class MomentRule : Resource
{
    /// <summary>The moment it answers.</summary>
    [Export]
    public Moment On { get; set; }

    /// <summary>Who or what the moment is to be by (<see cref="Moment"/> says what each is by); empty for anyone.</summary>
    [Export]
    public string By { get; set; } = "";

    /// <summary>The condition under which it acts; null for always.</summary>
    [Export]
    public Condition? When { get; set; }

    /// <summary>The facts it records.</summary>
    [Export]
    public string[] Records { get; set; } = [];

    /// <summary>The patch of the room's terrain it puts in place, by name; empty for none.</summary>
    [Export]
    public string AppliesPatch { get; set; } = "";

    /// <summary>The definition of the enemy it brings into the room; empty for none.</summary>
    [Export]
    public string Spawns { get; set; } = "";

    /// <summary>Where that enemy comes in.</summary>
    [Export]
    public Vector2I SpawnsAt { get; set; }

    /// <summary>The thing in the room it tells <see cref="What"/>, by name; empty for none.</summary>
    [Export]
    public string Tells { get; set; } = "";

    /// <summary>The word it tells that thing.</summary>
    [Export]
    public string What { get; set; } = "";

    /// <summary>The sound it has heard, by name; empty for none.</summary>
    [Export]
    public string Plays { get; set; } = "";

    /// <summary>The message it has shown, by name; empty for none.</summary>
    [Export]
    public string Shows { get; set; } = "";

    /// <summary>Does what it gives in <paramref name="room"/>, if the moment is by whom it names and its condition holds.</summary>
    /// <param name="room">The room the moment is in.</param>
    /// <param name="by">What the moment is by, by each of the names it may be named by.</param>
    internal void Answer(Room room, params ReadOnlySpan<string> by)
    {
        if ((By.Length > 0 && !by.Contains(By)) || When?.IsTrue(room) == false)
            return;
        foreach (string fact in Records)
            room.Session.Progress.Record(fact);
        if (AppliesPatch.Length > 0)
            room.Terrain.ApplyPatch(AppliesPatch);
        if (Spawns.Length > 0)
        {
            Actors.Enemy enemy = room.Content.MakeEnemy(Spawns);
            enemy.Position = PixelPosition.FromWhole(SpawnsAt.X, SpawnsAt.Y);
            room.Spawn(enemy);
        }

        if (Tells.Length > 0)
        {
            ITriggerTarget told = room.GetNodeOrNull(Tells) as ITriggerTarget
                ?? throw new InvalidOperationException($"A rule of the room \"{room.Name}\" tells \"{Tells}\" to \"{What}\", and the room has nothing of that name that can be told.");
            told.Triggered(What);
        }

        if (Plays.Length > 0)
            room.Session.Sounds.Request(Plays);
        if (Shows.Length > 0)
            room.Session.RequestMessage(Shows);
    }
}
