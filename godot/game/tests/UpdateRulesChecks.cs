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
}
