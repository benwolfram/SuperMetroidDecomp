namespace Game.Menus;

/// <summary>
/// How a screen's pages fade as they turn: in <paramref name="Levels"/> levels, the page turned from darkening
/// <paramref name="Step"/> levels once <paramref name="OutWait"/> updates have passed after each step, and the page
/// turned to, put in place over one black update, brightening as many once <paramref name="Wait"/> have. At its
/// darkest it takes <paramref name="Darkest"/> of the page away: all (1), or less where the screen goes into blocks
/// rather than black.
/// </summary>
public readonly record struct PageFade(int Levels, int Wait, int OutWait, int Step = 1, float Darkest = 1)
{
    /// <summary>How many steps the fade takes from lit to black.</summary>
    private int Steps => (Levels + Step - 1) / Step;

    /// <summary>How many updates the page turned from takes to darken.</summary>
    public int OutUpdates => Steps * (OutWait + 1);

    /// <summary>How many updates the page turned to takes to brighten.</summary>
    public int InUpdates => Steps * (Wait + 1);
}
