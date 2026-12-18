using SuperMetroid.Core.Frontend.Intro;
namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>The Ceres destruction blasts' actors and where each wave places them.</summary>
internal static partial class CeresExplosionDefinitions
{
    /// <summary>First delayed small-explosion actor.</summary>
    /// <remarks>Its animation burns through the small explosion's pictures, then deletes. It runs as a typed cinematic sprite animation.</remarks>
    public static CinematicActorDefinition<CeresAnimation> InitialActor =>
        new(CeresAnimation.SmallExplosion);

    /// <summary>Cyclic repeating small-explosion actor.</summary>
    /// <remarks>Its animation repeats the small explosion's pictures and a blank six times, then deletes. It runs as a typed cinematic sprite animation.</remarks>
    public static CinematicActorDefinition<CeresAnimation> RepeatingActor =>
        new(CeresAnimation.RepeatingSmallExplosion);

    /// <summary>Final delayed large-explosion actor.</summary>
    /// <remarks>Its animation repeats the large explosion's pictures and a blank seven times, then deletes. It runs as a typed cinematic sprite animation.</remarks>
    public static CinematicActorDefinition<CeresAnimation> FinalWaveActor =>
        new(CeresAnimation.LargeExplosion);

    /// <summary>Final station blast actor created as the station explodes.</summary>
    /// <remarks>Its animation burns through the station blast's pictures, then deletes. It runs as a typed cinematic sprite animation.</remarks>
    public static CinematicActorDefinition<CeresAnimation> StationBlastActor =>
        new(CeresAnimation.StationBlast);
}
