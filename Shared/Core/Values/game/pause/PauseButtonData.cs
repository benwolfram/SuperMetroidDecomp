namespace Rebirth.Values;

/// <summary>A button of the pause screen's bar.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseButtonData : PlaceData
{
    /// <summary>Its picture lit.</summary>
    public string Lit { get; set; } = "";

    /// <summary>The words written over it lit, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> LitWords { get; set; } = [];

    /// <summary>Its picture dim.</summary>
    public string Dim { get; set; } = "";
}
