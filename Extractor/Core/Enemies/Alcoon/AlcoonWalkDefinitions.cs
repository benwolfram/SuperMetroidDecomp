namespace SuperMetroid.Core.Enemies.Alcoon;

/// <summary>The random length of an Alcoon's walk.</summary>
internal static partial class AlcoonWalkDefinitions
{
    /// <summary>How far an Alcoon walking either way moves each stride: two pixels.</summary>
    internal static SignedSixteenSixteen StrideDistance { get; } = SignedSixteenSixteen.FromWholePixels(2);
}
