using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of what a release's signed update manifest must say before the game installs a file of it.</summary>
public sealed class UpdateRulesChecks
{
    private const string Apk = "SuperMetroid-Rebirth-android-arm64.apk";
    private static readonly string ApkHash = new('a', 64);
    private static readonly string ZipHash = new('b', 64);
    private static readonly string Manifest = $"SuperMetroid Rebirth update v2.0.1\n{ApkHash}  {Apk}\n{ZipHash}  SuperMetroid-Rebirth-windows-x64.zip\n";

    /// <summary>The manifest's hash of the file asked for is the one given, whatever line endings it was written with, with or without a byte order mark.</summary>
    [Check]
    public void TheListedHashIsGiven()
    {
        Expect.Equal(ApkHash, UpdateRules.ExpectedHash(Manifest, "v2.0.1", Apk));
        Expect.Equal(ApkHash, UpdateRules.ExpectedHash(Manifest.Replace("\n", "\r\n"), "v2.0.1", Apk));
        Expect.Equal(ApkHash, UpdateRules.ExpectedHash("\uFEFF" + Manifest, "v2.0.1", Apk));
    }

    /// <summary>An older release's signed manifest is refused for a newer release, so an old release cannot be replayed as new.</summary>
    [Check]
    public void AnotherReleasesManifestIsRefused()
    {
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest, "v2.0.2", Apk));
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest.Replace("v2.0.1", "v2.0.0"), "v2.0.1", Apk));
    }

    /// <summary>A file the manifest never lists, or lists twice, has no hash; nor has a manifest with a line not as sha256sum writes it.</summary>
    [Check]
    public void AFileListedNeverOrTwiceOrABadLineIsRefused()
    {
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest, "v2.0.1", "other.apk"));
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest + $"{ZipHash}  {Apk}\n", "v2.0.1", Apk));
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest + $"{ApkHash.ToUpperInvariant()}  x.apk\n", "v2.0.1", Apk));
        Expect.Throws<InvalidDataException>(() => UpdateRules.ExpectedHash(Manifest.Replace($"\n{ZipHash}", $"\n\n{ZipHash}"), "v2.0.1", Apk));
    }

    /// <summary>A downloaded file matches only the very hash listed.</summary>
    [Check]
    public void OnlyTheListedHashMatches()
    {
        Expect.True(UpdateRules.HashMatches(ApkHash, ApkHash));
        Expect.False(UpdateRules.HashMatches(ApkHash, ZipHash));
    }

    /// <summary>
    /// A finished download opens the installer only while the title showed UPDATE a moment ago: not once play has left
    /// the title, nor where the clock reads before it was last seen.
    /// </summary>
    [Check]
    public void TheInstallerOpensOnlyWhileTheTitleShows()
    {
        Expect.True(UpdateRules.TitleShows(10_000, 10_000));
        Expect.True(UpdateRules.TitleShows(10_000, 10_000 + UpdateRules.TitleShowsFor));
        Expect.False(UpdateRules.TitleShows(10_000, 10_001 + UpdateRules.TitleShowsFor));
        Expect.False(UpdateRules.TitleShows(10_000, 9_999));
    }

    /// <summary>
    /// A request's quiet grows by each frame's wait, but by no more than a frame's worth of one, so a game paused in the
    /// background a minute is not taken for GitHub silent; frames that hear nothing for long enough give it up.
    /// </summary>
    [Check]
    public void ARequestIsGivenUpOnlyAfterItsQuietInPlay()
    {
        Expect.Equal(GitHub.MostOfAFrame, GitHub.QuietAfter(0, 60));
        Expect.Equal(1.0 / 60, GitHub.QuietAfter(0, 1.0 / 60));
        Expect.Equal(0.0, GitHub.QuietAfter(0, -1));
        double quiet = 0;
        int frames = 0;
        while (quiet <= GitHub.MostQuiet)
        {
            quiet = GitHub.QuietAfter(quiet, 1.0 / 60);
            frames++;
        }

        Expect.True(frames > 29 * 60 && frames < 31 * 60);
    }

    /// <summary>Each system the game installs its own update on has its release file; any other opens the page.</summary>
    [Check]
    public void EachSystemTakesItsOwnFile()
    {
        Expect.Equal(UpdateRules.AndroidGame, UpdateRules.GameFile("Android"));
        Expect.Equal("SuperMetroid-Rebirth-windows-x64.zip", UpdateRules.GameFile("Windows"));
        Expect.Equal("SuperMetroid-Rebirth-linux-x86_64.tar.gz", UpdateRules.GameFile("Linux"));
        Expect.Equal(null, UpdateRules.GameFile("macOS"));
    }

    /// <summary>An archive's file is unpacked only within its folder: never rooted, a drive, or reaching above it.</summary>
    [Check]
    public void AnArchivesNamesStayWithinItsFolder()
    {
        Expect.Equal(Path.Join("data", "Engine.dll"), UpdateRules.EntryPath("data/Engine.dll"));
        Expect.Equal(Path.Join("data", "Engine.dll"), UpdateRules.EntryPath("data\\Engine.dll"));
        Expect.Equal("SuperMetroidRebirth.exe", UpdateRules.EntryPath("SuperMetroidRebirth.exe"));
        Expect.Equal("data", UpdateRules.EntryPath("data/"));
        foreach (string name in new[] { "", "/etc/passwd", "\\x", "C:x", "../x", "a/../../x", "a\\..\\x", "a//b", "./a", "a/./b" })
            Expect.Throws<InvalidDataException>(() => UpdateRules.EntryPath(name));
    }

    /// <summary>
    /// The notes GitHub generates are made plain: headings and list marks, each change's author and address, the full
    /// changelog, the workflow's downloads and its receipt left out, one empty line at most between paragraphs.
    /// </summary>
    [Check]
    public void ReleaseNotesAreMadePlain()
    {
        const string body = "## What's Changed\r\n* The title is **remade** by @someone in https://github.com/o/r/pull/4961\r\n"
            + "* See [the guide](https://example.com) for `UPDATE`\r\n\r\n\r\n**Full Changelog**: https://github.com/o/r/compare/v2.0.0...v2.0.1\n\n"
            + "Downloads: Rebirth for Windows x64 (ZIP).\n<!-- discord-release: {\"status\":\"sent\"} -->";
        Expect.Equal("WHAT'S CHANGED|- THE TITLE IS REMADE|- SEE THE GUIDE FOR UPDATE",
            string.Join('|', UpdateRules.PlainNotes(body)).ToUpperInvariant());
        Expect.Equal("- IT'S FASTER - MUCH \"FASTER\" ... CAFÉ",
            string.Join('|', UpdateRules.PlainNotes("* It\u2019s faster \u2014 much \u201Cfaster\u201D \U0001F389 \u2026 Caf\u00E9")).ToUpperInvariant().Replace("  ", " "));
        Expect.Equal(0, UpdateRules.PlainNotes(null).Count);
        Expect.Equal(0, UpdateRules.PlainNotes(" \n ").Count);
    }

    /// <summary>A point of the notes wraps under its own words, not under its dash; other lines wrap as they are.</summary>
    [Check]
    public void NotePointsWrapUnderTheirWords()
    {
        Expect.Equal("- ONE TWO|  THREE", string.Join('|', UpdateRules.NoteLines("- ONE TWO THREE", 10)));
        Expect.Equal("ONE TWO|THREE FOUR", string.Join('|', UpdateRules.NoteLines("ONE TWO THREE FOUR", 10)));
        Expect.Equal("", string.Join('|', UpdateRules.NoteLines("", 10)));
        Expect.Equal(1, UpdateRules.NoteLines("", 10).Count());
    }

    /// <summary>A game started again after its update gets the engine's arguments it had, and its own after <c>--</c>.</summary>
    [Check]
    public void TheGameStartsAgainWithWhatItWasStartedWith()
    {
        Expect.Equal("", string.Join(' ', UpdateRules.RestartArguments([], [])));
        Expect.Equal("--fullscreen", string.Join(' ', UpdateRules.RestartArguments(["--fullscreen"], [])));
        Expect.Equal("--fullscreen -- --rom x.sfc", string.Join(' ', UpdateRules.RestartArguments(["--fullscreen"], ["--rom", "x.sfc"])));
    }

    /// <summary>The update page's first row says what taking it does now; the line above it says how the download stands.</summary>
    [Check]
    public void TheUpdatePageSaysWhatItsRowDoes()
    {
        Expect.Equal("update_open_page", UpdateRules.UpdateRow(ReleaseCheck.UpdateKind.Page, downloading: false, ready: false));
        Expect.Equal("update_download", UpdateRules.UpdateRow(ReleaseCheck.UpdateKind.Install, downloading: false, ready: false));
        Expect.Equal("update_cancel", UpdateRules.UpdateRow(ReleaseCheck.UpdateKind.Restart, downloading: true, ready: true));
        Expect.Equal("update_install", UpdateRules.UpdateRow(ReleaseCheck.UpdateKind.Install, downloading: false, ready: true));
        Expect.Equal("update_restart", UpdateRules.UpdateRow(ReleaseCheck.UpdateKind.Restart, downloading: false, ready: true));
        Expect.Equal("update_installing", UpdateRules.UpdateStatus(null, installing: true, failed: true));
        Expect.Equal("update_checking", UpdateRules.UpdateStatus(1, installing: false, failed: false));
        Expect.Equal(null, UpdateRules.UpdateStatus(0.42, installing: false, failed: true));
        Expect.Equal(42, UpdateRules.Percent(0.429));
        Expect.Equal(0, UpdateRules.Percent(-0.1));
        Expect.Equal(100, UpdateRules.Percent(1.5));
        Expect.Equal("update_failed", UpdateRules.UpdateStatus(null, installing: false, failed: true));
        Expect.Equal("update_install_failed", UpdateRules.UpdateStatus(null, installing: false, failed: true, installFailed: true));
        Expect.Equal(null, UpdateRules.UpdateStatus(null, installing: false, failed: false));
    }

    /// <summary>Text the release key signed with openssl, as the release workflow signs a manifest: <c>openssl dgst -sha256 -sign</c>.</summary>
    private const string SignedText = "SuperMetroid Rebirth update check";

    private const string Signature = "Ovmh33vBxCToMx1/22C5Dc9a+F/meYc9HknyWzPOj7qTXR8xaytSXp9F3ShQAbUy3zqvtmf0desk/CQer6Bkt6QDLC+O/K3aSv5IVZtWUELQ99/macF5pqwt1kAooJnQ5eEe1F0z8gV426lZx38wSUWs87pK8N/NZ376ujfINeiZxgqiOba7RuP6xdV/Jd2iQnNKQR9glODE5ESRTC5kNX5TwG3Ll4A2s6uh9Uy1YRJnNMYq+btecaA+eqa5WPGS5XvizSZCE6ctEDPdkTDWidrqF6SJ4cAT4nWbvq3FdP+qPalKwEIaV0MZE/eia2fM2KPCINDSOTQKG2Q3P64osHZ++igLAzha+90xHyI/GHrWbCz53O8dEMrAr0r5H9dHLMEZpXS6kKGqJF/mzw7dIHvHme6yCCjgSSmdn1gbH3uMlZ4M/OUhYmAdXOQIrZCHwHdKyMBmAJa7Fcu+i+QlZw825qw2JTwEfpav6m+ruMGo8sAZGIKahUHkc+zjxreGnNiseB6hPx+u/99EOT4UzrpQB+ALe7BrBMDPYNar8htYU4WmvcV4Q1cYt5EWejlbOCyxa85Eqq/GX+omMs306HjhJ5FzhmFXllQoh+gwqdpiz6fpGJZ1CwCYFGmTYcYkNOfYLa11ni6+I4FYW9a+28rlSP5A/vere7tTEy7EjUI=";

    /// <summary>The release key's signature, as openssl writes it, is the key's to the game; the text changed, or another signature, is not.</summary>
    [Check]
    public void OnlyTheReleaseKeysSignatureOfTheVeryTextIsTaken()
    {
        byte[] text = System.Text.Encoding.UTF8.GetBytes(SignedText);
        byte[] signature = Convert.FromBase64String(Signature);
        Expect.True(ReleaseCheck.Signed(text, signature));
        Expect.False(ReleaseCheck.Signed(System.Text.Encoding.UTF8.GetBytes(SignedText + "!"), signature));
        signature[^1] ^= 1;
        Expect.False(ReleaseCheck.Signed(text, signature));
    }

    /// <summary>The same text signed with the spare release key, as the workflow signs once the first key is lost or leaked.</summary>
    private const string SpareSignature = "Kqs0Paq8t4MWhGesiLjn6yvdbMjtZOc+z/Q3sGk1JvoK2KFb7uVcOzGPt+Mdv7bAOoxAhWfZdu8EHnqql+bnHn2ME9fpiPU1qRav7vgrlfBShXjMnv/utSHf/1Fo1WhLLmXqcZda4BMhzs1JswlxklL8riTkPXpBVidN04sYPsF3LDHNX/clvf9RPwtE46fKO7QgeUZGOu3rpCJCRzLyceUNML3ObjCC+QurgXEwqYabSXPkkrLb6l+vmMZHwX7lcykm3uluZ9ljKSRavASpnIA9eMT9RL1YmUmAXOPvgrDWtSjT2IP0h/J78p6jUqXGN1UTCypjAUczqCr7Ik6gs+wprOj4wS50lZazD+d/vSrBq4L1euhdiu0WsCWi2f1wEiLIY23bea95bp0gLvlPZdnoU39tnY238yDH07kXOCEh4wypzo877VXfS9+KIyVU4rxeuBbCHZefSTLlKMYK+pZ6ntyWCbmosAdBsABWywnpsX3org7kPLR5oj9Mtd4b1lIZI0I46VbMMLb1ntOLDwwjOYPwtumjLD/ri0VXGf5VGmaS9SEDMo3FmKeZnypbJkToRULySozPSC06QXg0K9ZrCJFK5AhvHW8wQnQu7teP5TGVceBbza5xK84GhKcwQhfJIhM8ZC6uY5QeSZh3f8ZHQHvWzy1QmJvtZ5/vG2k=";

    /// <summary>The same text signed with a key the game does not trust.</summary>
    private const string StrangerSignature = "Qp+SXHv8u6NQ3XxQYVnd5SYAyW2UHCad1SoqqP9otfS1MUmLBM25OLwp545pDGp9QaUpZAYJWlYTFVmzNTgCpHBj/1lqFelq0kKbCbSfQhvxNht2JLAnpLIsd3E3pfzMGQ3TDQGeR8rOq0T9v0BsGtAhAhgjyJtKG0HgBKtDOBwkVms8L5/DmUKUBbVa1IIS527JKBTM6T+FCE7G21WtwNirSSEFDz1sf+hr3tJ35fhUqYEoiQZerRN/nTVU9AM8YhPyOP2ekbJGhUQuxNDWW/Y6vu1u3AnVD+0EMlctXp+iXhjwlvZSx5cY5S4He50RMZTouuWL2T7krn93295YUQ==";

    /// <summary>The spare release key's signature is taken as the first key's is; a key the game does not hold is not.</summary>
    [Check]
    public void TheSpareKeysSignatureIsTakenAndAStrangersIsNot()
    {
        byte[] text = System.Text.Encoding.UTF8.GetBytes(SignedText);
        Expect.True(ReleaseCheck.Signed(text, Convert.FromBase64String(SpareSignature)));
        Expect.False(ReleaseCheck.Signed(System.Text.Encoding.UTF8.GetBytes(SignedText + "!"), Convert.FromBase64String(SpareSignature)));
        Expect.False(ReleaseCheck.Signed(text, Convert.FromBase64String(StrangerSignature)));
    }
}
