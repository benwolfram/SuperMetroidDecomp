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
    /// A bent picture's limb is cut out and drawn turned about its joint, pixel for pixel; its surface turns with it,
    /// its slopes turned too; behind, it shows only where the rest is clear; and a limb from another picture is drawn
    /// mirrored about that picture's joint.
    /// </summary>
    [Check]
    public void ABentPictureTurnsItsLimbWithItsSurfaceBehindOrFromAnotherPicture()
    {
        static Image Blank(Color fill)
        {
            Image image = Image.CreateEmpty(9, 9, false, Image.Format.Rgba8);
            image.Fill(fill);
            return image;
        }

        Color red = new(1, 0, 0), blue = new(0, 0, 1), green = new(0, 1, 0);
        Image colours = Blank(Colors.Transparent);
        colours.SetPixel(6, 4, red);
        Image surface = Blank(new Color(0.5f, 0.5f, 1));
        surface.SetPixel(6, 4, new Color(1, 0.5f, 1));
        var picture = new CanvasTexture { DiffuseTexture = ImageTexture.CreateFromImage(colours), NormalTexture = ImageTexture.CreateFromImage(surface) };
        var drawn = new Rect2(0, 0, 9, 9);
        var joint = new Vector2(4, 4);
        Vector2[] limb = [new(1, -1), new(4, -1), new(4, 2), new(1, 2)];

        // A quarter turn clockwise takes the pixel two right of the joint to two below it.
        var turned = (CanvasTexture)ActorVisual.Bent(picture, new PictureBend(joint, limb, Mathf.Tau / 4), Transform2D.Identity, drawn, null);
        Image shown = turned.DiffuseTexture!.GetImage();
        Expect.Equal(0f, shown.GetPixel(6, 4).A, "the limb is cut out of where it was");
        Expect.Equal(red, shown.GetPixel(3, 6), "and drawn turned about its joint");
        Color slope = turned.NormalTexture!.GetImage().GetPixel(3, 6);
        Expect.True(MathF.Abs(slope.R - 0.5f) < 0.01f && slope.G < 0.01f, $"its surface turns with it, a slope to the right now one downward, green being up: {slope}");

        // Behind the rest of the picture, it shows only where that is clear.
        colours.SetPixel(3, 6, blue);
        var body = new CanvasTexture { DiffuseTexture = ImageTexture.CreateFromImage(colours), NormalTexture = ImageTexture.CreateFromImage(surface) };
        Image front = ((CanvasTexture)ActorVisual.Bent(body, new PictureBend(joint, limb, Mathf.Tau / 4), Transform2D.Identity, drawn, null)).DiffuseTexture!.GetImage();
        Image behind = ((CanvasTexture)ActorVisual.Bent(body, new PictureBend(joint, limb, Mathf.Tau / 4, Behind: true), Transform2D.Identity, drawn, null)).DiffuseTexture!.GetImage();
        Expect.Equal(red, front.GetPixel(3, 6), "in front, the limb covers the rest");
        Expect.Equal(blue, behind.GetPixel(3, 6), "behind, the rest covers it");

        // Another picture's limb, two left of its joint, mirrored: drawn two right of this one's.
        Image others = Blank(Colors.Transparent);
        others.SetPixel(1, 4, green);
        var other = new CanvasTexture { DiffuseTexture = ImageTexture.CreateFromImage(others), NormalTexture = ImageTexture.CreateFromImage(Blank(new Color(0.5f, 0.5f, 1))) };
        var from = new PictureLimb("other", joint, [new(0, 3), new(3, 3), new(3, 6), new(0, 6)], Mirrored: true);
        Image mirrored = ((CanvasTexture)ActorVisual.Bent(picture, new PictureBend(joint, limb, 0, from), Transform2D.Identity, drawn, other)).DiffuseTexture!.GetImage();
        Expect.Equal(green, mirrored.GetPixel(6, 4), "another picture's limb is drawn in place of the one cut out, mirrored about its joint");

        // A leaning limb: each row slid across whole pixels, a pixel three above the joint by three at an eighth turn.
        Image tall = Blank(Colors.Transparent);
        tall.SetPixel(4, 1, red);
        tall.SetPixel(4, 3, blue);
        Vector2[] above = [new(-1, -4), new(1, -4), new(1, 0), new(-1, 0)];
        Image leant = ((ImageTexture)ActorVisual.Bent(ImageTexture.CreateFromImage(tall), new PictureBend(new Vector2(4.5f, 4.5f), above, Mathf.Tau / 8, Leans: true), Transform2D.Identity, drawn, null)).GetImage();
        Expect.Equal(red, leant.GetPixel(7, 1), "a leaning limb's row slides across as far as the turn takes it");
        Expect.Equal(blue, leant.GetPixel(5, 3), "a row nearer the joint less, on its own row still");

        // Turned, a limb is drawn from its picture made finer with its edges kept: where two pixels meet at a corner
        // and the pixels across from them differ, the corner between them is filled, so a diagonal edge stays a line.
        Image step = Blank(Colors.Transparent);
        step.SetPixel(5, 4, red);
        step.SetPixel(4, 5, red);
        int[] fine = ActorVisual.Finer(ImageTexture.CreateFromImage(step), step);
        int fineWidth = 9 * ActorVisual.FinerBy;
        Color At(float x, float y) => fine[((int)(y * ActorVisual.FinerBy) * fineWidth) + (int)(x * ActorVisual.FinerBy)] is int pixel ? step.GetPixel(pixel % 9, pixel / 9) : default;
        Expect.Equal(red, At(4.8f, 4.8f), "the corner between a diagonal step's two pixels is filled");
        Expect.Equal(0f, At(4.2f, 4.2f).A, "and the far corner, outside the line, is not");
        Expect.Equal(red, At(5.5f, 4.5f), "each pixel stays its own colour");
        step.SetPixel(5, 4, blue);
        fine = ActorVisual.Finer(ImageTexture.CreateFromImage(step), step);
        Expect.Equal(0f, At(5.2f, 5.2f).A, "where the two pixels differ, no corner is filled between them");
    }

    /// <summary>A plain 9 by 9 picture of <paramref name="fill"/>, as a texture.</summary>
    private static ImageTexture Plain(Color fill)
    {
        Image image = Image.CreateEmpty(9, 9, false, Image.Format.Rgba8);
        image.Fill(fill);
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>
    /// A turned limb's pixel that takes a neighbour's colour where its picture is made finer, at the corner of a diagonal
    /// step, takes that neighbour's surface too, so light falls on it as on the pixel it shows.
    /// </summary>
    [Check]
    public void ATurnedLimbsPixelTakesItsSurfaceFromThePixelWhoseColourItTakes()
    {
        Color red = new(1, 0, 0), sloped = new(1, 0.5f, 1);
        Image colours = Plain(Colors.Transparent).GetImage(), surface = Plain(new Color(0.5f, 0.5f, 1)).GetImage();
        foreach (Vector2I at in new[] { new Vector2I(5, 4), new Vector2I(4, 5) })
        {
            colours.SetPixelv(at, red);
            surface.SetPixelv(at, sloped);
        }

        var limbs = new CanvasTexture { DiffuseTexture = ImageTexture.CreateFromImage(colours), NormalTexture = ImageTexture.CreateFromImage(surface) };
        var picture = new CanvasTexture { DiffuseTexture = Plain(Colors.Transparent), NormalTexture = Plain(new Color(0.5f, 0.5f, 1)) };
        Vector2[] whole = [new(-4, -4), new(5, -4), new(5, 5), new(-4, 5)];

        // Its pixel (4, 4) is drawn from (4.8, 4.8) of the other picture: the corner of the step, filled.
        var from = new PictureLimb("limbs", new Vector2(4.3f, 4.3f), [new(0, 0), new(9, 0), new(9, 9), new(0, 9)], Mirrored: false);
        var bent = (CanvasTexture)ActorVisual.Bent(picture, new PictureBend(new Vector2(4, 4), whole, 0, from), Transform2D.Identity, new Rect2(0, 0, 9, 9), limbs);
        Expect.Equal(red, bent.DiffuseTexture!.GetImage().GetPixel(4, 4), "the corner of the step takes its pixels' colour");
        Color slope = bent.NormalTexture!.GetImage().GetPixel(4, 4);
        Expect.True(slope.R > 0.9f, $"and their surface, sloping to the right, not the clear pixel's under it: {slope}");
    }

    /// <summary>
    /// A picture bent before the picture its limb is borrowed from is there is drawn with its own limb for now, and with
    /// the borrowed one once it is there: what it drew in the meantime is not kept.
    /// </summary>
    [Check]
    public void ABentPictureDrawnBeforeItsBorrowedLimbIsThereDrawsItOnceItIs()
    {
        Image others = Plain(Colors.Transparent).GetImage();
        others.SetPixel(4, 4, new Color(0, 1, 0));
        var picture = new CanvasTexture { DiffuseTexture = Plain(Colors.Transparent) };
        var other = new CanvasTexture { DiffuseTexture = ImageTexture.CreateFromImage(others) };
        var bend = new PictureBend(new Vector2(4, 4), [new(-4, -4), new(5, -4), new(5, 5), new(-4, 5)], 0,
            new PictureLimb("other", new Vector2(4, 4), [new(0, 0), new(9, 0), new(9, 9), new(0, 9)], Mirrored: false));
        var drawn = new Rect2(0, 0, 9, 9);
        Expect.Equal(0f, ((CanvasTexture)ActorVisual.Bent(picture, bend, Transform2D.Identity, drawn, null)).DiffuseTexture!.GetImage().GetPixel(4, 4).A,
            "without the other picture, its own limb, clear, is drawn");
        Expect.Equal(new Color(0, 1, 0), ((CanvasTexture)ActorVisual.Bent(picture, bend, Transform2D.Identity, drawn, other)).DiffuseTexture!.GetImage().GetPixel(4, 4),
            "with it, the borrowed limb is drawn");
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
