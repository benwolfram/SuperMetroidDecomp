using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Enemies.Gunship;

/// <summary>The gunship's takeoff (#1406, #1538): how long its engines take to fire up, and the look they show once they do.</summary>
internal static partial class GunshipTakeoffDefinitions
{
    /// <summary>The gunship's look once its engines fire up for the takeoff, which its hull and the takeoff's dust show.</summary>
    internal static EncounterLook TakeoffLook { get; } = new(EncounterArtwork.Gunship, "Takeoff");
}
