using System.Globalization;
using System.Text.RegularExpressions;
using Rebirth.Scripting;

namespace Engine.Content;

/// <summary>
/// What went wrong in a mod, for the player to be told (#4974): the mod, the place in its files where there is one, and
/// what was wrong there. Play never goes on past one.
/// </summary>
/// <param name="Mod">The mod's id.</param>
/// <param name="Name">The mod's name.</param>
/// <param name="Version">The mod's version.</param>
/// <param name="File">The file of it that is wrong, by its path in the mod; null where no one file is.</param>
/// <param name="Line">The line of the file, counting from 1; 0 for the file as a whole.</param>
/// <param name="Problem">What is wrong, as the failure says it; null where <paramref name="Words"/> says it.</param>
/// <param name="Words">The name, among the game's words, of what is wrong, with what its places hold; null where the failure's own words say it.</param>
public sealed partial record ModFailure(
    string Mod, string Name, string Version, string? File, int Line, string? Problem, (string Name, (string, string)[] Given)? Words = null)
{
    /// <summary>
    /// The failure <paramref name="exception"/> is of one of <paramref name="mods"/>: of a value in its files, of its code,
    /// or of the mod as a whole; or of a file that <paramref name="content"/> reads from one, where the failure says no more
    /// than which file. Null for a failure of the game's own.
    /// </summary>
    public static ModFailure? Of(Exception exception, InstalledMods mods, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentNullException.ThrowIfNull(mods);
        ArgumentNullException.ThrowIfNull(content);
        for (Exception? each = exception; each is not null; each = each.InnerException)
        {
            switch (each)
            {
                case ModException whole:
                    return whole.Failure;
                case ContentException { InMod: { } place } wrong:
                    return At(mods, place.Folder, place.File, place.Line, wrong.Problem);
                case ModCodeException code:
                    Match at = CodePlace().Match(code.Problem);
                    return at.Success
                        ? At(mods, code.Mod, at.Groups[1].Value, int.Parse(at.Groups[2].Value, CultureInfo.InvariantCulture), at.Groups[3].Value)
                        : At(mods, code.Mod, null, 0, code.Problem);
            }
        }

        for (Exception? each = exception; each is not null; each = each.InnerException)
        {
            if (each is ContentException wrong && content.LaidFolderOf(wrong.File) is { } folder)
                return At(mods, folder, wrong.File, 0, wrong.Problem);
        }

        return null;
    }

    /// <summary>Whether <paramref name="other"/> is the same failure of the same mod: the words' places compared by what they hold.</summary>
    public bool Equals(ModFailure? other) =>
        other is not null && (Mod, Name, Version, File, Line, Problem) == (other.Mod, other.Name, other.Version, other.File, other.Line, other.Problem)
        && Words?.Name == other.Words?.Name && (Words?.Given ?? []).SequenceEqual(other.Words?.Given ?? []);

    public override int GetHashCode() => HashCode.Combine(Mod, Version, File, Line, Problem, Words?.Name);

    private static ModFailure? At(InstalledMods mods, string folder, string? file, int line, string problem) =>
        mods.HolderOf(folder) is var (mod, within)
            ? new(mod.Id, mod.Manifest.Name, mod.Manifest.Version, file is null ? null : within + file, line, problem)
            : null;

    /// <summary>A file and line as an error in code begins with.</summary>
    [GeneratedRegex(@"^([^:\n]+):(\d+): (.*)$", RegexOptions.Singleline)]
    private static partial Regex CodePlace();
}

/// <summary>A mod that cannot be played with as it is, whatever its files hold: it lacks what it needs.</summary>
public sealed class ModException(ModFailure failure) : Exception($"{failure.Name} {failure.Version}: {failure.Words?.Name} {string.Join(", ", (failure.Words?.Given ?? []).Select(given => given.Item2))}")
{
    /// <summary>What is wrong with it.</summary>
    public ModFailure Failure { get; } = failure;
}
