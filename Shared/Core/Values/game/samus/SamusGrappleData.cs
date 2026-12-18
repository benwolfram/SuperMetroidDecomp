namespace Rebirth.Values;

/// <summary>The values of Samus's grapple beam.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusGrappleData
{
    /// <summary>How fast it extends straight.</summary>
    public Pixels ExtendSpeed { get; set; }

    /// <summary>How fast it extends diagonally.</summary>
    public Pixels ExtendDiagonalSpeed { get; set; }

    /// <summary>How much longer it grows each update.</summary>
    public int LengthEachUpdate { get; set; }

    /// <summary>The substeps of each update it is moved in.</summary>
    public int Substeps { get; set; }

    /// <summary>How near it picks up a pickup.</summary>
    public int PickupReach { get; set; }

    /// <summary>How many updates pass before it picks up.</summary>
    public int PickupDelay { get; set; }

    /// <summary>How many updates she is unhittable after a shock.</summary>
    public int ShockInvincibleUpdates { get; set; }

    /// <summary>How many updates a shock knocks her back.</summary>
    public int ShockKnockbackUpdates { get; set; }

    /// <summary>How far it reaches.</summary>
    public int Reach { get; set; }

    /// <summary>The damage it does.</summary>
    public int Damage { get; set; }

    /// <summary>The beams it fires as.</summary>
    public string FiringBeams { get; set; } = "";

    /// <summary>The numbers of its swing.</summary>
    public GrappleSwingData Swing { get; set; } = new();

    /// <summary>The pictures of its line.</summary>
    public GrappleLineData Line { get; set; } = new();
}
