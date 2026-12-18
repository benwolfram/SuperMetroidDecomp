namespace Engine.Actors.Components;

/// <summary>
/// The sides of the standard screen a picture is shown again beyond, so it reaches on into the wide screen: repeated,
/// [ABC][ABC][ABC], as stars are (#4518), or turned over against its own edge, [CBA][ABC][CBA], where the picture says
/// (<see cref="ActorVisual.TurnsOverBeyond"/>).
/// </summary>
[Flags]
public enum SidesBeyond
{
    /// <summary>Shown once, ending at its edges.</summary>
    None = 0,

    /// <summary>Shown again to the left of itself.</summary>
    Left = 1,

    /// <summary>Shown again to the right of itself.</summary>
    Right = 2,
}
