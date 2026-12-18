using SuperMetroid.AssetExtraction.Frontend.GameOver;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>The extractor's map from game-over text elements to the bank-$81 streams extraction walks.</summary>
public static partial class GameOverTextSources
{
    /// <summary>The bank-$81 pointer of <paramref name="element"/>'s command stream.</summary>
    public static ushort Pointer(GameOverTextElement element) =>
        GameOverTextSourceDefinitions.Pointers.ContainsKey(element)
            ? GameOverTextSourceDefinitions.Pointers[element]
            : throw new ArgumentOutOfRangeException(nameof(element), element, "Not a game-over text element.");
}
