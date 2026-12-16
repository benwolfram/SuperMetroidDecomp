using Engine.Content;
using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>
/// A picture a mod's list of pictures' names draws from parts of the tree's own pictures (<c>"parts"</c>, read by
/// <see cref="PictureNames.PartsOf"/>), each a picture stored in a file, laid where the list says and turned as it
/// says, read through the library as any picture is.
/// </summary>
public sealed class PicturePartsChecks
{
    /// <summary>One of the plasma beam's characters, in the spazer's colours, as the extractor writes it.</summary>
    private const string Character = "samus/shots/characters/plasma/spazer/0.png";

    /// <summary>
    /// A picture 20 by 9 drawn from the character as it is at its corner and again flipped left for right 12 across and
    /// one down shows each where it lies, and nothing between them.
    /// </summary>
    [Check]
    public void APictureIsDrawnFromItsPartsEachLaidAndTurnedAsTheListSays()
    {
        string folder = Layer("""
            {"pictures": {"mod/whole.png": {"size": [20, 9], "parts": [
                {"picture": "PART", "x": 0, "y": 0},
                {"picture": "PART", "x": 12, "y": 1, "turn": 1}]}}}
            """.Replace("PART", Character, StringComparison.Ordinal));
        ContentLibrary content = ContentLibrary.ForProject();
        try
        {
            content.LayOver([folder]);
            Image part = content.ReadPicture(Character);
            Image whole = content.ReadPicture("mod/whole.png");
            Expect.Equal(new Vector2I(20, 9), whole.GetSize(), "the picture's size");
            Expect.True(Enumerable.Range(0, 64).Any(at => part.GetPixel(at % 8, at / 8).A > 0), "the character shows");
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Expect.Equal(part.GetPixel(x, y), whole.GetPixel(x, y), $"the first part's pixel ({x}, {y})");
                    Expect.Equal(part.GetPixel(7 - x, y), whole.GetPixel(12 + x, 1 + y), $"turned ({x}, {y})");
                }
            }

