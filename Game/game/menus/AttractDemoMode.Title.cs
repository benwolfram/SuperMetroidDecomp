namespace Game.Menus;

/// <summary>The game's demos are the title's: after them the title comes back.</summary>
public partial class AttractDemoMode
{
    /// <summary>
    /// After the last of a set the title begins again from its opening, the music stopped; a demo cut short by a press
    /// brings the title back at rest.
    /// </summary>
    private partial Engine.Core.GameMode AfterDemos(bool cutShort) =>
        new TitleMode(cutShort ? TitleMode.Beginning.AtRest : TitleMode.Beginning.AfterDemos);
}
