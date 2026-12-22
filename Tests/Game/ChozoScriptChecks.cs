using Engine.Tests;
using Godot;
using Shown = Game.ChozoScript.Shown;

namespace Game.Tests;

/// <summary>
/// Checks of MODERN BANNERS' CHOZO (<see cref="ChozoScript"/>): the title and its use read in turn under a caret, the
/// description swept after them top line first, everything in the player's letters at the end, at once with less motion,
/// and from the first where the message can be dismissed before the sweeps would end.
/// </summary>
public sealed class ChozoScriptChecks
{
    // A title of two lines, 100 and 160 pixels wide, and a description of four lines 200 wide from 30 to 60 pixels down: the
    // caret crosses 260 pixels in 48 updates and reaches the second line on the 19th; the description's lowest line lags its
    // highest by 18 (6 a line); everything ends 73 updates after the caret begins, 45 after the band first shows.
    private const int Begins = 45, Ends = 73;

    private static ChozoScript Laid()
    {
        var chozo = new ChozoScript();
        chozo.Across([new Rect2I(0, 0, 100, 8), new Rect2I(0, 12, 160, 8)], 200, 30, 60, 4);
        return chozo;
    }

    private static Shown Title(ChozoScript chozo, int x, int y) => chozo.StateOf(new Vector2(x, y), 8, title: true);

    private static Shown Rest(ChozoScript chozo, int x, int y) => chozo.StateOf(new Vector2(x, y), 6, title: false);

    [Check]
    public void TheCaretReadsTheTitlesLinesInTurn()
    {
        ChozoScript chozo = Laid();
        chozo.At(10, moves: true);
        Expect.Equal(Shown.Glyph, Title(chozo, 0, 0), "before the caret begins, the title is the Chozo's");
        chozo.At(Begins + 1, moves: true);
        Expect.Equal(Shown.Caret, Title(chozo, 0, 0), "the caret is over the title's first letter");
        Expect.Equal(Shown.Glyph, Title(chozo, 0, 12), "the second line waits for the first");
        chozo.At(Begins + 30, moves: true);
        Expect.Equal(Shown.Letter, Title(chozo, 0, 0), "the first line is read");
        Expect.Equal(Shown.Letter, Title(chozo, 0, 12), "the second line is being read from its start");
        Expect.Equal(Shown.Glyph, Title(chozo, 100, 12), "but not yet to its end");
    }

    [Check]
    public void TheDescriptionIsSweptAfterTheTitleTopLineFirst()
    {
        ChozoScript chozo = Laid();
        chozo.At(Begins + 18, moves: true);
        Expect.Equal(Shown.Glyph, Rest(chozo, 0, 30), "the description waits for the caret to reach the title's last line");
        chozo.At(Begins + 30, moves: true);
        Expect.Equal(Shown.Letter, Rest(chozo, 0, 30), "its top line is being swept");
        Expect.Equal(Shown.Glyph, Rest(chozo, 0, 60), "its lowest line lags");
        chozo.At(Begins + Ends, moves: true);
        foreach (int y in new[] { 30, 40, 50, 60 })
            Expect.Equal(Shown.Letter, Rest(chozo, 194, y), $"the line {y} down is read to its end");
        Expect.Equal(Shown.Letter, Title(chozo, 152, 12), "and the title");
    }

    [Check]
    public void WithLessMotionTheWordsAreReadOnceTypedAndWhereTheMessageIsBriefAtOnce()
    {
        ChozoScript still = Laid();
        still.At(10, moves: false);
        Expect.Equal(Shown.Glyph, Rest(still, 0, 30), "with less motion, the Chozo's script while the lines are typed");
        still.At(Begins, moves: false);
        Expect.Equal(Shown.Letter, Rest(still, 194, 60), "then everything at once");

        ChozoScript brief = Laid();
        brief.Holds(Begins + Ends - 1);
        brief.At(1, moves: true);
        Expect.Equal(Shown.Letter, Title(brief, 0, 0), "a message dismissed before the sweeps end is in the player's letters from the first");

        ChozoScript held = Laid();
        held.Holds(Begins + Ends);
        held.At(1, moves: true);
        Expect.Equal(Shown.Glyph, Title(held, 0, 0), "one held until they end is read in the Chozo's script");

        var titled = new ChozoScript();
        titled.Across([new Rect2I(0, 0, 100, 8)], 0, 8, 8, 0);
        titled.Holds(Begins + 48);
        titled.At(1, moves: true);
        Expect.Equal(Shown.Glyph, Title(titled, 0, 0), "a title alone waits only for its caret, not a description it has not");
    }

    [Check]
    public void TheWordsAreDrawnAgainOnlyWhenWhatTheyShowChanges()
    {
        ChozoScript chozo = Laid();
        var word = new Control();
        chozo.Take(word, shows => shows.Add(Title(chozo, 0, 0)));
        try
        {
            Expect.True(chozo.At(Begins, moves: true), "drawn again as the caret begins");
            Expect.False(chozo.At(Begins + 1, moves: true), "not while the caret stays over the letter");
            int drawn = Enumerable.Range(Begins + 2, Ends).Count(updates => chozo.At(updates, moves: true));
            Expect.Equal(1, drawn, "once more, as the letter is read");
        }
        finally
        {
            word.Free();
        }
    }
}
