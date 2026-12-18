using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// Names the pause frame's pictures (#1467): each area's backdrop without its button rows, the button rows without their
/// labels, and each label lit or dim; and says which labels each highlight lights.
/// </summary>
internal static partial class PauseFramePictures
{
    /// <summary>The frame name of <paramref name="area"/>'s backdrop, its area lettering included, without the button rows.</summary>
    internal static string BackdropFrame(AreaId area) => $"Pause.Backdrop.{AreaIdKeys.Written.Of(area)}";

    /// <summary>The frame name of the button rows without their labels.</summary>
    internal const string ButtonRowsFrame = "Pause.ButtonRows";

    /// <summary>The frame name of <paramref name="label"/>, lit or dim.</summary>
    internal static string ButtonFrame(PauseButtonLabel label, PauseButtonLabelShade shade) =>
        $"Pause.Button.{PauseButtonLabelKeys.Written.Of(label)}.{PauseButtonLabelShadeKeys.Written.Of(shade)}";
}
