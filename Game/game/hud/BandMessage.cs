using Godot;

namespace Game;

/// <summary>A piece of a paragraph of a message on the visor: words; or something drawn among them, of its own size (a button's key, an item's icon, a button's name).</summary>
public readonly record struct BandPiece(string Words, Control? Drawn = null, Vector2I Size = default);

/// <summary>
/// A message as the visor's band shows it (<see cref="VisorBand"/>): an item's, with its <paramref name="Title"/>, the item's
/// <paramref name="Picture"/>, if it has one, how it is used and its description; or, with no title, a station's or the ship's
/// notice, its lines as <paramref name="Use"/>, and the words of its <paramref name="Answers"/> where it asks.
/// </summary>
public sealed record BandMessage(
    string Title, IReadOnlyList<IReadOnlyList<BandPiece>> Use, IReadOnlyList<IReadOnlyList<BandPiece>> Description, Texture2D? Picture = null, (string Yes, string No)? Answers = null)
{
    /// <summary>Whether it is a notice, not an item's.</summary>
    public bool IsNotice => Title.Length == 0;
}
