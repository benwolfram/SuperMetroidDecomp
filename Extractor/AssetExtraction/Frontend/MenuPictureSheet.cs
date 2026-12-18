using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>
/// The menus' picture sheet (#1467): each picture the shared menu screen shows, cut from the page the cartridge lays it out
/// on and pre-coloured under the file-select palette over the world foreground and map characters the menus load. The game
/// places each by its frame name; no menu keeps a tilemap.
/// </summary>
internal static partial class MenuPictureSheet
{
    /// <summary>Every picture the sheet holds, in sheet order.</summary>
    internal static IReadOnlyList<ScreenPictureSubject> Subjects(DecodedAreaMapPresentation maps)
    {
        Ensure.NotNull(maps);
        return [maps.GameOverSource.PageSubject(), .. maps.GameOptions.Subjects(), .. maps.FileSelect.Subjects()];
    }

    /// <summary>The characters the menus' pages name: the world foreground's, then the map's after them.</summary>
    internal static ScreenCharacters Characters(DecodedAreaMapPresentation maps)
    {
        Ensure.NotNull(maps);
        int mapBytes = MapScreenDefinitions.MapTileCount * RoomTileCanvas.CharacterBytes;
        return new ScreenCharacters(TileInkDepth.SixteenColours)
            .Place(MenuTileSetDefinitions.WorldForegroundFirstTile, maps.WorldCharacters.ForegroundCharacters())
            .Place(MenuTileSetDefinitions.MenuMapFirstTile, maps.Characters.Map.Characters[..mapBytes].ToArray());
    }

    /// <summary>
    /// The pictures that spell words (#4829): the pages, the rows of languages and the toggles. The sheet holds the pages
    /// without their words; the rows of languages and the toggles are nothing but words and are not held.
    /// </summary>
    internal static bool SpellsWords(ScreenPictureSubject subject) =>
        subject.Name.StartsWith("GameOver.Page", StringComparison.Ordinal) || subject.Name.StartsWith("Options.Page.", StringComparison.Ordinal)
        || subject.Name.StartsWith("FileSelect.Page.", StringComparison.Ordinal) || IsOnlyWords(subject);

    /// <summary>Whether <paramref name="subject"/> is nothing but words: a row of languages or a toggle.</summary>
    internal static bool IsOnlyWords(ScreenPictureSubject subject) =>
        subject.Name.StartsWith("Options.Language.", StringComparison.Ordinal) || subject.Name.StartsWith("Options.Toggle.", StringComparison.Ordinal);

    /// <summary>
    /// The pictures the sheet holds, in sheet order: each picture, a page without its words, and a picture of each
    /// lettering the words are spelt in, in each set of colours they are spelt in (<see cref="MenuLettering"/>).
    /// </summary>
    internal static IReadOnlyList<ScreenPictureSubject> Composed(DecodedAreaMapPresentation maps)
    {
        IReadOnlyList<ScreenPictureSubject> subjects = Subjects(maps);
        ScreenCharacters characters = Characters(maps);
        var composed = new List<ScreenPictureSubject>();
        var letterings = new SortedSet<(MenuLettering.Letters Letters, int Variant)>();
        var tiny = new SortedSet<(string Word, int Variant)>();
        foreach (ScreenPictureSubject subject in subjects)
        {
            if (!SpellsWords(subject))
            {
                composed.Add(subject);
                continue;
            }

            foreach (MenuLettering.Words words in MenuLettering.Read(subject).Words)
            {
                if (words.Letters == MenuLettering.Letters.Tiny)
                    tiny.Add((words.Text, words.ColourVariant));
                else
                    letterings.Add((words.Letters, words.ColourVariant));
            }

            // A page that shows nothing but its words is not held: the game writes its words alone (#4829).
            if (!IsOnlyWords(subject) && MenuLettering.WithoutWords(subject) is var page && ScreenPictureSheetComposer.ShowsAnything(page, characters))
                composed.Add(page);
        }

        // The file select's fields write ENERGY in the tiny letters, and their figures, letters and stops in the small.
        tiny.Add(("ENERGY", 0));
        letterings.Add((MenuLettering.Letters.Small, 0));
        composed.AddRange(letterings.Select(lettering => MenuLettering.Picture(lettering.Letters, lettering.Variant)));
        composed.AddRange(tiny.Select(word => MenuLettering.TinyPicture(word.Word, word.Variant)));
        return composed;
    }

    /// <summary>Whether the sheet holds a picture of <paramref name="frame"/>: a page that shows something besides its words, or a picture of no words.</summary>
    internal static bool Holds(DecodedAreaMapPresentation maps, string frame) =>
        Composed(maps).Any(subject => string.Equals(subject.Name, frame, StringComparison.Ordinal));

    /// <summary>Composes the sheet.</summary>
    /// <exception cref="InvalidDataException">Two pictures share a name.</exception>
    internal static ComposedSpriteSheet Compose(DecodedAreaMapPresentation maps)
    {
        IReadOnlyList<ScreenPictureSubject> subjects = Composed(maps);
        if (subjects.Select(subject => subject.Name).Distinct(StringComparer.Ordinal).Count() != subjects.Count)
            throw new InvalidDataException("The menus' sheet's pictures do not each have a name of their own.");
        return ScreenPictureSheetComposer.Compose(subjects, Characters(maps), maps.Palettes.FileSelect);
    }
}
