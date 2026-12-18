using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// A power that, while active, makes the player's own body deliver a hit to whatever it touches: enemies, barriers
/// and blocks alike. The engine knows that it is active and what hit it gives; the game says when it is active.
/// </summary>
public sealed class BodyPower
{
    /// <summary>A power of the given name, damage and kinds, not yet active.</summary>
    public BodyPower(string name, int damage, params HitKind[] kinds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Hit = new Hit(damage, HitSide.Player, kinds);
    }

    /// <summary>The power's name.</summary>
    public string Name { get; }

    /// <summary>The hit the player's body delivers while the power is active.</summary>
    public Hit Hit { get; private init; }

    /// <summary>How many updates fewer than for any other hit what the power's hit harms shows that it was hurt.</summary>
    public int FlashFewer
    {
        get => Hit.FlashFewer;
        init => Hit = Hit with { FlashFewer = value };
    }

    /// <summary>Whether what the power's hit harms makes no cry of its own.</summary>
    public bool Quiet
    {
        get => Hit.Quiet;
        init => Hit = Hit with { Quiet = value };
    }

    /// <summary>Whether the power is active: the body delivers its hit to whatever touches it.</summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Whether the body delivers the power's hit to the blocks in the way of its moves. An active power does; a game
    /// sets this by itself for a power that still breaks its way on an update when the body is no attack on what
    /// touches it.
    /// </summary>
    public bool ClearsWay
    {
        get => _clearsWay || IsActive;
        set => _clearsWay = value;
    }

    private bool _clearsWay;
}
