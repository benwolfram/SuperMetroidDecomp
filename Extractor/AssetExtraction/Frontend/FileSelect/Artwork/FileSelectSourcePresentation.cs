using SuperMetroid.Core.Frontend;
using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.AssetExtraction.Frontend.Map;
using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Saves;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>
/// File select as the extractor reads it (#1463, #1638): the layout the game is given (<see cref="Presentation"/>), and
/// the pages, fields and the border, cursor and helmet compositions the file-select sheets are composed from, which the
/// game never receives (#1616).
/// </summary>
public sealed partial class FileSelectSourcePresentation
{
    /// <summary>Each bordered heading's sprite.</summary>
    internal readonly Dictionary<FileSelectBorder, SpriteComposition> borderSprites;

    /// <summary>The missile cursor's sprite by animation frame.</summary>
    internal readonly Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites;

    /// <summary>The selected slot's helmet sprite by animation frame.</summary>
    internal readonly Dictionary<FileSelectHelmetFrame, SpriteComposition> helmetSprites;

    /// <summary>Stores the layout, the pages and field pictures and the sprite compositions.</summary>
    internal FileSelectSourcePresentation(FileSelectPresentation presentation, int objectPalette, Dictionary<FileSelectPage, BackgroundTile[]> pages,
        BackgroundTile[] background, Dictionary<FileSelectPatch, FileSelectCompiledPatch> patches, BackgroundTile[] digits,
        IReadOnlyDictionary<SaveSlot, BackgroundTile> slotLetters, Dictionary<FileSelectBorder, SpriteComposition> borderSprites,
        Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites, Dictionary<FileSelectHelmetFrame, SpriteComposition> helmetSprites)
    {
        Presentation = presentation;
        ObjectPalette = objectPalette;
        this.pages = pages;
        this.background = background;
        this.patches = patches;
        this.digits = digits;
        this.slotLetters = slotLetters;
        this.borderSprites = borderSprites;
        this.cursorSprites = cursorSprites;
        this.helmetSprites = helmetSprites;
    }

    /// <summary>The slot fields, anchors and durations the game places its actors by.</summary>
    public FileSelectPresentation Presentation { get; }

    /// <summary>The OBJ palette the borders, cursor and helmets are composed in.</summary>
    internal int ObjectPalette { get; }

    /// <summary>The 32-by-32 tilemaps of the menu pages.</summary>
    internal readonly Dictionary<FileSelectPage, BackgroundTile[]> pages;
    /// <summary>The common backdrop tilemap.</summary>
    private readonly BackgroundTile[] background;
    /// <summary>Each slot-field patch.</summary>
    internal readonly Dictionary<FileSelectPatch, FileSelectCompiledPatch> patches;
    /// <summary>The digit glyphs, zero to nine.</summary>
    private readonly BackgroundTile[] digits;
    /// <summary>The slot-letter glyphs, one per save slot.</summary>
    private readonly IReadOnlyDictionary<SaveSlot, BackgroundTile> slotLetters;

    /// <summary>The tile of decimal digit <paramref name="digit"/>.</summary>
    internal BackgroundTile Digit(int digit) => (uint)digit < FileSelectPresentationDefinitions.DigitCount
        ? digits[digit]
        : throw new ArgumentOutOfRangeException(nameof(digit));

    /// <summary>The tile of save slot <paramref name="slot"/>'s letter.</summary>
    internal BackgroundTile SlotLetter(SaveSlot slot) => Ensure.Listed(slotLetters, slot);

    /// <summary>
    /// Every picture of file select the menus' sheet holds (#1467): the backdrop and each page, then each field picture
    /// the game places at a field's anchor.
    /// </summary>
    internal IEnumerable<ScreenPictureSubject> Subjects()
    {
        yield return ScreenPictureSubject.Page(FileSelectParts.BackgroundFrame, background, FileSelectPresentationFormat.PageColumns);
        foreach (FileSelectPage page in FileSelectPresentationFormat.Pages)
            yield return ScreenPictureSubject.Page(FileSelectParts.PageFrame(page), pages[page], FileSelectPresentationFormat.PageColumns);
        foreach (ScreenPictureSubject field in FieldSubjects())
            yield return field;
    }

