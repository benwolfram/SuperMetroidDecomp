using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Spaces of the rooms no one can reach, filled with the rock about them.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Fills with rock the spaces of the rooms that no one can reach and a view wider than the cartridge's shows open
    /// (the owner's, #4409: "the space behind this door needs to be filled in with solid rock tiles during import, it
    /// doesn't make sense to leave it open when the camera cant realistically block here"). West Ocean's passage
    /// between its doors at columns 48 and 79, behind the door to the Bowling Alley's path, is entered by no room's
    /// door: its own two doors lead out of it alone. The passage, with the ragged rock about it and the pits in its
    /// floor, is the plain rock of the cave about it. The Plasma Spark Room's pocket behind its door to Kassiuz's room
    /// (the owner's, #4418: "this area behind the door should be excluded from export, theres no reason to see it in
    /// this room"), entered by no room's door, the second door there leading out of it alone, open to the room's top
    /// and nowhere else: it and the rock's ragged edges about it are the plain rock below it. The rock covers the back
    /// half of each door's frame toward the space too, its ragged edges above and below with it, leaving no air behind
    /// the half of the door that shows (the owner's, 2026-12-03, #4409, #4418: "it should cover the entire back half of
    /// the door frame"); a frame's front half is open, so the half behind it is filled apart from the shut-in space.
    /// Green Brinstar's main shaft and its way down to the Etecoons, which the shaft's door at its foot leads to though
    /// they are one level, are two layouts, each with the other filled with the plain rock of the way down's tunnel
    /// walls, and the room is played in the one its way in lies in (#4512): on the cartridge the door sits at the edge
    /// of the view, and nothing past it is ever shown ("The pocked behind the etacoon door should never be visible. Its
    /// not real. Its an over-render. When samus walks through that door, she enters a NEW ROOM"; "it shouldnt be
    /// exported as part of the level _at all_", the owner's, 2026-12-04).
    /// </summary>
    private void WriteFills()
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.GreenBrinstarMainShaft))
        {
            var rock = new Position16<RoomBlocks>(20, 132);
            string wayDown = Layouts.Part(room, state, GreenBrinstarWayDown);
            // The shaft is the room's first column of screens, the way down the three right of it.
            Layouts.FillLike(room, state, rock, [.. Blocks(16, 0, 48, 192)]);
            Layouts.FillLike(wayDown, room, state, rock, [.. Blocks(0, 0, 16, 192)]);
        }

        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.WestOcean))
        {
            var rock = new Position16<RoomBlocks>(50, 34);
            Layouts.FillShutIn(room, state, rock, (50, 35, 28, 11));
            // The frames of the doors at either end, four blocks across, rows 38 to 41: the halves toward the passage.
            Layouts.FillLike(room, state, rock, [.. Blocks(48, 37, 2, 6), .. Blocks(78, 37, 2, 6)]);
        }

        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.PlasmaSpark))
        {
            var rock = new Position16<RoomBlocks>(45, 31);
            Layouts.FillShutIn(room, state, rock, (49, 0, 14, 22), (50, 22, 13, 8));
            // The frame of the door to Kassiuz's room, four blocks across, rows 22 to 25: the half toward the pocket.
            Layouts.FillLike(room, state, rock, [.. Blocks(48, 21, 2, 6)]);
        }
    }

    /// <summary>The name of the part of Green Brinstar's main shaft that is its way down to the Etecoons (#4512).</summary>
    private const string GreenBrinstarWayDown = "way_down";

    /// <summary>The blocks of a rectangle of a room, its left column, top row, width and height in blocks, row by row.</summary>
    private static IEnumerable<Position16<RoomBlocks>> Blocks(int left, int top, int width, int height)
    {
        for (int y = top; y < top + height; y++)
        {
            for (int x = left; x < left + width; x++)
                yield return new Position16<RoomBlocks>(x, y);
        }
    }
}
