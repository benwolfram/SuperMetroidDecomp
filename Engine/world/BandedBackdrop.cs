using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A backdrop whose picture slides sideways in bands of rows, each at its own speed, as the layers of a sky do. The
/// picture lies in the room as its <see cref="Backdrop.ScrollShare"/> says, and every band of it is shown moved along
/// by how far that band has drifted, in whole pixels, coming round again at the picture's width. Rows no band covers
/// are shown where they lie.
/// </summary>
/// <remarks>
/// Its data file lists the bands from the top down, each from its first row to the next band's, the last to "to":
/// <code>
/// { "bands": [ { "from": 0, "drift": 0.5 }, { "from": 16, "drift": 0.75 } ], "to": 1280 }
/// </code>
/// A drift is in pixels an update. The bands start undrifted as the room is set up, and drift on each time the room
/// shows itself.
/// </remarks>
[Tool]
public partial class BandedBackdrop : Backdrop
{
    /// <summary>The data file of its bands, as a path within the assets tree.</summary>
    [Export(PropertyHint.File)]
    public string BandsFile { get; set; } = "";

    /// <summary>Each band: its first row, the row just past its last, how far it drifts an update, and how far it has drifted.</summary>
    private (int From, int To, Pixels Drift, Pixels Drifted)[] _bands = [];

    /// <inheritdoc/>
    internal override void Setup(ContentLibrary content, Vector2I roomSize)
    {
        base.Setup(content, roomSize);
        if (BandsFile.Length == 0)
            throw new InvalidOperationException($"The banded backdrop \"{Name}\" names no file of bands.");
        var data = new BackdropBandsData();
        content.ReadData(BandsFile, data.Deserialize);
        List<BackdropBandData> listed = data.Bands;
        int end = data.To;
        var bands = new (int, int, Pixels, Pixels)[listed.Count];
        for (int index = 0; index < listed.Count; index++)
        {
            int from = listed[index].From, to = index + 1 < listed.Count ? listed[index + 1].From : end;
            if (to <= from)
                throw new ContentException(BandsFile, $"has a band that begins at row {from}, at or past where it ends, {to}.");
            bands[index] = (from, to, listed[index].Drift, Pixels.Zero);
        }

        _bands = bands;
    }

    /// <summary>Its bands drift by themselves: no wave of the room's is shown on it.</summary>
    internal override void ShowWave(Ui.RowWave? wave)
    {
    }

    /// <inheritdoc/>
    internal override void Follow(Vector2I viewTopLeft, Vector2I thrown, Rect2 area)
    {
        base.Follow(viewTopLeft, thrown, area);
        for (int index = 0; index < _bands.Length; index++)
            _bands[index].Drifted += _bands[index].Drift;
        RedrawPicture();
    }

    /// <inheritdoc/>
    protected override void DrawPicture(CanvasItem on, Texture2D texture)
    {
        var size = new Vector2I(texture.GetWidth(), texture.GetHeight());
        int row = 0;
        foreach ((int from, int to, _, Pixels drifted) in _bands)
        {
            Rows(on, texture, size, row, from, 0);
            Rows(on, texture, size, from, to, drifted.Whole);
            row = to;
        }

        Rows(on, texture, size, row, size.Y, 0);
    }

    /// <summary>Lays, on <paramref name="on"/>, the picture's rows from one to just short of another across the room, moved along by a drift.</summary>
    private void Rows(CanvasItem on, Texture2D texture, Vector2I size, int from, int to, int drifted)
    {
        to = Math.Min(to, size.Y);
        if (to <= from)
            return;
        var rows = new Rect2(0, from, size.X, to - from);

        // A drift moves the band the way a scrolled picture moves: on by so many pixels, toward the left.
        Rect2 fills = Fills;
        float start = Mathf.Floor(fills.Position.X / size.X) * size.X - (((drifted % size.X) + size.X) % size.X);
        for (float x = start; x < fills.End.X; x += size.X)
            DrawWithinRoom(on, texture, new Rect2(x, from, size.X, to - from), rows);
    }
}
