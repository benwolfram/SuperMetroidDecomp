using System.Text.RegularExpressions;
using Godot;

namespace Engine.Content;

/// <summary>
/// A version as NuGet writes one (#4860): up to four numbers, the missing ones 0, and after a '-' a pre-release label of
/// parts between '.', ordered as NuGet orders them: by the numbers, then a version with a label before the same one
/// without, labels by their parts in turn (numbers by value and before words, words by letter whatever their case), the
/// shorter first where one begins the other. What follows a '+' is the build's and changes nothing of the order.
/// </summary>
public sealed partial record NuGetVersion : IComparable<NuGetVersion>
{
    /// <summary>The project setting a release's build carries its version in, stamped by the release (Tools/Release).</summary>
    public const string VersionSetting = "application/config/version";

    private readonly int[] _numbers;
    private readonly string[] _label;

    private NuGetVersion(string text, int[] numbers, string[] label) => (Text, _numbers, _label) = (text, numbers, label);

    /// <summary>The version as it was written.</summary>
    public string Text { get; }

    /// <summary>Its first number.</summary>
    public int Major => _numbers[0];

    /// <summary>Its second number.</summary>
    public int Minor => _numbers[1];

    /// <summary>Whether it has a pre-release label.</summary>
    public bool IsPreRelease => _label.Length > 0;

    /// <summary>The version written as <paramref name="text"/>.</summary>
    /// <exception cref="FormatException">It is not a version.</exception>
    public static NuGetVersion Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Match match = Written().Match(text.Trim());
        if (!match.Success)
            throw new FormatException($"\"{text}\" is not a version: numbers between '.', up to four, then a '-' and a label if it has one.");
        int[] numbers = [.. Enumerable.Range(1, 4).Select(group => match.Groups[group].Success ? int.Parse(match.Groups[group].Value) : 0)];
        string[] label = match.Groups[5].Success ? match.Groups[5].Value.Split('.') : [];
        return new NuGetVersion(text.Trim(), numbers, label);
    }

    /// <summary>
    /// The version the running game was built as, stamped into its project settings by its release; null for a build with
    /// none, a developer's, which takes every range in.
    /// </summary>
    /// <exception cref="FormatException">The stamped version is not a version.</exception>
    public static NuGetVersion? Running()
    {
        string running = ProjectSettings.GetSetting(VersionSetting, "").AsString();
        return running.Length == 0 ? null : Parse(running);
    }

    /// <inheritdoc/>
    public int CompareTo(NuGetVersion? other)
    {
        if (other is null)
            return 1;
        for (int at = 0; at < 4; at++)
        {
            if (_numbers[at] != other._numbers[at])
                return _numbers[at].CompareTo(other._numbers[at]);
        }

        // A version with a label comes before the same one without.
        if (_label.Length == 0 || other._label.Length == 0)
            return (_label.Length == 0 ? 1 : 0) - (other._label.Length == 0 ? 1 : 0);
        for (int at = 0; at < Math.Min(_label.Length, other._label.Length); at++)
        {
            int order = ComparePart(_label[at], other._label[at]);
            if (order != 0)
                return order;
        }

        return _label.Length.CompareTo(other._label.Length);
    }

    /// <summary>Whether this version comes after <paramref name="other"/>.</summary>
    public bool IsAfter(NuGetVersion other) => CompareTo(other) > 0;

    /// <summary>The same version, for <paramref name="other"/> written either way: <c>1.5</c> is <c>1.5.0</c>.</summary>
    public bool Equals(NuGetVersion? other) => other is not null && CompareTo(other) == 0;

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(_numbers[0], _numbers[1], _numbers[2], _numbers[3], _label.Length);

    /// <inheritdoc/>
    public override string ToString() => Text;

    /// <summary>The order of two parts of a label: numbers by value and before words, words by letter whatever their case.</summary>
    private static int ComparePart(string one, string other)
    {
        bool oneNumber = int.TryParse(one, out int oneValue), otherNumber = int.TryParse(other, out int otherValue);
        return (oneNumber, otherNumber) switch
        {
            (true, true) => oneValue.CompareTo(otherValue),
            (true, false) => -1,
            (false, true) => 1,
            _ => string.Compare(one, other, StringComparison.OrdinalIgnoreCase),
        };
    }

    [GeneratedRegex(@"^(\d+)(?:\.(\d+))?(?:\.(\d+))?(?:\.(\d+))?(?:-([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+[0-9A-Za-z.-]+)?$")]
    private static partial Regex Written();
}

