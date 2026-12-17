using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The project's own art and sounds, kept as files with the extractor, which carries them in itself: those that are assets
/// as they stand (<c>Own/</c>, laid out as the assets are, #5129), and the shapes it draws in the cartridge's colours
/// (<c>Shapes/</c>, white on clear, #5135).
/// </summary>
public sealed partial class EngineAssetWriter
{
    private const string OwnResource = "Own/", ShapeResource = "Shapes.";

    /// <summary>Writes the project's own pictures and sounds, each at the path it is kept at.</summary>
    /// <exception cref="InvalidDataException">One is neither a picture nor a sound.</exception>
    private void WriteOwn()
    {
        foreach (string resource in typeof(EngineAssetWriter).Assembly.GetManifestResourceNames().Where(name => name.StartsWith(OwnResource, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            string path = resource[OwnResource.Length..];
            byte[] file = Carried(resource);
            if (path.EndsWith(".ogg", StringComparison.Ordinal))
            {
                _tree.WriteSound(path, file);
                continue;
            }

            if (!path.EndsWith(".png", StringComparison.Ordinal))
                throw new InvalidDataException($"The project's own file {path} is neither a picture nor a sound.");
            (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(file);
            _tree.WritePicture(path, width, height, pixels, PictureSource.Made("the project's own art"));
            if (path.StartsWith(ReadoutFolder, StringComparison.Ordinal))
            {
                WriteGlow(path, pixels, width, height);
                WriteGlow(path, pixels, width, height, LargeReadout);
            }
        }
    }

    /// <summary>One of the shapes the project keeps: which of its pixels are inked, row by row, and its size.</summary>
    private static (bool[] Ink, int Width, int Height) Shape(string name)
    {
        (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(Carried($"{ShapeResource}{name}.png"));
        return ([.. pixels.Select(pixel => pixel.A != 0)], width, height);
    }

    private static byte[] Carried(string resource)
    {
        using Stream stream = typeof(EngineAssetWriter).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"The extractor carries no file {resource}.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
