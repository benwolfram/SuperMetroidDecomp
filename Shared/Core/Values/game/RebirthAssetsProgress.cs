namespace Rebirth.Values;

/// <summary>
/// How far the making of the game's assets has come: the assets are written from the ROM in a fixed number of parts,
/// and file by file. The extractor's program prints one a line, and the game reads them as it shows its progress.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonLine]
[Rebirth.Shared.NotForMods("What the asset maker tells the game as it works.")]
public sealed partial class RebirthAssetsProgress
{
    /// <summary>What is being done: the name, among the setup's words, of the words that say it (#4834).</summary>
    public string Doing { get; set; } = "";

    /// <summary>How many parts of the writing have started, the steps of the sounds and the music taken among them.</summary>
    public int Part { get; set; }

    /// <summary>How many parts the writing has.</summary>
    public int Parts { get; set; }

    /// <summary>How many files have been written.</summary>
    public int Files { get; set; }
}
