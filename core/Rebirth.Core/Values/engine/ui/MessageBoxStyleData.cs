namespace Rebirth.Values;

/// <summary>How message boxes look and pause play.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MessageBoxStyleData
{
    /// <summary>
    /// The messages it shows as the cartridge laid them out, by the name of each form: a message by its name, a question
    /// by its name and the answer chosen ("save_confirmation_yes").
    /// </summary>
    public Dictionary<string, NoticeData> Notices { get; set; } = [];

    /// <summary>The height of its middle.</summary>
    public int CentreY { get; set; }

    /// <summary>The radius of its window open.</summary>
    public int FullRadius { get; set; }

    /// <summary>The step of its window's opening.</summary>
    public int RadiusStep { get; set; }

    /// <summary>The updates of the pause before it opens.</summary>
    public List<MessagePauseUpdateData> BeforeOpening { get; set; } = [];

    /// <summary>The updates of the pause after it closes.</summary>
    public List<MessagePauseUpdateData> AfterClosing { get; set; } = [];

    /// <summary>Whether it silences the sounds.</summary>
    public bool SilencesSounds { get; set; }

    /// <summary>Whether a message that comes with a fanfare silences the sounds, whether or not others do.</summary>
    public bool FanfareSilencesSounds { get; set; }

    /// <summary>How many updates pass before the first read of the controls.</summary>
    public int FirstReadUpdates { get; set; }

    /// <summary>How many updates pass between reads of the controls.</summary>
    public int UpdatesBetweenReads { get; set; }

    /// <summary>The actions that move its cursor.</summary>
    public List<string> MoveActions { get; set; } = [];

    /// <summary>The sound of its cursor moving.</summary>
    public string MoveSound { get; set; } = "";

    /// <summary>How its words are lettered.</summary>
    public MessageLetteringData Written { get; set; } = new();
}
