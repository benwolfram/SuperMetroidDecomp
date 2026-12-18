namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What every data class the extractor fills is given, whatever file it is written to.</summary>
internal static class EngineData
{
    /// <summary>Sets values of a data class in turn, as a chain: gives the data back.</summary>
    internal static T With<T>(this T data, Action<T> set)
        where T : class
    {
        set(data);
        return data;
    }
}
