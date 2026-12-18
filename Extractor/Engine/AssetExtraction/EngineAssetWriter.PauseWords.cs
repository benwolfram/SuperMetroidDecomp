using Rebirth.Values;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pause screen's words (#4829): the areas' names over its frame, its buttons' names, the equipment page's headings
/// and names of equipment and the reserves' mode, which the cartridge draws as pictures, cut from them into letterings of
/// their own (<see cref="CutWords"/>); and the reserves' figures, a cell each, as a lettering of the ten.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The words on each of the bar's buttons, lit.</summary>
    private static readonly IReadOnlyDictionary<PauseButtonLabel, string> ButtonWords = new Dictionary<PauseButtonLabel, string>
    {
        [PauseButtonLabel.Map] = "MAP",
        [PauseButtonLabel.Samus] = "SAMUS",
        [PauseButtonLabel.Exit] = "EXIT",
    };

    /// <summary>The name of each piece of equipment the equipment page lists, as the cartridge spells it.</summary>
    private static readonly IReadOnlyDictionary<PauseEquipmentLabelId, string> LabelWords = new Dictionary<PauseEquipmentLabelId, string>
    {
        [PauseEquipmentLabelId.Charge] = "CHARGE",
        [PauseEquipmentLabelId.Ice] = "ICE",
        [PauseEquipmentLabelId.Wave] = "WAVE",
        [PauseEquipmentLabelId.Spazer] = "SPAZER",
        [PauseEquipmentLabelId.Plasma] = "PLASMA",
        [PauseEquipmentLabelId.Varia] = "VARIA SUIT",
        [PauseEquipmentLabelId.Gravity] = "GRAVITY SUIT",
        [PauseEquipmentLabelId.MorphBall] = "MORPHING BALL",
        [PauseEquipmentLabelId.Bombs] = "BOMB",
        [PauseEquipmentLabelId.SpringBall] = "SPRING BALL",
        [PauseEquipmentLabelId.ScrewAttack] = "SCREW ATTACK",
        [PauseEquipmentLabelId.HiJump] = "HI-JUMP BOOTS",
        [PauseEquipmentLabelId.SpaceJump] = "SPACE JUMP",
        [PauseEquipmentLabelId.SpeedBooster] = "SPEED BOOSTER",
        [PauseEquipmentLabelId.Hyper] = "HYPER",
    };

    /// <summary>
    /// The equipment page's headings: the characters each is drawn with, in order along its row, and its words. The
    /// page's title, SAMUS, is a slanted wordmark whose letters run into one another, which no lettering can be cut from:
    /// it stays a picture, as the game's logos do.
    /// </summary>
    private static readonly (int[] Tiles, string Text, string Name)[] HeadingWords =
    [
        ([0x0F6, 0x0F7, 0x0F8], "SUIT", "pause_heading_suit"),
        ([0x107, 0x108, 0x109, 0x10A], "SUPPLY", "pause_heading_supply"),
        ([0x1B0, 0x1B1, 0x1B2], "MISC.", "pause_heading_misc"),
        ([0x0F9, 0x0FA, 0x0FB], "BEAM", "pause_heading_beam"),
        ([0x0A0, 0x0A1, 0x0A2], "BOOTS", "pause_heading_boots"),
    ];

    /// <summary>The first character of the alphabet the frame spells the areas' names in, a letter a character.</summary>
    private const int AreaNameFirstLetter = 0x030;

    private Dictionary<string, ScreenPictureSubject>? _pauseSubjects;

    /// <summary>The pause screen's picture <paramref name="frame"/> as the cartridge lays it out.</summary>
    private ScreenPictureSubject PauseSubject(string frame)
    {
        _pauseSubjects ??= PausePictureSheet.Subjects(_cartridge.Maps).ToDictionary(subject => subject.Name, StringComparer.Ordinal);
        return _pauseSubjects.TryGetValue(frame, out ScreenPictureSubject? subject) ? subject
            : throw new InvalidDataException($"The pause screen has no picture {frame}.");
    }

    /// <summary>The name of <paramref name="area"/> the frame spells over its backdrop: its letters' cells, and the words they spell.</summary>
    /// <exception cref="InvalidDataException">The backdrop spells no name.</exception>
    private WordArt AreaNameOf(AreaId area)
    {
        string frame = PauseFramePictures.BackdropFrame(area);
        ScreenPictureSubject subject = PauseSubject(frame);
        int width = subject.Size.X;
        for (int row = 0; row < subject.Size.Y; row++)
        {
            bool IsLetter(int column) => subject.Tiles[row * width + column] is { } tile
                && tile.Tile >= AreaNameFirstLetter && tile.Tile < AreaNameFirstLetter + 26;
            int[] letters = [.. Enumerable.Range(0, width).Where(IsLetter)];
            if (letters.Length == 0)
                continue;
            int first = letters[0], last = letters[^1];
            string text = new([.. Enumerable.Range(first, last - first + 1)
                .Select(column => IsLetter(column) ? (char)('A' + subject.Tiles[row * width + column]!.Value.Tile - AreaNameFirstLetter) : ' ')]);
            return new WordArt(first, row, last - first + 1, 1, text, LetterInk.AllButDarkest, $"pause_area_{Named(area)}", "pause_area", Cells: true);
        }

        throw new InvalidDataException($"The pause screen's backdrop {frame} spells no area's name.");
    }

    /// <summary>
    /// The words of <paramref name="subject"/>, a page that spells them in the alphabet of a letter a cell the areas'
    /// names are in: each run of letters along a row, a cell between two of them a space; named from
    /// <paramref name="prefix"/> and the words. Words after a picture in the cell before them, as a legend's after its
    /// button, begin where they begin in every language (<see cref="WordArt.FromLeft"/>).
    /// </summary>
    private static IEnumerable<WordArt> CellWordsOf(ScreenPictureSubject subject, string prefix, string family)
    {
        int width = subject.Size.X;
        for (int row = 0; row < subject.Size.Y; row++)
        {
            bool IsLetter(int column) => column >= 0 && column < width && subject.Tiles[row * width + column] is { } tile
                && tile.Tile >= AreaNameFirstLetter && tile.Tile < AreaNameFirstLetter + 26;
            int column = 0;
            while (column < width)
            {
                if (!IsLetter(column))
                {
                    column++;
                    continue;
                }

                int first = column;
                while (IsLetter(column) || (IsLetter(column + 1) && IsLetter(column - 1)))
                    column++;
                string text = new([.. Enumerable.Range(first, column - first)
                    .Select(at => IsLetter(at) ? (char)('A' + subject.Tiles[row * width + at]!.Value.Tile - AreaNameFirstLetter) : ' ')]);
                bool afterPicture = first > 0 && subject.Tiles[row * width + first - 1] is not null;
                yield return new WordArt(first, row, column - first, 1, text, LetterInk.AllButDarkest, $"{prefix}_{Slug(text)}", family, Cells: true, FromLeft: afterPicture);
            }
        }
    }

    /// <summary>The words <paramref name="text"/> filling the whole of the picture <paramref name="frame"/>.</summary>
    private WordArt WholeWord(SpriteSheetId sheet, string frame, string text, LetterInk ink, string name, string family)
    {
        (int width, int height, _, _) = _sheets.SpriteSize(sheet, frame);
        return new WordArt(0, 0, (width + Cell - 1) / Cell, (height + Cell - 1) / Cell, text, ink, name, family);
    }

    /// <summary>The name of the equipment <paramref name="label"/> on its label, after its bullet, on <paramref name="row"/>.</summary>
    private WordArt LabelWord(PauseEquipmentLabelId label, int row)
    {
        ScreenPictureSubject subject = PauseSubject(label == PauseEquipmentLabelId.Hyper
            ? PauseEquipmentPictures.HyperBeamsFrame
            : PauseEquipmentPictures.LabelFrame(label, PauseEquipmentLabelState.Enabled));
        return new WordArt(1, row, subject.Size.X - 1, 1, LabelWords[label], LetterInk.Darkest, $"pause_{Slug(LabelWords[label])}", "pause_label", FromLeft: true);
    }

    /// <summary>The reserves' mode line, MODE and the mode in brackets: white and grey letters on black.</summary>
    private WordArt ModeWord(string text) =>
        new(0, 0, 7, 1, text, LetterInk.AllButDarkest, $"pause_reserve_{Slug(text[(text.IndexOf('[', StringComparison.Ordinal) + 1)..])}", "pause_mode");

    /// <summary>The equipment page's headings, each where the base's characters spell it.</summary>
    private IEnumerable<WordArt> BaseHeadings
    {
        get
        {
            ScreenPictureSubject subject = PauseSubject(PauseEquipmentPictures.BaseFrame);
            int width = subject.Size.X;
            foreach ((int[] tiles, string text, string name) in HeadingWords)
            {
                int at = Enumerable.Range(0, subject.Tiles.Length - tiles.Length + 1).Where(cell => cell % width + tiles.Length <= width)
                    .Where(cell => tiles.Select((tile, index) => subject.Tiles[cell + index] is { } shown && shown.Tile == tile).All(spells => spells))
                    .DefaultIfEmpty(-1).First();
                if (at < 0)
                    throw new InvalidDataException($"The equipment page's base does not spell its heading {text}.");
                yield return new WordArt(at % width, at / width, tiles.Length, 1, text, LetterInk.AllButDarkest, name, "pause_heading");
            }
        }
    }

    /// <summary>
    /// A lettering of a cell a character: <paramref name="characters"/>, each the picture <paramref name="frames"/> names in
    /// the same place, side by side; written to <paramref name="name"/>, and its data file given back.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture is not a cell.</exception>
    /// <param name="advance">How far one character lies from the next, when not a cell.</param>
    /// <param name="shades">The shades the pictures are drawn in.</param>
    /// <remarks>A character the pictures give more than once is written once, in the drawing they show most often.</remarks>
    private string CellLettering(SpriteSheetId sheet, IReadOnlyList<string> frames, string given, string name, int? advance = null, params string[] shades)
    {
        int tall = _sheets.SpriteSize(sheet, frames[0]).Height;
        var lettering = new LetteringCells(name, tall, advance);
        for (int index = 0; index < frames.Count; index++)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frames[index], shades);
            if (width != Cell || height != tall)
                throw new InvalidDataException($"The picture {frames[index]} of a lettering is {width} by {height}, not a cell wide and {tall} high.");
            lettering.Add(given[index], pixels, frames[index]);
        }

        return lettering.Write(_tree);
    }
}
