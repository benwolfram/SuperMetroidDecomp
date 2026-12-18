namespace SuperMetroid.Core.Frontend.FileSelect;

/// <summary>File-copy arrow placement, glow rotation and sheet frames; the arrows' compositions belong to the extractor (#1463).</summary>
public static partial class FileCopyArrowDefinitions
{
    /// <summary>The delay before the arrows' glow first moves on a colour.</summary>
    public const int InitialGlowDelay = 8;
    /// <summary>The delay between later steps of the arrows' glow.</summary>
    internal const int GlowDelay = 4;
    /// <summary>
    /// The colours the arrows' rotation cycles through, so the steps it takes before the arrows show their first colouring
    /// again (#1512).
    /// </summary>
    public const int RotationSteps = 7;
    /// <summary>The screen X every file-copy arrow uses.</summary>
    internal const int OriginX = 20;
    /// <summary>The screen Y of a short arrow between slots A and B.</summary>
    internal const int UpperShortArrowY = 88;
    /// <summary>The screen Y of a short arrow between slots B and C.</summary>
    internal const int LowerShortArrowY = 120;
    /// <summary>The screen Y of a long arrow between slots A and C.</summary>
    internal const int LongArrowY = 104;

    /// <summary>Every arrow shape the file-select sheet pictures.</summary>
    public static IReadOnlyList<FileCopyArrowShape> Shapes { get; } =
        [FileCopyArrowShape.ShortDown, FileCopyArrowShape.ShortUp, FileCopyArrowShape.LongDown, FileCopyArrowShape.LongUp];

    /// <summary>The sheet frame showing arrow shape <paramref name="shape"/>.</summary>
    public static string FrameName(FileCopyArrowShape shape) => $"CopyArrow.{FileCopyArrowShapeKeys.Written.Of(shape)}";
}
