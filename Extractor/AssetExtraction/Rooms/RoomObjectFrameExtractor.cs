using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Pictures a room object's frames (#1557) from the cartridge: each frame's draw list is read, its runs and collision are
/// checked against the geometry the game draws by, and what each cell shows is pictured.
/// </summary>
internal static partial class RoomObjectFrameExtractor
{
    /// <summary>
    /// A room object whose frames are keyed by their draw: each of <paramref name="frames"/> laid out from the runs the
    /// game draws it by, under its published name.
    /// </summary>
    /// <param name="name">The object's name in diagnostics.</param>
    /// <param name="frames">Every frame the object draws, as the game draws it.</param>
    /// <param name="visualId">The published name of a frame.</param>
    /// <exception cref="InvalidDataException">A frame has no run, or its first run does not start at its origin.</exception>
    /// <exception cref="ArgumentException">Two frames are the same draw.</exception>
    internal static RoomObjectFrameFamily<RoomObjectDraw> DrawFamily(string name,
        IEnumerable<RoomObjectDrawLists.DrawList> frames, Func<RoomObjectDraw, string> visualId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Ensure.NotNull(visualId);
        var layouts = new List<RoomObjectFamilyFrame<RoomObjectDraw>>();
        foreach (RoomObjectDrawLists.DrawList frame in Ensure.NotNull(frames))
            layouts.Add(new(frame.Draw, RoomObjectFrameLayout.Of(frame), visualId(frame.Draw)));
        return new(name, layouts);
    }

    /// <summary>The pictures of every frame of <paramref name="family"/>, from the pictures of its frames by name.</summary>
    /// <exception cref="InvalidDataException">A frame is not pictured.</exception>
    internal static RoomObjectFrameImages<TFrame> Images<TFrame>(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures,
        RoomObjectFrameFamily<TFrame> family) where TFrame : notnull
    {
        Ensure.NotNull(pictures);
        var images = new Dictionary<TFrame, RoomObjectFrameImage>();
        foreach (RoomObjectFamilyFrame<TFrame> frame in Ensure.NotNull(family).Frames)
            images.Add(frame.Frame, pictures.TryGetValue(frame.Id, out RoomObjectFrameImage? image)
                ? image
                : throw new InvalidDataException($"{family.Name} frame {frame.Id} is not pictured."));
        return new RoomObjectFrameImages<TFrame>(images);
    }

    /// <summary>Pictures every frame of <paramref name="family"/> from the cartridge, each under its published name.</summary>
    /// <exception cref="InvalidDataException">A frame's draw list differs from the geometry or collision the game draws by.</exception>
    internal static IReadOnlyDictionary<string, RoomObjectFrameImage> Pictures<TFrame>(ISnesAddressSpace bus, RoomObjectFrameFamily<TFrame> family)
        where TFrame : notnull
    {
        Ensure.NotNull(bus);
        Ensure.NotNull(family);
        var pictures = new Dictionary<string, RoomObjectFrameImage>(StringComparer.Ordinal);
        foreach (RoomObjectFamilyFrame<TFrame> frame in family.Frames)
            pictures.Add(frame.Id, Picture(bus, family.Name, frame.Layout));
        return pictures;
    }

    /// <summary>
    /// Reads <paramref name="layout"/>'s draw list from the cartridge, checks each run's header, cell collision and
    /// continuation against the layout, and pictures what each cell shows. A cell the list writes twice shows what it
    /// writes last, as the room does.
    /// </summary>
    /// <exception cref="InvalidDataException">The draw list differs from the layout.</exception>
    internal static RoomObjectFrameImage Picture(ISnesAddressSpace bus, string family, RoomObjectFrameLayout layout)
    {
        Ensure.NotNull(bus);
        int pointer = RoomObjectDrawAddressCodec.Of(layout.Draw);
        var cells = new Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance>();
        int cursor = pointer;
        ReadOnlySpan<RoomObjectDrawLists.Run> runs = layout.Runs.Span;
        for (int runIndex = 0; runIndex < runs.Length; runIndex++)
        {
            RoomObjectDrawLists.Run run = runs[runIndex];
            if (ReadWord(bus, cursor) != RoomObjectRunHeaderCodec.Encode(run.Direction, run.Count))
                throw new InvalidDataException($"{family} frame {layout.Draw} differs in run {runIndex}'s shape.");
            for (int cell = 0; cell < run.Count; cell++)
            {
                RoomTerrainBlock written = RoomLevelWordCodec.Decode(ReadWord(bus, checked(cursor + 2 + cell * 2)));
                if (written.Collision != run.Collisions.Span[cell])
                    throw new InvalidDataException($"{family} frame {layout.Draw} collides differently at run {runIndex}, cell {cell}.");
                cells[run.CellAt(cell)] = written.Appearance;
            }
            if (ReadWord(bus, checked(cursor + 2 + run.Count * 2)) != RoomObjectRunContinuationCodec.Encode(layout, runIndex))
                throw new InvalidDataException($"{family} frame {layout.Draw} differs at run {runIndex}'s continuation.");
            cursor = checked(cursor + 4 + run.Count * 2);
        }
        return new RoomObjectFrameImage(cells);
    }

    /// <summary>Reads a draw-list word from the room objects' bank, rejecting a word that straddles the bank's end.</summary>
    private static ushort ReadWord(ISnesAddressSpace bus, int pointer) =>
        pointer >= ushort.MaxValue
            ? throw new InvalidDataException("A room-object draw-list word cannot start at the bank's last byte.")
            : bus.ReadCartridgeWordFixedBank(CartridgeBankWindow.At(RoomObjectSourceDefinitions.RoomObjectBank, pointer));

}
