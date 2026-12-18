using Engine.Actors.Components;
using Engine.Shared;
using Engine.Tests.Content;
using Godot;

namespace Engine.Tests.Actors;

/// <summary>Checks of how a visual shows its pictures (#4439).</summary>
public sealed class ActorVisualChecks
{
    /// <summary>
    /// A picture shown again is the picture shown, where the step showing it puts it; shown from another library, it is
    /// that library's, and another picture is that picture.
    /// </summary>
    [Check]
    public void APictureShownAgainIsKeptAndMovedWhereItsStepPutsIt()
    {
        using var assets = new TempAssets()
            .WithBytes("pictures/a.png", Picture(new Color(1, 0, 0)))
            .WithBytes("pictures/b.png", Picture(new Color(0, 1, 0)));
        var visual = new ActorVisual { PictureOffset = new Vector2I(-2, -3) };
        try
        {
            visual.Bind(assets.Library);
            visual.Show("pictures/a.png");
            Texture2D? shown = visual.ShownPicture;
            Expect.True(shown is not null, "the picture shows nothing");

            visual.Show(new TimelineStep("pictures/a.png", 1, []) { Offset = (5, 7) });
            Expect.True(ReferenceEquals(shown, visual.ShownPicture), "the picture shown again is not the picture shown");
            Expect.Equal(new Vector2I(3, 4), visual.ShownOffset);

            visual.Show("pictures/a.png");
            Expect.Equal(new Vector2I(-2, -3), visual.ShownOffset);

            visual.Bind(new Engine.Content.ContentLibrary(assets.Folder));
            visual.Show("pictures/a.png");
            Expect.True(!ReferenceEquals(shown, visual.ShownPicture), "the picture bound to another library is the first library's");

            visual.Show("pictures/b.png");
            Expect.Equal(new Color(0, 1, 0), ((CanvasTexture)visual.ShownPicture!).DiffuseTexture!.GetImage().GetPixel(0, 0));
        }
        finally
        {
            visual.Free();
        }
    }

    /// <summary>
    /// A visual that keeps its pictures, as the player's do, finds a picture it no longer shows still loaded after the
    /// rooms change, where another visual's is let go of and read again (#4439).
    /// </summary>
    [Check]
    public void APictureKeptIsNotLetGoOfAsRoomsChangeAndOneNotKeptIs()
    {
        using var assets = new TempAssets()
            .WithBytes("pictures/a.png", Picture(new Color(1, 0, 0)))
            .WithBytes("pictures/b.png", Picture(new Color(0, 1, 0)));
        foreach (bool keeps in new[] { true, false })
        {
            var library = new Engine.Content.ContentLibrary(assets.Folder);
            var visual = new ActorVisual { KeepsPictures = keeps };
            try
            {
                visual.Bind(library);
                visual.Show("pictures/a.png");
                Texture2D first = visual.ShownPicture!;
                visual.Show("pictures/b.png");

                // Two changes of room: the picture was asked for before the first, and is drawn by nothing.
                library.LetGoOfUnusedPictures();
                library.LetGoOfUnusedPictures();
                visual.Show("pictures/a.png");
                Expect.Equal(keeps, ReferenceEquals(first, visual.ShownPicture));
            }
            finally
            {
                visual.Free();
            }
        }
    }

    /// <summary>A picture two pixels square, all of one colour, as a file's bytes.</summary>
    private static byte[] Picture(Color colour)
    {
        Image image = Image.CreateEmpty(2, 2, false, Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}
