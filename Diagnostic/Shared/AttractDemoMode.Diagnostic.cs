namespace Game.Menus;

/// <summary>A diagnostic run has no title: its demos are its reel's (<see cref="DemoReel"/>).</summary>
public partial class AttractDemoMode
{
    /// <summary>
    /// The reel begins again. A run ends as the last of its demos plays out (SuperMetroid.HasDiagnosed), before the
    /// reel is played; and nothing is pressed in it to cut a demo short.
    /// </summary>
    private partial Engine.Core.GameMode AfterDemos(bool cutShort) => new DemoReel();
}
