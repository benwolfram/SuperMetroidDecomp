namespace SuperMetroid.Core.Escape.Artwork;

/// <summary>The extracted escape warnings (#2422): each message's lines as the assets hold them, wording and placement.</summary>
public sealed partial class EscapeTypewriterPresentation
{
    /// <summary>Loaded Ceres warning lines and where each starts.</summary>
    private readonly EscapeTypewriterMessage ceres;
    /// <summary>Loaded Zebes time-bomb warning lines and where each starts.</summary>
    private readonly EscapeTypewriterMessage zebes;

    /// <summary>Retains the two messages the extractor read and validated, their lines as extracted.</summary>
    internal EscapeTypewriterPresentation(Dictionary<EscapeTypewriterMessageId, EscapeTypewriterMessage> messages)
    {
        ceres = messages[EscapeTypewriterMessageId.Ceres];
        zebes = messages[EscapeTypewriterMessageId.Zebes];
    }

    /// <summary>Returns the extracted warning text and placement for one escape scenario.</summary>
    /// <param name="id">Ceres or Zebes message identity.</param>
    /// <returns>The retained message with its extracted lines, in the order they are typed.</returns>
    public EscapeTypewriterMessage Get(EscapeTypewriterMessageId id) =>
        // The remaining member, EscapeTypewriterMessageId.Zebes.
        id == EscapeTypewriterMessageId.Ceres ? ceres : zebes;
}
