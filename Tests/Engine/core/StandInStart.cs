using Engine.Content;
using Engine.Core;
using Engine.Input;

namespace Engine.Tests.Core;

/// <summary>Starting a game loop for a check that needs no assets.</summary>
public static class StandInStart
{
    /// <summary>Starts <paramref name="loop"/> with an assets folder holding nothing and save slots nothing is written to.</summary>
    public static void StartStandIn(this GameLoop loop, GameDefinition definition, IInputSource source) =>
        loop.Start(
            definition,
            source,
            Nothing.Value,
            Engine.Content.InstalledMods.None,
            new SaveFile(Path.Combine(Path.GetTempPath(), "engine-checks", "no-saves"), definition.SaveSlots),
            new Options());

    /// <summary>
    /// An assets folder holding nothing, but the list of its pictures' names, which lists none: made once
    /// for the process, in a folder of its own, as the checks run in processes side by side.
    /// </summary>
    private static readonly Lazy<ContentLibrary> Nothing = new(() =>
    {
        string folder = Path.Combine(Path.GetTempPath(), "engine-checks", $"no-assets-{Environment.ProcessId}");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, PictureNames.File), """{ "pictures": {} }""");
        return new ContentLibrary(folder);
    });
}
