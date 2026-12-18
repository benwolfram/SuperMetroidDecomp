using System.Text;
using Rebirth.Values;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The messages the stations and the save give (#4829): the cartridge's boxes, without the words the cartridge spells
/// in them, and those words given as the game's own, each line where the cartridge laid it and in the ink it gave it,
/// in a lettering of the cartridge's letters in that ink. The words are read from the box's tiles: a tile that is one
/// of the lettering's characters is that character.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The words a question's answers are, by the name the game asks for them by.</summary>
    private static readonly IReadOnlyDictionary<string, string> AnswerWords =
        new Dictionary<string, string>(StringComparer.Ordinal) { ["YES"] = "message_yes", ["NO"] = "message_no" };

    /// <summary>
    /// Writes each form of every message the game does not write itself: its box without its words, and how its words
    /// lie on it. Every set of graphics draws them alike (which this checks), so one box serves them all.
    /// </summary>
    /// <exception cref="InvalidDataException">A message is not one the box's words can be read from, or the sets of graphics draw it otherwise.</exception>
    private Dictionary<string, NoticeData> WriteNotices(string family, IReadOnlyList<string> graphicsSets)
    {
        var letters = new Dictionary<int, (char Character, int Ink)>();
        foreach ((char character, int tile, int ink) in LetteringCharacters())
            letters[tile] = (character, ink);
        var letterings = new Dictionary<RgbaPixel, string>();
        string LetteringOf(RgbaPixel ink)
        {
            if (!letterings.TryGetValue(ink, out string? file))
                letterings[ink] = file = WriteLettering($"notice_{ink.R:x2}{ink.G:x2}{ink.B:x2}", ink);
            return file;
        }

        var notices = new Dictionary<string, NoticeData>(StringComparer.Ordinal);
        foreach (GameplayMessageId id in Enum.GetValues<GameplayMessageId>())
        {
            if (ItemMessageWords.ContainsKey(id))
                continue;
            GameplayMessageDefinition message = GameplayMessageBoxDefinitions.Message(id);
            if (message.PanelBinding is not null)
                throw new InvalidDataException($"The message {id} names a button and is no item message the game writes: the Godot game cannot show it.");
            SaveChoice?[] choices = message.Confirmation != GameplayMessageConfirmation.None ? [SaveChoice.Yes, SaveChoice.No] : [null];
            foreach (SaveChoice? choice in choices)
            {
                var form = new ShownMessage(id, null, choice);
                string name = MessageName(id) + choice switch { SaveChoice.Yes => "_yes", SaveChoice.No => "_no", _ => "" };
                (RgbaPixel[] pixels, int width, int height) = _sheets.PictureOf(family, "Messages." + graphicsSets[0], form.FrameName);
                foreach (string other in graphicsSets.Skip(1))
                {
                    if (!_sheets.PictureOf(family, "Messages." + other, form.FrameName).Pixels.AsSpan().SequenceEqual(pixels))
                        throw new InvalidDataException($"The message {form.FrameName} is drawn otherwise for {other} than for {graphicsSets[0]}: one box cannot serve both.");
                }

                BackgroundTile[] tiles = _cartridge.Maps.Messages.Tiles(form);
                int columns = width / Cell;
                if (width % Cell != 0 || tiles.Length % columns != 0 || tiles.Length / columns * Cell != height)
                    throw new InvalidDataException($"The message {form.FrameName} is {width} by {height} pixels and {tiles.Length} tiles: its tiles are not its picture's cells.");
                var box = (RgbaPixel[])pixels.Clone();
                var runs = new List<(StringBuilder Words, int Column, int Row, RgbaPixel Ink, int End)>();
                for (int row = 0; row < tiles.Length / columns; row++)
                {
                    for (int column = 0; column < columns; column++)
                    {
                        BackgroundTile tile = tiles[row * columns + column];
                        if (tile.FlipHorizontally || tile.FlipVertically || !letters.TryGetValue(tile.Tile, out (char Character, int Ink) letter))
                            continue;
                        RgbaPixel ink = Unletter(box, width, column, row, tile.Tile, letter.Ink, form.FrameName);
                        // A letter goes on the words before it in the same ink with at most one cell between: a space.
                        if (runs.Count > 0 && runs[^1] is var last && last.Row == row && last.Ink == ink && column - last.End <= 2)
                        {
                            last.Words.Append(' ', column - last.End - 1).Append(letter.Character);
                            runs[^1] = last with { End = column };
                        }
                        else
                            runs.Add((new StringBuilder().Append(letter.Character), column, row, ink, column));
                    }
                }

                var lines = runs.Where(run => choice is null || !AnswerWords.ContainsKey(run.Words.ToString())).ToList();
                var answers = runs.Where(run => choice is not null && AnswerWords.ContainsKey(run.Words.ToString())).ToList();
                if (lines.Count == 0 || lines.Select(line => line.Ink).Distinct().Count() != 1 || (choice is not null && answers.Count != AnswerWords.Count))
                    throw new InvalidDataException($"The message {form.FrameName} spells {runs.Count} runs of words, not lines in one ink and, for a question, each of its answers once.");
                string picture = $"messages/{name}.png";
                _tree.WritePicture(picture, width, height, box, PictureSource.Made($"the box of the message {form.FrameName}, its words taken out"));
                notices[name] = new NoticeData
                {
                    Picture = picture,
                    Words = Words(MessageName(id), string.Join('\n', lines.Select(line => line.Words.ToString()))),
                    Lettering = LetteringOf(lines[0].Ink),
                    Lines = [.. lines.Select(line => new PlaceData { X = line.Column * Cell, Y = line.Row * Cell })],
                    Answers = [.. answers.Select(answer => new PlacedWordsData
                    {
                        Words = Words(AnswerWords[answer.Words.ToString()], answer.Words.ToString()),
                        Lettering = LetteringOf(answer.Ink),
                        X = answer.Column * Cell,
                        Y = answer.Row * Cell,
                    })],
                };
            }
        }

        return notices;
    }

    /// <summary>
    /// Takes the letter the cartridge's character <paramref name="tile"/> draws out of the cell at
    /// <paramref name="column"/> and <paramref name="row"/>: its letter's pixels take the colour of the cell's others.
    /// Gives back the letter's ink.
    /// </summary>
    /// <exception cref="InvalidDataException">The cell does not show the character as a letter of one ink on one colour.</exception>
    private RgbaPixel Unletter(RgbaPixel[] picture, int width, int column, int row, int tile, int letterInk, string what)
    {
        int address = CartridgeTables.MapSourceDefinitions.Artwork.HudCharacters + tile * 16;
        var letter = new List<int>();
        var other = new List<int>();
        for (int y = 0; y < Cell; y++)
        {
            byte low = _cartridge.Cartridge.ReadCartridgeByte(address + y * 2), high = _cartridge.Cartridge.ReadCartridgeByte(address + y * 2 + 1);
            for (int x = 0; x < Cell; x++)
            {
                int bit = 7 - x;
                int inkOf = ((low >> bit) & 1) | (((high >> bit) & 1) << 1);
                (inkOf == letterInk ? letter : other).Add((row * Cell + y) * width + column * Cell + x);
            }
        }

        RgbaPixel[] inks = [.. letter.Select(index => picture[index]).Distinct()];
        RgbaPixel[] grounds = [.. other.Select(index => picture[index]).Distinct()];
        if (inks.Length != 1 || grounds.Length != 1)
            throw new InvalidDataException($"The letter at cell {column}, {row} of the message {what} is {inks.Length} colours on {grounds.Length}, not one on one.");
        foreach (int index in letter)
            picture[index] = grounds[0];
        return inks[0];
    }
}
