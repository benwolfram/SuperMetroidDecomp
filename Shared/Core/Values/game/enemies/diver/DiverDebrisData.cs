namespace Rebirth.Values;

/// <summary>One piece of debris a Diver throws up as it burrows.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DiverDebrisData
{
    /// <summary>The side it is thrown to.</summary>
    public int Side { get; set; }

    /// <summary>Its speed across.</summary>
    public Pixels Across { get; set; }

    /// <summary>Its speed up.</summary>
    public Pixels Up { get; set; }
}
