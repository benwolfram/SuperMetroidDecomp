using Engine.Actors;
using Rebirth.Shared;

namespace Engine.Input;

/// <summary>
/// What a control scheme is given of the player it controls (#5254): what it settles the player's intents by, beside the
/// inputs and the player's configuration. The game gives it (<see cref="Core.GameDefinition.SituationOf"/>), as the
/// player stands when it is asked: as the update's input is read, for the scheme's own answer
/// (<see cref="ControlScheme.Step"/>), and as the player's update begins, for what the scheme settles of it
/// (<see cref="ControlScheme.Settle"/>).
/// </summary>
public sealed record SchemeSituation
{
    /// <summary>No player to control: before play, or with no one in it.</summary>
    public static SchemeSituation None { get; } = new();

    /// <summary>The player's state; none with no player.</summary>
    public PlayerState? State { get; init; }

    /// <summary>The player's form (<see cref="Player.Standing"/>, <see cref="Player.Crawling"/> and the rest).</summary>
    public string Form { get; init; } = "";

    /// <summary>The way the player aims.</summary>
    public Aim Aim { get; init; }

    /// <summary>The way the player faces.</summary>
    public Facing Facing { get; init; }

    /// <summary>Whether the player is on the ground.</summary>
    public bool OnGround { get; init; }

    /// <summary>Whether the player is in another's hands, held by something that moves them.</summary>
    public bool InAnothersHands { get; init; }

    /// <summary>Whether the player is boosting, running at its full speed.</summary>
    public bool Boosting { get; init; }

    /// <summary>Whether the player may crawl here, which they need to roll up.</summary>
    public bool MayCrawl { get; init; }

    /// <summary>The item in the player's hand; empty for none.</summary>
    public string InHand { get; init; } = "";

    /// <summary>Whether the game's rules have a quick morph roll the player up in the state they are in, as Redux's ITEM CANCEL with down does (#5255).</summary>
    public bool QuickMorphs { get; init; }

    /// <summary>Whether the player spins toward a wall within reach of a jump off it.</summary>
    public bool SpinsTowardWall { get; init; }

    /// <summary>The way the player was launched away from a wall by a jump off it the scheme asked for, on the update before; none otherwise.</summary>
    public Facing? LaunchedAway { get; init; }

    /// <summary>Whether play is held to the cartridge's, which sets aside everything the cartridge does not do.</summary>
    public bool HeldToCartridge { get; init; }
}
