namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>A composed sprite sheet and its name.</summary>
/// <param name="Name">The sheet's name.</param>
/// <param name="Sheet">The composed sheet.</param>
internal readonly partial record struct NamedComposedSheet(string Name, ComposedSpriteSheet Sheet);
