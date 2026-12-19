using Game.Settings;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's clear time (#4806) as an option of the project's mod <c>redux</c>, CLEAR TIME: the ending shows
/// the seconds of play after the hours and minutes, with the words and the figures set farther left to make room,
/// nothing of it but the ending's data.
/// </summary>
public sealed class ReduxClearTimeChecks
{
    private const string MainHall = "rooms/norfair/main_hall.room";

    /// <summary>The play time the checks clear the game in: 1 hour, 23 minutes, 45 seconds and half a second.</summary>
    private const long PlayUpdates = ((1 * 60 + 23) * 60 + 45) * 60 + 30;

    /// <summary>
    /// With Clear Time on, the clear time reads 01:23:45, put up as Redux's $8B:F41B to $8B:F43F spawn it: the hours'
    /// two figures, a colon, the minutes' two, a colon, the seconds' two, in the five steps the cartridge puts up its
    /// five figures in, eight updates apart. The words lie 16 pixels farther left (Redux's spritemaps at $8C:B49B
    /// begin at -80 for the cartridge's -64) and the figures 8 (Redux's first at 148, $8B:F064, for the cartridge's 156).
    /// </summary>
    [Check]
    public void ClearTimeShowsTheSecondsAsReduxDoes()
    {
        Shown cartridge = ClearTime([new ProjectMod("redux")]);
        Shown redux = ClearTime([new ProjectMod("redux", "clear_time")]);
        Expect.Equal("01:23", cartridge.Figures, "the cartridge's clear time");
        Expect.Equal("1,2,3,4,5", cartridge.Steps, "the cartridge's figures, shown at each step");
        Expect.Equal(64, cartridge.WordsX, "where the cartridge's CLEAR TIME begins");
        Expect.Equal(152, cartridge.FiguresX, "where the cartridge's figures begin");
        Expect.Equal("01:23:45", redux.Figures, "Redux's clear time");
        Expect.Equal("2,3,5,6,8", redux.Steps, "Redux's figures, shown at each step");
        Expect.Equal(48, redux.WordsX, "where Redux's CLEAR TIME begins");
        Expect.Equal(144, redux.FiguresX, "where Redux's figures begin");
        Expect.Equal(cartridge.Updates, redux.Updates, "the updates each step is put up on");
    }

    /// <summary>
    /// With the player's ending time set, the clear time is that many minutes and no seconds, so Clear Time shows its
    /// seconds as 00.
    /// </summary>
    [Check]
    public void ASetEndingTimeShowsNoSeconds()
    {
        Shown redux = ClearTime([new ProjectMod("redux", "clear_time")], endingMinutes: 75);
        Expect.Equal("01:15:00", redux.Figures, "Redux's clear time for an ending time of 75 minutes");
    }

    /// <summary>
    /// What the ending shows of the clear time, the game cleared in <see cref="PlayUpdates"/> with
    /// <paramref name="mods"/> laid: its figures, how many of them show at each step, the updates those steps come on
    /// from the first, and where the words and the figures begin.
    /// </summary>
    private static Shown ClearTime(IReadOnlyList<ProjectMod> mods, int? endingMinutes = null)
    {
        // The ending's data is not look or sound alone, so the option is laid only with TAS SYNC off.
        using var play = new GlitchPlay(MainHall, PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512), mods, tasSync: false);
        if (endingMinutes is { } minutes)
            play.Session.Configuration.Update<PlaySettings>(group => group with { EndingTime = minutes });
        play.Session.Progress.RestorePlayUpdates(PlayUpdates);
        play.Session.Service<Game.Escape>().LeaveZebes();
        var steps = new List<int>();
        var updates = new List<int>();
        PixelText? figures = null, words = null;
        int first = -1;
        for (int update = 0; update < 20000; update++)
        {
            play.Step();
            if (play.Session.Mode is not Game.Cinematics.Ending ending)
            {
                if (steps.Count > 0)
                    break;
                continue;
            }

            figures ??= ending.FindChild("ClearTime", recursive: true, owned: false) as PixelText;
            words ??= ending.FindChild("ending_clear_time", recursive: true, owned: false) as PixelText;
            if (figures is not { Visible: true })
                continue;
            if (steps.Count > 0 && figures.VisibleCharacters == steps[^1])
            {
                if (figures.VisibleCharacters >= figures.Text.Length)
                    break;
                continue;
            }

            first = first < 0 ? update : first;
            steps.Add(figures.VisibleCharacters);
            updates.Add(update - first);
        }

        if (figures is null || words is null || steps.Count == 0)
            throw new CheckFailedException("The ending did not put up its clear time.");
        return new Shown(figures.Text, string.Join(",", steps), string.Join(",", updates), (int)words.Position.X, (int)figures.Position.X);
    }

    /// <summary>What the ending shows of the clear time, as <see cref="ClearTime"/> finds it.</summary>
    private sealed record Shown(string Figures, string Steps, string Updates, int WordsX, int FiguresX);
}
