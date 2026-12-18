namespace Engine.World;

/// <summary>The groups of things in a room that can be stopped for an update while the rest run.</summary>
[Flags]
public enum Stopped
{
    /// <summary>Nothing is stopped.</summary>
    Nothing = 0,

    /// <summary>The player.</summary>
    Player = 1,

    /// <summary>Enemies.</summary>
    Enemies = 2,

    /// <summary>The player's own shots.</summary>
    PlayerShots = 4,

    /// <summary>
    /// The room's objects, and the terrain's own changes: blocks giving way, broken blocks growing back, and the
    /// patches being played on it.
    /// </summary>
    Objects = 8,

    /// <summary>
    /// What the enemies launch and leave, each of which holds one of the room's places: their shots, what a death
    /// or a shot leaves, and pickups. Stopped, they neither move nor count on, and they are not shown. They still
    /// strike the player, and still meet the player's shots, unless the enemies are stopped too. While the enemies
    /// are stopped and these are not, they go on moving and counting but strike no one.
    /// </summary>
    Launched = 16,

    /// <summary>The terrain's moving tiles and the backdrops' moving pictures, and the tiles sight has shown, fading back.</summary>
    Animations = 32,

    /// <summary>The room's colour effects, and the effects that run among them (<see cref="RoomEffect.HeldBy"/>).</summary>
    Colours = 64,

    /// <summary>
    /// The rest of the room: its liquid, its other effects, its sequences, the view following the player, and what
    /// the room's blocks and liquid do to the player.
    /// </summary>
    Surroundings = 128,

    /// <summary>The whole room: its objects, its animations, its colours and its surroundings.</summary>
    Room = Objects | Animations | Colours | Surroundings,

    /// <summary>Every projectile and pickup: the player's shots and what the enemies launch and leave.</summary>
    Projectiles = PlayerShots | Launched,

    /// <summary>Everything.</summary>
    Everything = Player | Enemies | Projectiles | Room,
}