/// <summary>
/// A range of versions as NuGet writes one (#4860): a version alone (<c>1.5.0</c>), that one and every later one; or
/// between brackets, a square one taking its end in and a round one leaving it out, a version at either end or both, the
/// missing end unbounded (<c>[1.5.0, 2.0.0)</c>, <c>(, 2.0.0]</c>); or one version between square brackets alone
/// (<c>[1.5.0]</c>), that one.
/// </summary>
public sealed record VersionRange
{
    private VersionRange(string text, NuGetVersion? low, bool lowIn, NuGetVersion? high, bool highIn) =>
        (Text, Low, LowIn, High, HighIn) = (text, low, lowIn, high, highIn);

    /// <summary>The range as it was written.</summary>
    public string Text { get; }

    /// <summary>Its lowest version; none where it has no lowest.</summary>
    public NuGetVersion? Low { get; }

    /// <summary>Whether its lowest version is in it.</summary>
    public bool LowIn { get; }

    /// <summary>Its highest version; none where it has no highest.</summary>
    public NuGetVersion? High { get; }

    /// <summary>Whether its highest version is in it.</summary>
    public bool HighIn { get; }

    /// <summary>The range written as <paramref name="text"/>.</summary>
    /// <exception cref="FormatException">It is not a range.</exception>
    public static VersionRange Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        string range = text.Trim();
        if (range.Length == 0)
            throw new FormatException("A range of versions is written, not left empty.");
        if (range[0] is not ('[' or '('))
            return new VersionRange(range, NuGetVersion.Parse(range), true, null, false);
        if (range[^1] is not (']' or ')'))
            throw new FormatException($"\"{text}\" opens a bracket it does not close.");
        bool lowIn = range[0] == '[', highIn = range[^1] == ']';
        string[] ends = range[1..^1].Split(',');
        if (ends.Length == 1)
        {
            if (!lowIn || !highIn)
                throw new FormatException($"\"{text}\" gives one version, which is written between square brackets.");
            NuGetVersion only = NuGetVersion.Parse(ends[0]);
            return new VersionRange(range, only, true, only, true);
        }

        if (ends.Length != 2)
            throw new FormatException($"\"{text}\" gives more than two ends.");
        NuGetVersion? low = ends[0].Trim().Length == 0 ? null : NuGetVersion.Parse(ends[0]);
        NuGetVersion? high = ends[1].Trim().Length == 0 ? null : NuGetVersion.Parse(ends[1]);
        if (low is null && high is null)
            throw new FormatException($"\"{text}\" gives neither end.");
        if (low is not null && high is not null && (low.IsAfter(high) || (low.Equals(high) && !(lowIn && highIn))))
            throw new FormatException($"\"{text}\" holds no version.");
        return new VersionRange(range, low, lowIn, high, highIn);
    }

    /// <summary>Whether <paramref name="version"/> is in the range; a build with no version, a developer's, is in every one.</summary>
    public bool Takes(NuGetVersion? version)
    {
        if (version is null)
            return true;
        int fromLow = Low is null ? 1 : version.CompareTo(Low), fromHigh = High is null ? -1 : version.CompareTo(High);
        return (fromLow > 0 || (fromLow == 0 && LowIn)) && (fromHigh < 0 || (fromHigh == 0 && HighIn));
    }

    /// <inheritdoc/>
    public override string ToString() => Text;
}
