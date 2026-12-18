using Engine.Core;

namespace Engine.Tests.Core;

/// <summary>Checks of what the window shows of the game's picture: the filter it is shown through.</summary>
public sealed class GamePictureChecks
{
    [Check]
    public void AFilterFreedByItsMakerIsLetGoAndAnotherTakesItsPlace()
    {
        // #4724: the options menu's FILTER page freed the filter shown when a new preset was chosen, and the next
        // update's setting of the new one crashed on the freed one.
        var picture = new GamePicture();
        TestRunner.Stage.AddChild(picture);
        TestRunner.Stage.AddChild(picture.Shown);
        var first = new StandInFilter();
        picture.Filter = first;

        first.Free();
        Expect.Equal(null, picture.Filter);

        var second = new StandInFilter();
        picture.Filter = second;
        Expect.True(ReferenceEquals(second, picture.Filter));
        Expect.True(ReferenceEquals(picture.Shown, second.GetParent()));

        picture.Shown.Free();
        picture.Free();
    }

    [Check]
    public void AFilterSetAsideIsKeptByItsMakerAndNotLetGoAgain()
    {
        var picture = new GamePicture();
        TestRunner.Stage.AddChild(picture);
        TestRunner.Stage.AddChild(picture.Shown);
        var first = new StandInFilter();
        var second = new StandInFilter();
        picture.Filter = first;
        picture.Filter = second;

        // The one set aside is its maker's still, out of the picture; freeing it leaves the one shown in place.
        Expect.Equal(null, first.GetParent());
        first.Free();
        Expect.True(ReferenceEquals(second, picture.Filter));

        picture.Shown.Free();
        picture.Free();
    }
}
