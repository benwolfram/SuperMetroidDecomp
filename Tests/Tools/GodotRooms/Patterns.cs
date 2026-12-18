using System.Text;

namespace GodotRooms;

/// <summary>Text made into a pattern that matches it alone.</summary>
internal static class Patterns
{
    /// <summary>
    /// <paramref name="text"/> with every character a pattern could read as more than itself escaped by a backslash,
    /// braces among them, so that a part filled in by code, "{...}", is found in it as "\{...\}".
    /// </summary>
    public static string Escape(string text)
    {
        const string special = "()[]{}?*+-|^$\\.&~# \t\n\r\v\f";
        var escaped = new StringBuilder();
        foreach (char character in text)
        {
            if (special.Contains(character))
                escaped.Append('\\');
            escaped.Append(character);
        }
        return escaped.ToString();
    }
}
