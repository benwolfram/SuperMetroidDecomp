using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Frontend.FileSelect;

/// <summary>
/// The selected slot's helmet turn (#2359), played by the shared animation player: it turns to face the player and its visor
/// shines, each picture for the extracted hold (#1615), and rests on its last. The turn starts on its first picture, one
/// update from its second.
/// </summary>
internal sealed partial class FileSelectHelmetAnimation
{
    /// <summary>The pictures of the turn, in the order it shows them; it rests on the last.</summary>
    internal static IReadOnlyList<FileSelectHelmetFrame> Turn { get; } =
    [
        FileSelectHelmetFrame.TurnedAway, FileSelectHelmetFrame.Turning, FileSelectHelmetFrame.ShineLeft,
        FileSelectHelmetFrame.ShineLeftOfMiddle, FileSelectHelmetFrame.ShineRightOfMiddle, FileSelectHelmetFrame.ShineRight,
        FileSelectHelmetFrame.SparkleTall, FileSelectHelmetFrame.SparkleWide,
    ];
}
