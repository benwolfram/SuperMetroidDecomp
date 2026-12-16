using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World;

/// <content>What mods' code is offered of a room that is no member as it stands.</content>
public partial class Room
{
    /// <summary>Whether <paramref name="fact"/> is recorded in the game's progress.</summary>
    /// <param name="fact">The fact, by its name: the game's own or one of your own.</param>
    /// <returns>Whether it is recorded.</returns>
    [ForMods]
    private bool HasFact(string fact) => Session.Progress.Has(fact);

    /// <summary>Records <paramref name="fact"/> in the game's progress, which the saved game keeps.</summary>
    /// <param name="fact">The fact, by its name. Begin your own with your mod's name, so that no other mod's is the same.</param>
    [ForMods]
    private void RecordFact(string fact) => Session.Progress.Record(fact);

    /// <summary>A whole number from 0 up to, and not, <paramref name="count"/>, by the game's own chance: a recording played again draws the same.</summary>
    /// <param name="count">How many numbers there are to draw from, 1 or more.</param>
    /// <returns>The number drawn.</returns>
    [ForMods]
    private int RandomBelow(int count) => Session.Random.NextBelow(count);

    /// <summary>Brings in an enemy made from <paramref name="definition"/> at <paramref name="at"/>, named <paramref name="name"/> in the room.</summary>
    /// <param name="definition">The enemy's definition, by its path, as "enemies/multiviola.json".</param>
    /// <param name="name">What the room knows it by; no other thing in the room has it.</param>
    /// <param name="at">Where in the room it comes in.</param>
    /// <returns>The enemy.</returns>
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
    /// <param name="name">Its name in the room's file, or the one it was brought in by.</param>
    /// <returns>The enemy, or nil.</returns>
    [ForMods("enemy")]
    private Enemy? EnemyNamed(string name) => _enemies.FirstOrDefault(enemy => enemy.Name == name && !enemy.IsDead);

    /// <summary>The thing named <paramref name="name"/> in the room that is no enemy; nil where none is.</summary>
    /// <param name="name">Its name in the room's file.</param>
    /// <returns>The thing, or nil.</returns>
    [ForMods("object")]
    private RoomObject? ObjectNamed(string name) => _objects.FirstOrDefault(thing => thing.Name == name);

    /// <summary>The sequence named <paramref name="name"/> of the room; nil where it has none.</summary>
    /// <param name="name">Its name in the room's file.</param>
    /// <returns>The sequence, or nil.</returns>
    [ForMods("sequence")]
    private RoomSequence? SequenceNamed(string name) => GetNodeOrNull(name) as RoomSequence;

    /// <summary>Tells the thing named <paramref name="name"/> in the room <paramref name="what"/>, as a trigger does: a gate to "open", a sequence to "start".</summary>
    /// <param name="name">The name of what is told, in the room's file. It is an error where the room has no such thing that can be told.</param>
    /// <param name="what">The word it is told.</param>
    [ForMods]
    private void Tell(string name, string what) =>
        (GetNodeOrNull(name) as ITriggerTarget ?? throw new ArgumentException($"The room has nothing named \"{name}\" that can be told.")).Triggered(what);

    /// <summary>Puts the patch <paramref name="name"/> of the room's layout in place.</summary>
    /// <param name="name">The patch, by its name in the room's layout.</param>
    [ForMods]
    private void ApplyPatch(string name) => Terrain.ApplyPatch(name);

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name);

    /// <summary>Has the message <paramref name="name"/>, one of the game's words, shown as soon as none is.</summary>
    /// <param name="name">The message, by its name among the words of <c>languages/</c>.</param>
    [ForMods]
    private void ShowMessage(string name) => Session.RequestMessage(name);

    /// <summary>The width and height of the room.</summary>
    [ForMods]
    private PixelOffset Size => PixelOffset.FromWhole(Terrain.WidthInPixels, Terrain.HeightInPixels);

    /// <summary>The corner of the view at the top left, and what of the room is seen is right of it and below.</summary>
    [ForMods]
    private PixelPosition View => PixelPosition.FromWhole(Session.Camera.View.Left, Session.Camera.View.Top);
}
