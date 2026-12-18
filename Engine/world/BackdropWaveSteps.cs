using Engine.Content;

namespace Engine.World;

/// <summary>
/// The wave a <see cref="BackdropWaveEffect"/> plays on the rows of what lies behind its room: a table of whole
/// pixels gone round a row at a time, shown a step at a time. Each step shows for a number of updates and the next
/// draws the table a row further up, or further down.
/// </summary>
/// <remarks>
/// It is a data file:
/// <code>
/// { "offsets": [1, 1, 0, 0, -1, -1, 0, 0], "updates": 6, "down": false,
///   "below_surface": true, "moves_down": false, "shown_at_start": 0 }
/// </code>
/// </remarks>
/// <param name="Offsets">How many pixels further on a row reads its picture, one entry a row.</param>
/// <param name="Updates">How many updates each step shows for.</param>
/// <param name="Down">Whether rows read further down their picture; otherwise further across.</param>
/// <param name="BelowSurface">Whether only the rows below the surface of the room's liquid are waved, the table counted from the first of them; otherwise every row in view, counted from the view's top.</param>
/// <param name="MovesDown">Whether each step draws the table a row further down; otherwise a row further up.</param>
/// <param name="ShownAtStart">How many updates its first step counts as shown as the room is set up.</param>
public sealed record BackdropWaveSteps(IReadOnlyList<int> Offsets, int Updates, bool Down, bool BelowSurface, bool MovesDown, int ShownAtStart)
{
    /// <summary>Reads a wave from its data file.</summary>
    /// <summary>The wave the data file at <paramref name="path"/> writes.</summary>
    /// <exception cref="ContentException">The file cannot be read, or its values cannot make one.</exception>
    public static BackdropWaveSteps Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new BackdropWaveStepsData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data));
    }

    /// <summary>The wave <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">Its table is empty or too long, or a step lasts no update.</exception>
    public static BackdropWaveSteps From(BackdropWaveStepsData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        int[] offsets = [.. data.Offsets];
        if (offsets.Length < 1 || offsets.Length > Ui.Recolouring.MostWaveEntries)
            throw new InvalidDataException($"A wave lists {offsets.Length} entries; a wave's table has 1 to {Ui.Recolouring.MostWaveEntries}.");
        if (data.Updates < 1)
            throw new InvalidDataException($"A wave's steps last {data.Updates} updates, where they must last at least 1.");
        return new BackdropWaveSteps(offsets, data.Updates, data.Down, data.BelowSurface, data.MovesDown, data.ShownAtStart);
    }
}
