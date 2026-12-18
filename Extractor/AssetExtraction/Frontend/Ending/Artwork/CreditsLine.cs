using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>One staff-credit line as the cartridge draws it.</summary>
/// <param name="Role">The line's role, which sets its font and where it lies on the roll.</param>
/// <param name="Text">The line's text.</param>
/// <param name="Column">The zero-based column of the 32-tile row its first character is drawn at.</param>
/// <param name="Palette">The colour variant its glyphs are drawn in.</param>
internal sealed partial record CreditsLine(CreditsLineDefinition Role, string Text, int Column, int Palette);
