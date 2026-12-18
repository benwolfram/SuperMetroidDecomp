namespace Engine.Content;

/// <summary>
/// What the data files at some paths are written as: the game lists its own (<c>DataForms</c>), and those of the kinds that
/// lie wherever something names them are here. The build writes the reference of what mods reach from them
/// (<c>docs/mod-api</c>, #5074); nothing goes by them as the game runs.
/// </summary>
/// <param name="Paths">The files' paths, a <c>*</c> standing for any part of one; or, of those that lie anywhere, the value they hold that none of another kind does.</param>
/// <param name="Written">The class they are written as.</param>
public sealed record DataForm(string Paths, Type Written)
{
    /// <summary>The files at <paramref name="paths"/>, a <c>*</c> standing for any part of one.</summary>
    /// <typeparam name="T">What they are written as.</typeparam>
    public static DataForm Of<T>(string paths) => new(paths, typeof(T));

    /// <summary>The files that lie wherever something names them and hold <paramref name="value"/>, which none of another kind does.</summary>
    /// <typeparam name="T">What they are written as.</typeparam>
    private static DataForm Holding<T>(string value) => new(value, typeof(T));

    /// <summary>The kinds of file known by what they hold.</summary>
    public static IReadOnlyList<DataForm> ByWhatTheyHold { get; } =
    [
        Holding<ProjectileTrailData>("every"),
        Holding<TimelineData>("steps"),
        Holding<ShotData>("projectile"),
        Holding<PixelFontData>("characters"),
        Holding<TerrainLayoutData>("tile_size"),
        Holding<DefinitionData>("scene"),
    ];
}

/// <summary>A thing made from a definition, whose values it reads as it enters its room.</summary>
internal interface IReadsDefinition
{
    /// <summary>The definition, by its path in the assets tree; empty for a thing with none.</summary>
    string DataFile { get; }
}
