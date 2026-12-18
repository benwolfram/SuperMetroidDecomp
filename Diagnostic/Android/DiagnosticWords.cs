namespace Engine.Content;

/// <summary>
/// The names of the words the Android diagnostic shows before its run and after it (#4942), each in the game's words in
/// the player's language.
/// </summary>
public static class DiagnosticWords
{
    /// <summary>What the run does, and that any button starts it.</summary>
    public const string Intro = "diagnostic_intro";

    /// <summary>The report is ready, what it holds, and that any button saves it where the player chooses.</summary>
    public const string Ready = "diagnostic_ready";

    /// <summary>The report is saved.</summary>
    public const string Saved = "diagnostic_saved";
}
