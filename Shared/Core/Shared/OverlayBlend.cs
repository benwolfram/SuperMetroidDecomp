namespace Rebirth.Shared;

/// <summary>How a layer drawn over what lies behind it mixes with it.</summary>
public enum OverlayBlend
{
    /// <summary>Drawn over it.</summary>
    Mix,

    /// <summary>Added to it.</summary>
    Add,

    /// <summary>Taken from it.</summary>
    Subtract,
}
