using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>Checks of the pictures of rooms' tiles a library keeps once read (#4439).</summary>
public sealed class TileSurfacesChecks
{
    /// <summary>
    /// A tile's picture is read from its file once, four bytes a pixel whatever its file holds, and kept: asked for again,
    /// by the library or one made from it for a set of graphics, it is the picture read, its file no longer read.
    /// </summary>
    [Check]
    public void ATilesPictureIsReadOnceAsFourBytesAPixelAndKeptForEveryLibraryMadeFromIt()
    {
        // Wholly opaque, a picture is written and read again as three bytes a pixel.
        Image written = Image.CreateEmpty(4, 4, false, Image.Format.Rgb8);
        written.Fill(new Color(0.5f, 0.25f, 1f));
        using var assets = new TempAssets().WithBytes("tiles/set/a.png", written.SavePngToBuffer());

        ContentLibrary.PictureSurfaces first = assets.Library.TileSurfaces("tiles/set/a.png");
        Expect.Equal(Image.Format.Rgba8, first.Picture.GetFormat());
        File.Delete(assets.FileOf("tiles/set/a.png"));

        Expect.True(ReferenceEquals(first, assets.Library.TileSurfaces("tiles/set/a.png")), "the picture asked for again is not the picture read");
        Expect.True(ReferenceEquals(first, assets.Library.DrawnWith("set").TileSurfaces($"tiles/{ContentLibrary.GraphicsPlaceholder}/a.png")),
            "a library made for a set of graphics does not share the pictures read");
    }
}
