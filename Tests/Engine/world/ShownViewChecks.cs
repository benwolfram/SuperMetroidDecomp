using Engine.Core;
using Engine.Shared;
using Engine.Content;
using Engine.Collision;
using Engine.Tests.Collision;
using Engine.Tests.Content;
using Engine.Tests.Core;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>
/// Checks of what a display wider than the standard screen shows of a room: the camera's view on it whole, centred
/// where the room allows, and aligned to the room's edges and its closed screens where it does not.
/// </summary>
public sealed class ShownViewChecks
{
    private static readonly Vector2I Standard = new(256, 224);
    private static readonly Vector2I Wide = new(400, 224);

    [Check]
    public void InTheMiddleOfARoomTheViewIsInTheMiddleOfTheDisplay()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 512);

        shown.Follow(camera, null);

        Expect.Equal(Vector2I.Zero, shown.Shift);
        Expect.Equal(new PixelRect(440, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void AtTheRoomsEdgesTheDisplayIsAlignedToThem()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 0);
        shown.Follow(camera, null);
        Expect.Equal(new PixelRect(0, 0, 400, 224), shown.RectOf(camera));
        Expect.Equal(new Vector2I(72, 0), shown.CornerOf(camera));

        (camera, shown, _) = Room(assets.Library, 4, 1, left: 768);
        shown.Follow(camera, null);
        Expect.Equal(new PixelRect(624, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void AClosedScreenIsAnEdgeTheDisplayIsAlignedTo()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 3, 1, left: 256, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Closed);

        shown.Follow(camera, null);

        Expect.Equal(new PixelRect(112, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void ARoomNarrowerThanTheDisplayIsInItsMiddle()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 1, 1, left: 0);

        shown.Follow(camera, null);

        Expect.Equal(new PixelRect(-72, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void AScreenClosedWhileTheCameraStandsStillIsGlidedAwayFrom()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 3, 1, left: 256);
        shown.Follow(camera, null);
        Expect.Equal(Vector2I.Zero, shown.Shift);

        cells.Write(2, 0, ScreenScroll.Closed);
        shown.Follow(camera, null);
        Expect.Equal(new Vector2I(-shown.GlideStep, 0), shown.Shift);

        for (int update = 0; update < 72; update++)
            shown.Follow(camera, null);
        Expect.Equal(new Vector2I(-72, 0), shown.Shift);
    }

    [Check]
    public void AScreenClosedToTheDisplayAloneKeepsTheDisplayOutAndNotTheCamera()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 3, 1, left: 254);
        shown.CloseToDisplay(new Vector2I(0, 0));

        shown.Follow(camera, null);

        // The camera's own view, two pixels into the screen, is shown; nothing of the screen beyond it.
        Expect.Equal(254, camera.Left);
        Expect.Equal(ScreenScroll.Open, cells.Read(0, 0));
        Expect.Equal(new PixelRect(254, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void AScreenOpenedToTheDisplayIsGlidedOnto()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 3, 1, left: 254);
        shown.CloseToDisplay(new Vector2I(0, 0));
        shown.Follow(camera, null);
        Expect.Equal(new Vector2I(72, 0), shown.Shift);

        shown.OpenToDisplay(new Vector2I(0, 0));
        shown.Follow(camera, null);
        Expect.Equal(new Vector2I(72 - shown.GlideStep, 0), shown.Shift);

        for (int update = 0; update < 72; update++)
            shown.Follow(camera, null);
        Expect.Equal(Vector2I.Zero, shown.Shift);
    }

    [Check]
    public void ARoomEnteredHasNoScreenClosedToTheDisplay()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 3, 1, left: 254);
        shown.CloseToDisplay(new Vector2I(0, 0));
        shown.Follow(camera, null);

        shown.EnterRoom(cells, 3, 1, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
        shown.Follow(camera, null);

        Expect.Equal(Vector2I.Zero, shown.Shift);
    }

    /// <summary>A room narrower than the display, shown against its right edge, which its stretch reaches, has its right edge at the display's (#5191).</summary>
    [Check]
    public void ARoomShownAgainstTheRightHasItsRightEdgeAtTheDisplays()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 1, 1, left: 0);
        shown.EnterRoom(cells, 1, 1, viewOnly: false, hidesBelowViewRest: false, againstRight: true, againstBottom: false, priority: []);
        shown.Follow(camera, null);

        Expect.Equal(Standard.X, shown.RectOf(camera).Right);
    }

    /// <summary>A room narrower than the display, shown against its left edge, has its left edge at the display's, where otherwise the display stands about its middle (#5375).</summary>
    [Check]
    public void ARoomShownAgainstTheLeftHasItsLeftEdgeAtTheDisplays()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 1, 1, left: 0);
        shown.Follow(camera, null);
        Expect.True(shown.RectOf(camera).Left < 0, "about its middle, the display shows past the room's left edge");
        shown.EnterRoom(cells, 1, 1, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
        shown.ReadAgainstLeft();
        shown.Follow(camera, null);

        Expect.Equal(0, shown.RectOf(camera).Left);
    }

    /// <summary>
    /// A room shorter than the display, shown against its bottom, which its stretch reaches, has its bottom at the
    /// display's, where otherwise the display stands about its middle and shows past its bottom (#5184).
    /// </summary>
    [Check]
    public void ARoomShownAgainstTheBottomHasItsBottomAtTheDisplays()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(1, 1, [ScreenScroll.Open], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 1, 1);
        camera.Place(0, camera.LowerRest);
        int Bottom(bool againstBottom)
        {
            var shown = new ShownView(Standard);
            shown.Resize(new Vector2I(256, 270));
            shown.EnterRoom(cells, 1, 1, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom, priority: []);
            shown.Follow(camera, null);
            return shown.RectOf(camera).Bottom;
        }

        Expect.Equal(Camera.Screen + 7, Bottom(againstBottom: false));
        Expect.Equal(Camera.Screen, Bottom(againstBottom: true));
    }

    /// <summary>
    /// A screen shown from its top keeps its top at the display's while the camera's view rests in it, low or high, where
    /// otherwise the display follows the view; the view gone lower, the display follows it again (#5319).
    /// </summary>
    [Check]
    public void AScreenShownFromItsTopKeepsItsTopAtTheDisplaysWhileTheViewRestsInIt()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(1, 2, [ScreenScroll.Open, ScreenScroll.Open], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 1, 2);
        int Top(bool fromTop, int viewTop)
        {
            camera.Place(0, viewTop);
            var shown = new ShownView(Standard);
            shown.Resize(new Vector2I(256, 270));
            shown.EnterRoom(cells, 1, 2, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
            if (fromTop)
                shown.ShowFromTop(new Vector2I(0, 0));
            shown.Follow(camera, null);
            return shown.RectOf(camera).Top;
        }

        Expect.Equal(9, Top(fromTop: false, camera.LowerRest));
        Expect.Equal(0, Top(fromTop: true, camera.LowerRest));
        Expect.Equal(0, Top(fromTop: true, 0));
        Expect.Equal(77, Top(fromTop: true, 100));
    }

    /// <summary>
    /// Read across from the row the view's middle is in, a view whose top reaches into a row open further across stands
    /// the display as for its middle row alone; read from every row, as for the wider row (#5349).
    /// </summary>
    [Check]
    public void AcrossFromTheMiddleRowTheRowAboveWidensNothing()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(3, 2, [ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Closed, ScreenScroll.Closed], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 3, 2);
        camera.Place(0, 200);
        int Left(bool fromMiddle)
        {
            var shown = new ShownView(Standard);
            shown.Resize(Wide);
            shown.EnterRoom(cells, 3, 2, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
            if (fromMiddle)
                shown.ReadAcrossFromMiddleRow();
            shown.Follow(camera, null);
            return shown.RectOf(camera).Left;
        }

        Expect.Equal(0, Left(fromMiddle: false));
        Expect.Equal(-72, Left(fromMiddle: true));
    }

    [Check]
    public void ARoomEnteredIsShownAtOnceWhereItShouldBe()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 3, 1, left: 256);
        shown.Follow(camera, null);

        cells.Load(3, 1, [ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Closed], "", assets.Library);
        shown.EnterRoom(cells, 3, 1, viewOnly: false, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
        shown.Follow(camera, null);

        Expect.Equal(new Vector2I(-72, 0), shown.Shift);
    }

    [Check]
    public void AHeldDisplayStaysWhereItIsHeldWithTheViewOnIt()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 512);

        shown.Hold(new Vector2I(50, 0));
        shown.Follow(camera, null);
        Expect.Equal(new Vector2I(50, 0), shown.Shift);

        shown.Hold(new Vector2I(500, 0));
        Expect.Equal(new Vector2I(72, 0), shown.Shift);

        shown.Release();
        shown.Follow(camera, null);
        Expect.Equal(new Vector2I(72 - shown.GlideStep, 0), shown.Shift);
    }

    [Check]
    public void AFramedShotIsCentredWhereverTheRoomsEdgesAre()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 2, 1, left: 0, viewOnly: true);

        shown.Follow(camera, null);

        Expect.Equal(new PixelRect(-72, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void ACameraFasterThanAGlideTakesTheDisplayToTheRoomsEdgeAndNoFurther()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 500);
        shown.Follow(camera, null);
        int left = shown.RectOf(camera).Left;

        // Running right faster than a glide's step, to the room's last screen.
        for (int at = 507; at <= 768; at += 7)
        {
            camera.Place(at, 0);
            shown.Follow(camera, null);
            PixelRect rect = shown.RectOf(camera);
            Expect.True(rect.Right <= 1024);
            Expect.True(rect.Left >= left);
            left = rect.Left;
        }

        Expect.Equal(new PixelRect(624, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void AStretchNarrowerThanTheDisplayIsGlidedToItsMiddle()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 3, 2, left: 256,
            ScreenScroll.Closed, ScreenScroll.Open, ScreenScroll.Open,
            ScreenScroll.Closed, ScreenScroll.Open, ScreenScroll.Closed);
        shown.Follow(camera, null);
        Expect.Equal(256, shown.RectOf(camera).Left);

        // Down into the row where only the camera's own screen is open, narrower than the display: the display glides,
        // never back, to stand about that screen's middle (x 384), the camera's view still on it.
        camera.Place(256, 256);
        int left = shown.RectOf(camera).Left;
        for (int update = 0; update < 120; update++)
        {
            shown.Follow(camera, null);
            int now = shown.RectOf(camera).Left;
            Expect.True(now <= left);
            left = now;
        }

        Expect.Equal(184, left);
    }

    /// <summary>Fourteen rows of open space with a wall of shot blocks at column 30, x 480 to 496.</summary>
    private static string[] WalledRows => [.. Enumerable.Repeat(new string('.', 30) + "S" + new string('.', 33), 14)];

    [Check]
    public void TheReachKeepsTheDisplayFromWhatLiesPastAWallNotYetBroken()
    {
        using var assets = new TempAssets();
        using var room = new StandInRoom(WalledRows);
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 400);
        var reach = new ViewReach(room.Terrain, "walled");

        reach.Update(PixelPosition.FromWhole(520, 100), 96, 160, 112, 112);
        reach.Check(camera.View);
        shown.Follow(camera, reach);

        // The player gets no further left than the wall's right edge, x 496, and the camera keeps them 160 in from its left.
        Expect.Equal(336, shown.RectOf(camera).Left);
    }

    [Check]
    public void TheReachWidensAsTheWallBreaks()
    {
        using var room = new StandInRoom(WalledRows);
        var reach = new ViewReach(room.Terrain, "walled");
        var view = new PixelRect(400, 0, 256, 224);
        reach.Update(PixelPosition.FromWhole(520, 100), 96, 160, 112, 112);
        Expect.Equal(336, reach.Across(view)!.Value.Start);

        room.Terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("shot")), new PixelRect(480, 0, 16, 224));
        room.Terrain.StepChanges();
        reach.Update(PixelPosition.FromWhole(520, 100), 96, 160, 112, 112);

        Expect.Equal(-160, reach.Across(view)!.Value.Start);
    }

    /// <summary>
    /// The player put past a wall they could not get through is reached from where they are now: the reach found before is
    /// kept only while nothing changes and the player stays within it (#4439).
    /// </summary>
    [Check]
    public void TheReachFollowsThePlayerPutPastAWall()
    {
        using var room = new StandInRoom(WalledRows);
        var reach = new ViewReach(room.Terrain, "walled");
        var view = new PixelRect(400, 0, 256, 224);
        reach.Update(PixelPosition.FromWhole(520, 100), 96, 160, 112, 112);
        Expect.Equal(336, reach.Across(view)!.Value.Start);

        reach.Update(PixelPosition.FromWhole(100, 100), 96, 160, 112, 112);

        // The wall's left column is 30: the last the player reaches is 29, whose right edge, x 480, the camera keeps
        // 96 in from its left at the least, and shows its view's width past that.
        Expect.Equal((-160, 480 - 96 + 256), reach.Across(view)!.Value);
    }

    [Check]
    public void ACameraShowingPastTheReachEndsTheReachInTheRoom()
    {
        using var room = new StandInRoom(WalledRows);
        var reach = new ViewReach(room.Terrain, "walled");
        reach.Update(PixelPosition.FromWhole(520, 100), 96, 160, 112, 112);

        reach.Check(new PixelRect(200, 0, 256, 224));

        Expect.True(reach.Across(new PixelRect(200, 0, 256, 224)) is null);
    }

    [Check]
    public void ARoomHidingBelowTheViewsRestShowsNothingBelowWhatTheViewCanReach()
    {
        (Camera camera, ShownView shown, TempAssets assets) = AlignedToTopAboveClosed(hidesBelowViewRest: true);
        using (assets)
        {
            shown.Follow(camera, null);

            // The cartridge's view never goes below its top in that screen: the rows the taller display has over go
            // above the room, where there is nothing, not below the view.
            Expect.Equal(new PixelRect(0, -46, 256, 270), shown.RectOf(camera));
        }
    }

    [Check]
    public void ARoomHidingBelowTheViewsRestShowsNothingBelowItBetweenClosedScreens()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(1, 3, [ScreenScroll.Closed, ScreenScroll.Open, ScreenScroll.Closed], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 1, 3);
        camera.Place(0, 256 + camera.LowerRest);
        var shown = new ShownView(Standard);
        shown.Resize(new Vector2I(256, 270));
        shown.EnterRoom(cells, 1, 3, viewOnly: false, hidesBelowViewRest: true, againstRight: false, againstBottom: false, priority: []);

        shown.Follow(camera, null);

        // The open screen between two closed ones is shorter than the display, and reaches neither of the room's edges:
        // what the display has over goes above it, not into the rows below the view's rest (#4091).
        Expect.Equal(new PixelRect(0, 512 - 270, 256, 270), shown.RectOf(camera));
    }

    [Check]
    public void ARoomHidingBelowTheViewsRestCountsOnlyTheColumnTheCameraChecksDown()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(2, 3, [ScreenScroll.Closed, ScreenScroll.Closed, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Closed, ScreenScroll.Open], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 2, 3);
        camera.Place(32, 256 + camera.LowerRest);
        var shown = new ShownView(Standard);
        shown.Resize(new Vector2I(256, 270));
        shown.EnterRoom(cells, 2, 3, viewOnly: false, hidesBelowViewRest: true, againstRight: false, againstBottom: false, priority: []);

        shown.Follow(camera, null);

        // The view reaches into the right column, open below, but goes down by the left one, closed below: the display
        // shows nothing of the left column's rows below the view's rest (#4091).
        Expect.Equal(new PixelRect(32, 512 - 270, 256, 270), shown.RectOf(camera));
    }

    [Check]
    public void AnyOtherRoomShowsTheScreensWholeHeightBelowTheView()
    {
        (Camera camera, ShownView shown, TempAssets assets) = AlignedToTopAboveClosed(hidesBelowViewRest: false);
        using (assets)
        {
            shown.Follow(camera, null);

            // The screen is shown to its bottom, past the view's, and the display stands about its middle.
            Expect.Equal(new PixelRect(0, -7, 256, 270), shown.RectOf(camera));
        }
    }

    /// <summary>
    /// One screen across, the top one aligning the view to its top and the one below it closed, the camera at the top,
    /// and a display taller than the view.
    /// </summary>
    private static (Camera, ShownView, TempAssets) AlignedToTopAboveClosed(bool hidesBelowViewRest)
    {
        var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(1, 2, [ScreenScroll.OpenAlignedToTop, ScreenScroll.Closed], "", assets.Library);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, 1, 2);
        camera.Place(0, 0);
        var shown = new ShownView(Standard);
        shown.Resize(new Vector2I(256, 270));
        shown.EnterRoom(cells, 1, 2, viewOnly: false, hidesBelowViewRest, againstRight: false, againstBottom: false, priority: []);
        return (camera, shown, assets);
    }

    [Check]
    public void AScreenShownToTheDisplayAloneKeepsTheDisplayInTheRoomAndNotTheCamera()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, RoomScrollCells cells) = Room(assets.Library, 2, 1, left: 0, ScreenScroll.Open, ScreenScroll.Closed);
        shown.ShowToDisplay(new Vector2I(1, 0));

        shown.Follow(camera, null);

        // The display keeps to the room's left edge and shows the screen beside the camera's, closed to the camera still.
        Expect.Equal(ScreenScroll.Closed, cells.Read(1, 0));
        Expect.Equal(new PixelRect(0, 0, 400, 224), shown.RectOf(camera));
    }

    /// <summary>
    /// A screen shown to the display alone is shown whatever the reach says too: the player walled in near the room's
    /// left edge, so that the reach is narrower than the display, the screen beside theirs shown to the display keeps
    /// the display at the room's edge, as the Watering Hole's bottom chamber needs (#4597).
    /// </summary>
    [Check]
    public void AScreenShownToTheDisplayAloneHoldsAgainstTheReach()
    {
        using var assets = new TempAssets();
        using var room = new StandInRoom([.. Enumerable.Repeat(new string('.', 12) + "S" + new string('.', 51), 14)]);
        (Camera camera, ShownView shown, _) = Room(assets.Library, 4, 1, left: 0);
        var reach = new ViewReach(room.Terrain, "walled near the edge");
        reach.Update(PixelPosition.FromWhole(100, 100), 96, 160, 112, 112);
        reach.Check(camera.View);
        shown.ShowToDisplay(new Vector2I(1, 0));

        shown.Follow(camera, reach);

        Expect.Equal(0, shown.RectOf(camera).Left);
    }

    [Check]
    public void AStretchAgainstTheRoomsEdgeNarrowerThanTheDisplayStandsAboutItsMiddle()
    {
        using var assets = new TempAssets();
        (Camera camera, ShownView shown, _) = Room(assets.Library, 2, 1, left: 0, ScreenScroll.Open, ScreenScroll.Closed);

        shown.Follow(camera, null);

        // The open screen against the room's left edge is narrower than the display: the display stands about its
        // middle, not against the edge with all it has over past it.
        Expect.Equal(new PixelRect(-72, 0, 400, 224), shown.RectOf(camera));
    }

    [Check]
    public void TheWindowShowsTheStandardScreenWholeAndEachSideAsFarAsItReachesAtTheScale()
    {
        Expect.Equal(new Vector2I(480, 270), GameLoop.ScreenFor(new Vector2I(1920, 1080), Standard));
        Expect.Equal(new Vector2I(640, 270), GameLoop.ScreenFor(new Vector2I(2560, 1080), Standard));
        Expect.Equal(new Vector2I(256, 224), GameLoop.ScreenFor(new Vector2I(768, 672), Standard));
        Expect.Equal(new Vector2I(270, 600), GameLoop.ScreenFor(new Vector2I(1080, 2400), Standard));
        Expect.Equal(new Vector2I(256, 224), GameLoop.ScreenFor(new Vector2I(100, 100), Standard));
    }

    /// <summary>A camera at <paramref name="left"/> in a room of open screens but those given, and a wide display's view of it.</summary>
    private static (Camera, ShownView, RoomScrollCells) Room(ContentLibrary content, int columns, int rows, int left, params ScreenScroll[] screens) =>
        Room(content, columns, rows, left, viewOnly: false, screens);

    /// <summary>The same, for a room that may show the camera's view alone.</summary>
    private static (Camera, ShownView, RoomScrollCells) Room(ContentLibrary content, int columns, int rows, int left, bool viewOnly, params ScreenScroll[] screens)
    {
        var cells = new RoomScrollCells();
        cells.Load(columns, rows, screens.Length > 0 ? screens : [.. Enumerable.Repeat(ScreenScroll.Open, columns * rows)], "", content);
        var camera = new Camera(Standard.X, Standard.Y);
        camera.EnterRoom(cells, columns, rows);
        camera.Place(left, 0);
        var shown = new ShownView(Standard);
        shown.Resize(Wide);
        shown.EnterRoom(cells, columns, rows, viewOnly, hidesBelowViewRest: false, againstRight: false, againstBottom: false, priority: []);
        return (camera, shown, cells);
    }
}
