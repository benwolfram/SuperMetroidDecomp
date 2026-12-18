namespace Rebirth.Values;

/// <summary>How the pause screen fades.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseFadeData
{
    /// <summary>How many levels of darkness it fades through.</summary>
    public int Levels { get; set; }

    /// <summary>How many updates each level lasts.</summary>
    public int Wait { get; set; }

    /// <summary>How many updates each level lasts as a page fades out.</summary>
    public int PageOutWait { get; set; }
}
