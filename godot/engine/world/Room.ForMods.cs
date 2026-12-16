using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World;

/// <content>What mods' code is offered of a room that is no member as it stands.</content>
public partial class Room
{
    /// <summary>Whether <paramref name="fact"/> is recorded in the game's progress.</summary>
    [ForMods]
    private bool HasFact(string fact) => Session.Progress.Has(fact);

    /// <summary>Records <paramref name="fact"/> in the game's progress, which the saved game keeps.</summary>
    [ForMods]
    private void RecordFact(string fact) => Session.Progress.Record(fact);

    /// <summary>A whole number from 0 up to, and not, <paramref name="count"/>, by the game's own chance: a recording played again draws the same.</summary>
    [ForMods]
    private int RandomBelow(int count) => Session.Random.NextBelow(count);

    /// <summary>Brings in an enemy made from <paramref name="definition"/> at <paramref name="at"/>, named <paramref name="name"/> in the room.</summary>
    [ForMods]
    private Enemy Spawn(string definition, string name, PixelPosition at)
    {
        Enemy enemy = Content.MakeEnemy(definition);
        enemy.Name = name;
        enemy.Position = at;
        Spawn(enemy);
        return enemy;
    }

    /// <summary>The enemy named <paramref name="name"/> in the room; nil where none is there any more.</summary>
    [ForMods("enemy")]
    private Enemy? EnemyNamed(string name) => _enemies.FirstOrDefault(enemy => enemy.Name == name && !enemy.IsDead);

    /// <summary>The thing named <paramref name="name"/> in the room that is no enemy; nil where none is.</summary>
    [ForMods("object")]
    private RoomObject? ObjectNamed(string name) => _objects.FirstOrDefault(thing => thing.Name == name);

    /// <summary>The sequence named <paramref name="name"/> of the room; nil where it has none.</summary>
    [ForMods("sequence")]
    private RoomSequence? SequenceNamed(string name) => GetNodeOrNull(name) as RoomSequence;

    /// <summary>Tells the thing named <paramref name="name"/> in the room <paramref name="what"/>, as a trigger does: a gate to "open", a sequence to "start".</summary>
    [ForMods]
    private void Tell(string name, string what) =>
        (GetNodeOrNull(name) as ITriggerTarget ?? throw new ArgumentException($"The room has nothing named \"{name}\" that can be told.")).Triggered(what);

    /// <summary>Puts the patch <paramref name="name"/> of the room's layout in place.</summary>
    [ForMods]
    private void ApplyPatch(string name) => Terrain.ApplyPatch(name);

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name);

    /// <summary>Has the message <paramref name="name"/>, one of the game's words, shown as soon as none is.</summary>
    [ForMods]
    private void ShowMessage(string name) => Session.RequestMessage(name);

    /// <summary>The width and height of the room.</summary>
    [ForMods]
    private PixelOffset Size => PixelOffset.FromWhole(Terrain.WidthInPixels, Terrain.HeightInPixels);

    /// <summary>The corner of the view at the top left, and what of the room is seen is right of it and below.</summary>
    [ForMods]
    private PixelPosition View => PixelPosition.FromWhole(Session.Camera.View.Left, Session.Camera.View.Top);
}
