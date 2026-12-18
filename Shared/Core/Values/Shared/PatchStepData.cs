namespace Rebirth.Values;

/// <summary>One step of a change to a room's terrain.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PatchStepData
{
    /// <summary>The patch applied.</summary>
    public string? Patch { get; set; }

    /// <summary>The patch taken back.</summary>
    public string? Reverts { get; set; }

    /// <summary>How many updates it stands for; only the last step may stand for none.</summary>
    public int? Updates { get; set; }

    /// <summary>The sound heard as it is made.</summary>
    public string? Sound { get; set; }
}
