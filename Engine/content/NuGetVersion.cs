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
    /// none, a developer's.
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
