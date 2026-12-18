using System.Collections.Frozen;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Saves;

namespace SuperMetroid.Core.Frontend.FileSelect;

/// <summary>
/// File select's rows on each page, from the top (#2359): the order the cursor moves through and the order of each page's
/// extracted cursor anchors; and the save slot each slot row selects.
/// </summary>
internal static partial class FileSelectItemRows
{
    /// <summary>The main page's rows while a save exists: the save slots in slot order, Copy, Clear and Exit.</summary>
    internal static MenuRowOrder<FileSelectItem> MainWithData { get; } = new(
        [FileSelectItem.SlotA, FileSelectItem.SlotB, FileSelectItem.SlotC, FileSelectItem.Copy, FileSelectItem.Clear, FileSelectItem.Exit]);

    /// <summary>The copy and clear pages' rows: the save slots and Exit.</summary>
    internal static MenuRowOrder<FileSelectItem> Data { get; } = new(
        [FileSelectItem.SlotA, FileSelectItem.SlotB, FileSelectItem.SlotC, FileSelectItem.Exit]);

    /// <summary>The copy and clear confirmations' rows: Yes above No.</summary>
    internal static MenuRowOrder<YesNoChoice> Confirmation { get; } = new([YesNoChoice.Yes, YesNoChoice.No]);

    /// <summary>The for save slot of each slot.</summary>
    private static IdentityTable<SaveSlot, FileSelectItem> ForSaveSlotBySlot => field ??= new(new Dictionary<SaveSlot, FileSelectItem>
    {
        [SaveSlot.A] = FileSelectItem.SlotA,
        [SaveSlot.B] = FileSelectItem.SlotB,
        [SaveSlot.C] = FileSelectItem.SlotC,
    });

    /// <summary>The item that selects <paramref name="slot"/>.</summary>
    internal static FileSelectItem ForSaveSlot(SaveSlot slot) => ForSaveSlotBySlot[slot];
}