            Expect.Equal(0f, whole.GetPixel(10, 4).A, "between the parts the picture is clear");
            Expect.True(content.Has("mod/whole.png"), "the library has the picture by its name");
        }
        finally
        {
            content.LayOver([]);
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>
    /// A part must be a picture stored in a file of the tree or a mod: one naming no picture is refused as the list is
    /// laid.
    /// </summary>
    [Check]
    public void APartNamingNoStoredPictureIsRefused() =>
        Refused("""{"picture": "mod/missing.png", "x": 0, "y": 0}""", "mod/missing.png");

    /// <summary>A piece of a picture that reaches past its edge is refused as the list is laid, the picture named.</summary>
    [Check]
    public void APieceReachingPastItsPictureIsRefused() =>
        Refused("""{"picture": "PART", "from": [4, 0, 8, 8], "x": 0, "y": 0}""".Replace("PART", Character, StringComparison.Ordinal), Character);

    /// <summary>
    /// A part given as a piece of its picture shows that piece alone, turned as the list says: the lower right quarter of
    /// the character, as it is and flipped left for right.
    /// </summary>
    [Check]
    public void APartMayBeAPieceOfItsPicture()
    {
        string folder = Layer("""
            {"pictures": {"mod/whole.png": {"size": [8, 4], "parts": [
                {"picture": "PART", "from": [4, 4, 4, 4], "x": 0, "y": 0},
                {"picture": "PART", "from": [4, 4, 4, 4], "x": 4, "y": 0, "turn": 1}]}}}
            """.Replace("PART", Character, StringComparison.Ordinal));
        ContentLibrary content = ContentLibrary.ForProject();
        try
        {
            content.LayOver([folder]);
            Image part = content.ReadPicture(Character), whole = content.ReadPicture("mod/whole.png");
            Expect.True(Enumerable.Range(0, 16).Any(at => part.GetPixel(4 + at % 4, 4 + at / 4).A > 0), "the piece shows");
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    Expect.Equal(part.GetPixel(4 + x, 4 + y), whole.GetPixel(x, y), $"the piece's pixel ({x}, {y})");
                    Expect.Equal(part.GetPixel(7 - x, 4 + y), whole.GetPixel(4 + x, y), $"the piece turned ({x}, {y})");
                }
            }
        }
        finally
        {
            content.LayOver([]);
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>
    /// Where a mod has redrawn the character twice as large (#4812), a picture drawn from a piece of it is as large as the
    /// redrawn piece, and shown at its own size in the game's pixels.
    /// </summary>
    [Check]
    public void APictureDrawnFromARedrawnOneIsAsLargeAsItIsRedrawn()
    {
        string folder = Layer("""
            {"pictures": {"mod/whole.png": {"size": [4, 4], "parts": [{"picture": "PART", "from": [4, 4, 4, 4], "x": 0, "y": 0}]}}}
            """.Replace("PART", Character, StringComparison.Ordinal));
        ContentLibrary content = ContentLibrary.ForProject();
        try
        {
            Image redrawn = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
            for (int at = 0; at < 256; at++)
                redrawn.SetPixel(at % 16, at / 16, Color.Color8((byte)(at % 16 * 16), (byte)(at / 16 * 16), 0));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(folder, Character))!);
            Expect.Equal(Error.Ok, redrawn.SavePng(Path.Combine(folder, Character)));
            content.LayOver([folder]);
            Texture2D texture = content.LoadTexture("mod/whole.png");
            Texture2D own = texture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : texture;
            Image whole = own.GetImage();
            Expect.Equal((new Vector2(4, 4), new Vector2I(8, 8)), (own.GetSize(), whole.GetSize()), "its size in the game, and its pixels");
            Expect.Equal(redrawn.GetPixel(13, 9), whole.GetPixel(5, 1), "a pixel of the redrawn piece");
        }
        finally
        {
            content.LayOver([]);
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A picture drawn from <paramref name="part"/> is refused as the list is laid, <paramref name="named"/> in what is said of it.</summary>
    private static void Refused(string part, string named)
    {
        string folder = Layer("""
            {"pictures": {"mod/whole.png": {"size": [8, 8], "parts": [THE_PART]}}}
            """.Replace("THE_PART", part, StringComparison.Ordinal));
        ContentLibrary content = ContentLibrary.ForProject();
        try
        {
            try
            {
                content.LayOver([folder]);
                throw new CheckFailedException($"A part that cannot be drawn was laid: {part}");
            }
            catch (ContentException refused)
            {
                Expect.True(refused.Message.Contains(named, StringComparison.Ordinal), refused.Message);
            }
        }
        finally
        {
            content.LayOver([]);
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>
    /// Of two lists laid, the higher says whether a name is stored in a file or drawn from parts: a higher list's id
    /// for a name a lower one draws from parts shows the file, and a higher list's parts for a name a lower one gives
    /// an id are drawn, each whole, not drawn from the other's.
    /// </summary>
    [Check]
    public void TheHigherListSaysWhetherAPictureIsStoredOrDrawn()
    {
        var tree = new Rebirth.Values.PictureNamesData();
        tree.Deserialize(File.ReadAllText(Path.Combine(ContentLibrary.ProjectFolder, PictureNames.File)));
        string id = tree.Pictures[Other].Id ?? throw new CheckFailedException("The other character has no id.");
        string stored = """
            {"pictures": {"mod/whole.png": {"id": "ID", "turn": 0, "size": [8, 8]}}}
            """.Replace("ID", id, StringComparison.Ordinal);
        string drawn = """
            {"pictures": {"mod/whole.png": {"size": [8, 8], "parts": [{"picture": "PART", "x": 0, "y": 0}]}}}
            """.Replace("PART", Character, StringComparison.Ordinal);
        string storedFolder = Layer(stored), drawnFolder = Layer(drawn);
        ContentLibrary content = ContentLibrary.ForProject();
        try
        {
            content.LayOver([storedFolder, drawnFolder]);
            Image whole = content.ReadPicture("mod/whole.png");
            Expect.True(SamePixels(content.ReadPicture(Other), whole), "the id over parts");
            content.LayOver([drawnFolder, storedFolder]);
            whole = content.ReadPicture("mod/whole.png");
            Expect.True(SamePixels(content.ReadPicture(Character), whole), "parts over the id");
            Expect.False(SamePixels(content.ReadPicture(Character), content.ReadPicture(Other)), "the two differ");
        }
        finally
        {
            content.LayOver([]);
            Directory.Delete(storedFolder, recursive: true);
            Directory.Delete(drawnFolder, recursive: true);
        }
    }

    /// <summary>Another of the plasma beam's characters, in the spazer's colours, stored in a file.</summary>
    private const string Other = "samus/shots/characters/plasma/spazer/1.png";

    /// <summary>Whether two pictures are as large and alike pixel for pixel.</summary>
    private static bool SamePixels(Image one, Image other)
    {
        one.Convert(Image.Format.Rgba8);
        other.Convert(Image.Format.Rgba8);
        return one.GetSize() == other.GetSize() && one.GetData().AsSpan().SequenceEqual(other.GetData());
    }

    /// <summary>A folder to lay over the tree, holding <paramref name="pictures"/> as its pictures' names.</summary>
    private static string Layer(string pictures)
    {
        string folder = Path.Combine(Path.GetTempPath(), "game-checks", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, PictureNames.File), pictures);
        return folder;
    }
}
