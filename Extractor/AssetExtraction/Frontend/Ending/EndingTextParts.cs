using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>The ending's text as the cartridge holds it: the panels drawn into the sheets and the text the game types.</summary>
/// <param name="Panels">The result credits, copyright and Japanese subtitle panels.</param>
/// <param name="Typewriter">The item percentage's labels and the final message the game types.</param>
internal sealed partial record EndingTextParts(EndingTextPresentation Panels, EndingTypewriterText Typewriter);
