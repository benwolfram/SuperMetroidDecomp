namespace Rebirth.Values;

/// <summary>
/// A part of the equipment page moved down (#4806), to make room above it: its place and size on the screen, and how
/// far down it goes. Its base is drawn that far lower and taken from where it lay, so the band it leaves shows what lies
/// under the page, and the words, controls and selector places whose corners lie in it go down with it.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class LoweredPartData : PlaceData
{
    /// <summary>How wide it is.</summary>
    public int Width { get; set; }

    /// <summary>How high it is.</summary>
    public int Height { get; set; }

    /// <summary>How many pixels down it goes.</summary>
    public int Down { get; set; }
}
