using Engine.Core;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A machine the game is run as in a check, whichever it runs on: Windows, Linux or macOS, each a computer drawing in a
/// window, Windows and Linux with the renderer chosen in the game, drawn with OpenGL and started on AUTO; or Android, a
/// handheld whose screen is the device's own and which lays its controls over play.
/// </summary>
public sealed class StandInPlatform : Platform
{
    private readonly string _name;
    private readonly bool _android, _windows, _computer, _renderers;

    private StandInPlatform(string name, bool android = false, bool windows = false, bool computer = false, bool renderers = false) =>
        (_name, _android, _windows, _computer, _renderers) = (name, android, windows, computer, renderers);

    /// <summary>A Windows computer.</summary>
    public static StandInPlatform Windows => new("Windows", windows: true, computer: true, renderers: true);

    /// <summary>A Linux computer.</summary>
    public static StandInPlatform Linux => new("Linux", computer: true, renderers: true);

    /// <summary>A Mac.</summary>
    public static StandInPlatform MacOs => new("macOS", computer: true);

    /// <summary>An Android handheld.</summary>
    public static StandInPlatform Android => new("Android", android: true);

    /// <inheritdoc/>
    public override bool IsAndroid => _android;

    /// <inheritdoc/>
    public override bool IsWindows => _windows;

    /// <inheritdoc/>
    public override bool WindowIsSettable => _computer;

    /// <inheritdoc/>
    public override bool RenderersChosen => _renderers;

    /// <inheritdoc/>
    public override Renderer RendererRunning => Renderer.OpenGl;

    /// <summary>Windows' renderers, Direct3D's among them; elsewhere OpenGL and Vulkan, whatever the check runs on.</summary>
    public override IReadOnlyList<Renderer> RenderersOffered =>
        _windows ? [Renderer.OpenGl, Renderer.Direct3D11, Renderer.Vulkan, Renderer.Direct3D12] : [Renderer.OpenGl, Renderer.Vulkan];

    /// <summary>
    /// The game started with AUTO, which is OpenGL here: a renderer chosen other than OpenGL is drawn with from its next
    /// start, AUTO and OpenGL are drawn with now, whatever graphics card the check runs on.
    /// </summary>
    public override bool RendererAwaitsStart(Renderer? chosen) => chosen is not null && chosen != RendererRunning;

    /// <inheritdoc/>
    public override string ToString() => _name;
}
