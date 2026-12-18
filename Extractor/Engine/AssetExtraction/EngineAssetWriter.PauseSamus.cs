using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus in colour for the equipment page (#4805), which no stock page shows: for each of the page's wireframes, a
/// picture of its size with Samus as the ending's reward shows her waiting in her suit, her body with her helmet over it,
/// in the ending's own colours, and the wireframe's white lines and dots that point from her to her equipment over her.
/// A mod that shows it in the wireframe's place, as Super Metroid Redux's Coloured Samus does, colours it as her suit
/// with her colours file.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The ending's timelines of Samus waiting in her suit: her body, and her helmet over it.</summary>
    private const string SuitedIdle = "suited_idle", HelmetIdle = "helmet_idle";

    /// <summary>How far, in pixels, Samus in colour lies in from the left and bottom edges of the wireframe's picture, as the wireframe does.</summary>
    private const int SuitedSamusMargin = 4;

    /// <summary>A picture of Samus waiting in her suit in the ending, and where its corner lies on the screen there.</summary>
    private readonly record struct SuitedSamusPiece(string Picture, int X, int Y);

    /// <summary>
    /// The pictures of Samus waiting in her suit in the ending, body first, as the ending is written
    /// (<see cref="WriteEnding"/>); null before.
    /// </summary>
    private SuitedSamusPiece[]? _suitedSamusAtRest;

    /// <summary>Whether <paramref name="path"/> is a picture of Samus waiting in her suit in the ending, which the pause screen draws her in colour from.</summary>
    private static bool IsSuitedSamusAtRestPicture(string path) =>
        path.StartsWith($"cinematics/ending/{SuitedIdle}/", StringComparison.Ordinal)
        || path.StartsWith($"cinematics/ending/{HelmetIdle}/", StringComparison.Ordinal);

    /// <summary>
    /// Writes Samus in colour in place of <paramref name="wireframe"/>, whose picture is <paramref name="wireframePicture"/>,
    /// at a picture of its size in <paramref name="folder"/>: Samus waiting in her suit in the ending, placed
    /// <see cref="SuitedSamusMargin"/> pixels in from its left and bottom edges, and over her every pure white pixel of
    /// the wireframe, the lines and dots that point to her equipment.
    /// </summary>
    /// <exception cref="InvalidOperationException">The ending is not written yet.</exception>
    /// <exception cref="InvalidDataException">Samus does not fit in the wireframe's picture.</exception>
    private void WriteSuitedSamusInColour(PauseWireframe wireframe, string wireframePicture, string folder)
    {
        SuitedSamusPiece[] pieces = _suitedSamusAtRest
            ?? throw new InvalidOperationException("The pause screen is written before the ending, whose Samus it draws in colour.");
        RgbaPixel[] lines = _tree.ReadPicture(wireframePicture, out Extent16<ImagePixels> size);
        var read = pieces.Select(piece => (Piece: piece, Pixels: _tree.ReadPicture(piece.Picture, out Extent16<ImagePixels> pieceSize), Size: pieceSize)).ToArray();

        // The pieces as the ending places them, moved together so the left and bottom of what they show lie in from the
        // picture's.
        int left = read.Min(each => each.Piece.X), bottom = read.Max(each => each.Piece.Y + each.Size.Y);
        int moveX = SuitedSamusMargin - left, moveY = size.Y - SuitedSamusMargin - bottom;
        var pixels = new RgbaPixel[size.X * size.Y];
        foreach ((SuitedSamusPiece piece, RgbaPixel[] shown, Extent16<ImagePixels> pieceSize) in read)
        {
            for (int y = 0; y < pieceSize.Y; y++)
            {
                for (int x = 0; x < pieceSize.X; x++)
                {
                    RgbaPixel pixel = shown[y * pieceSize.X + x];
                    if (pixel.A == 0)
                        continue;
                    int atX = piece.X + moveX + x, atY = piece.Y + moveY + y;
                    if (atX < 0 || atX >= size.X || atY < 0 || atY >= size.Y)
                        throw new InvalidDataException($"Samus waiting in her suit ({piece.Picture}) does not fit in the wireframe's picture {wireframePicture}.");
                    pixels[atY * size.X + atX] = pixel;
                }
            }
        }

        for (int i = 0; i < pixels.Length; i++)
        {
            if (lines[i] is { A: > 0, R: 255, G: 255, B: 255 })
                pixels[i] = lines[i];
        }

        _tree.WritePicture(
            $"{folder}/{EngineSheets.FileName($"Pause.Equipment.Samus.{PauseWireframeKeys.Of(wireframe)}")}.png", size.X, size.Y, pixels,
            PictureSource.Made("Samus in colour for the equipment page: the ending's Samus waiting in her suit, with the wireframe's pointing lines over her"));
    }
}
