using Engine.Input;

namespace Engine.Tests.Input;

/// <summary>Checks that a pad Windows offers several times is read once, by its layout (#4750).</summary>
public sealed class ControllersChecks
{
    [Check]
    public void APlainCopyOfAPadWithALayoutIsNotRead()
    {
        // The owner's 8BitDo Ultimate 2 (vendor 11720, product 12555): an XInput controller with a layout, and two plain
        // copies without one; a SNES pad of another model without a layout beside it.
        IReadOnlyList<int> read = Controllers.Read(
        [
            new Controller(0, Known: true, "11720:12555"), new Controller(1, Known: false, "121:17"),
            new Controller(2, Known: false, "11720:12555"), new Controller(3, Known: false, "11720:12555"),
        ]);
        Expect.True(read.SequenceEqual([0, 1]), $"read the 8BitDo by its layout and the other pad, got {string.Join(",", read)}");
    }

    [Check]
    public void APadWithNoLayoutIsReadWhenNoneOfItsModelHasOne()
    {
        Expect.True(Controllers.Read([new Controller(4, Known: false, "11720:12555")]).SequenceEqual([4]), "a pad alone is read without a layout");
        Expect.True(Controllers.Read([new Controller(0, Known: true, null), new Controller(1, Known: false, null)]).SequenceEqual([0, 1]),
            "a pad whose model is not known is read");
    }
}