    /// <summary>
    /// The field pictures, each placed at its anchor: each patch with its cells where they lie from the anchor, each digit,
    /// the energy tank filled and empty, and each slot letter.
    /// </summary>
    internal IEnumerable<ScreenPictureSubject> FieldSubjects()
    {
        Extent16<CharacterCells> cell = new(1, 1);
        foreach (FileSelectPatch name in FileSelectPresentationFormat.Patches)
        {
            FileSelectCompiledPatch patch = patches[name];
            FileSelectCompiledPatchCell[] cells = [.. Enumerable.Range(0, patch.Count).Select(patch.Cell)];
            int left = cells.Min(each => each.Offset.X), top = cells.Min(each => each.Offset.Y);
            int right = cells.Max(each => each.Offset.X), bottom = cells.Max(each => each.Offset.Y);
            var size = new Extent16<CharacterCells>(checked((ushort)(right - left + 1)), checked((ushort)(bottom - top + 1)));
            var tiles = new BackgroundTile?[size.X * size.Y];
            foreach (FileSelectCompiledPatchCell each in cells)
                tiles[(each.Offset.Y - top) * size.X + each.Offset.X - left] = each.Tile;
            yield return new ScreenPictureSubject(FileSelectParts.PatchFrame(name), new(checked((short)left), checked((short)top)), size, tiles);
        }
        for (int digit = 0; digit < FileSelectPresentationDefinitions.DigitCount; digit++)
            yield return ScreenPictureSubject.Block(FileSelectParts.DigitFrame(digit), default, cell, new[] { Digit(digit) });
        yield return ScreenPictureSubject.Block(FileSelectParts.TankFrame(filled: false), default, cell,
            new[] { FileSelectFieldTileDefinitions.EmptyTankTile });
        yield return ScreenPictureSubject.Block(FileSelectParts.TankFrame(filled: true), default, cell,
            new[] { FileSelectFieldTileDefinitions.FilledTankTile });
        foreach (SaveSlot slot in SaveSlots.All)
            yield return ScreenPictureSubject.Block(FileSelectParts.LetterFrame(slot), default, cell, new[] { SlotLetter(slot) });

        // The word HARD (#3038), in the lettering the slots' letters are in (the menus' tiles hold that lettering's
        // alphabet in order from A, the first slot's letter): VARIA marks a file on hard with MODE:H in it.
        foreach ((string frame, string text) in Words)
        {
            BackgroundTile a = SlotLetter(SaveSlot.A);
            BackgroundTile[] word = [.. text.Select(letter => a with { Tile = a.Tile + (letter - 'A') })];
            yield return ScreenPictureSubject.Block(frame, default, new Extent16<CharacterCells>(checked((ushort)word.Length), 1), word);
        }
    }

    /// <summary>The words the Godot game's file select shows in the menus' lettering: HARD, which marks a file on Hard.</summary>
    private static readonly (string Frame, string Text)[] Words = [(FileSelectParts.HardWordFrame, "HARD")];

    /// <summary>
    /// The name of every picture of file select the menus' sheet holds (#1467), in <see cref="Subjects"/> order: the names
    /// alone (#1638).
    /// </summary>
    internal static IEnumerable<string> SubjectNames()
    {
        yield return FileSelectParts.BackgroundFrame;
        foreach (FileSelectPage page in FileSelectPresentationFormat.Pages)
            yield return FileSelectParts.PageFrame(page);
        foreach (FileSelectPatch patch in FileSelectPresentationFormat.Patches)
            yield return FileSelectParts.PatchFrame(patch);
        for (int digit = 0; digit < FileSelectPresentationDefinitions.DigitCount; digit++)
            yield return FileSelectParts.DigitFrame(digit);
        yield return FileSelectParts.TankFrame(filled: false);
        yield return FileSelectParts.TankFrame(filled: true);
        foreach (SaveSlot slot in SaveSlots.All)
            yield return FileSelectParts.LetterFrame(slot);
        foreach ((string frame, _) in Words)
            yield return frame;
    }

}
