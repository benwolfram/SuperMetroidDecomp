using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>Checks of the size a library draws a picture at: its name's, whatever size its file is (#4759).</summary>
public sealed class PictureSizeChecks
{
    /// <summary>The picture as extracted: three by two pixels.</summary>
    private const int Width = 3, Height = 2;

    /// <summary>A picture of <paramref name="width"/> by <paramref name="height"/>, every pixel <paramref name="colour"/>.</summary>
    private static byte[] Picture(int width, int height, Color colour)
    {
        Image picture = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        picture.Fill(colour);
        return picture.SavePngToBuffer();
    }

    /// <summary>
    /// A picture redrawn in place at twice the resolution, its file overwritten in the assets folder as a player edits it,
    /// is drawn at the size its name gives, its file's every pixel kept for drawing.
    /// </summary>
    [Check]
    public void APictureRedrawnLargerIsDrawnAtItsNamesSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/edited.png", Picture(Width, Height, Colors.Red));
        System.IO.File.WriteAllBytes(assets.FileOf("pictures/edited.png"), Picture(Width * 2, Height * 2, Colors.Blue));
        Texture2D texture = assets.Library.LoadTexture("pictures/edited.png");
        Expect.Equal(new Vector2(Width, Height), texture.GetSize());
        Image drawn = assets.Library.LoadPicture("pictures/edited.png").GetImage();
        Expect.Equal(new Vector2I(Width * 2, Height * 2), drawn.GetSize());
        Expect.Equal(Colors.Blue, drawn.GetPixel(0, 0));
    }

    /// <summary>
    /// A picture redrawn at four times the resolution is read by code that reads its pixels a game pixel to a pixel:
    /// a tile's picture packed into the tiles' atlas (it refused one and the game closed at the first door, #4812), a
    /// picture read as an image, and a loaded picture's pixels. Each game pixel reads as the file's pixel at its place.
    /// </summary>
    [Check]
    public void APictureRedrawnLargerIsReadAtItsNamesSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/edited.png", Picture(Width, Height, Colors.Red));
        Image larger = Image.CreateEmpty(Width * 4, Height * 4, false, Image.Format.Rgba8);
        larger.Fill(Colors.Blue);
        larger.FillRect(new Rect2I(Width * 4 - 4, 0, 4, 4), Colors.Green);
        System.IO.File.WriteAllBytes(assets.FileOf("pictures/edited.png"), larger.SavePngToBuffer());

        foreach (Image read in (Image[])[
            assets.Library.TileSurfaces("pictures/edited.png").Picture,
            assets.Library.ReadPicture("pictures/edited.png"),
            ContentLibrary.PixelsOf(assets.Library.LoadTexture("pictures/edited.png")),
        ])
        {
            Expect.Equal(new Vector2I(Width, Height), read.GetSize());
            Expect.Equal(Colors.Blue, read.GetPixel(0, 0));
            Expect.Equal(Colors.Green, read.GetPixel(Width - 1, 0));
            Expect.Equal(Colors.Blue, read.GetPixel(Width - 1, 1));
        }
    }

    /// <summary>
    /// A room's tile redrawn at four times the resolution is read for drawing with its file's every pixel, and packed on a
    /// page of as many pixels to one of the game's, drawn at the tile's size; one as extracted, packed with it, is packed
    /// as it is (#5100).
    /// </summary>
    [Check]
    public void ATileRedrawnLargerIsDrawnWithItsFilesEveryPixel()
    {
        const int tile = 16, larger = 4;
        using TempAssets assets = new TempAssets().WithBytes("tiles/set/edited.png", Picture(tile, tile, Colors.Red))
            .WithBytes("tiles/set/extracted.png", Picture(tile, tile, Colors.Yellow));
        Image redrawn = Image.CreateEmpty(tile * larger, tile * larger, false, Image.Format.Rgba8);
        redrawn.Fill(Colors.Blue);
        redrawn.SetPixel(1, 0, Colors.Green);
        System.IO.File.WriteAllBytes(assets.FileOf("tiles/set/edited.png"), redrawn.SavePngToBuffer());

        Image read = assets.Library.TileSurfacesDrawn("tiles/set/edited.png").Picture;
        Expect.Equal(redrawn.GetSize(), read.GetSize());
        Expect.Equal(Colors.Green, read.GetPixel(1, 0));
        Expect.Equal(Colors.Blue, read.GetPixel(2, 0));

        var atlas = new Engine.World.TileAtlas(assets.Library, tile);
        foreach ((string path, int density) in ((string, int)[])[("tiles/set/extracted.png", 1), ("tiles/set/edited.png", larger)])
        {
            (Texture2D page, Rect2 region) = atlas.Get(path);
            Expect.Equal(new Vector2(tile, tile), region.Size);
            Expect.Equal((Vector2I)page.GetSize() * density, ((CanvasTexture)page).DiffuseTexture.GetImage().GetSize());
        }
    }

    /// <summary>A picture whose file is the size its name gives is drawn at that size, as extracted.</summary>
    [Check]
    public void APictureAsExtractedIsDrawnAtItsOwnSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/extracted.png", Picture(Width, Height, Colors.Red));
        Expect.Equal(new Vector2(Width, Height), assets.Library.LoadTexture("pictures/extracted.png").GetSize());
        Expect.Equal(new Vector2I(Width, Height), assets.Library.LoadPicture("pictures/extracted.png").GetImage().GetSize());
    }
}
