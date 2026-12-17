namespace Rebirth.Values;

/// <summary>The colours of a message's band on the visor: what its words are drawn in, which its glass turns to the visor's, and the visor's own light, each as red, green and blue from nought to one.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class VisorBandColoursData
{
    /// <summary>The colour of a title and a notice's words, and of the arrow before an answer: the pause screen's lit labels' amber, which the glass shows brightest.</summary>
    public string Title { get; set; } = "";

    /// <summary>The colour of the rule over the description: the pause screen's panels' grey, which the glass shows dim.</summary>
    public string Rule { get; set; } = "";

    /// <summary>The colour of an answer not chosen, as red, green and blue from nought to one.</summary>
    public List<double> Unchosen { get; set; } = [];

    /// <summary>The visor's brightest light: a title, the cursor, its edge's running light, and its line and dot as it opens and closes.</summary>
    public List<double> Brightest { get; set; } = [];

    /// <summary>The visor's light: the words, their glow and the band's edge.</summary>
    public List<double> Light { get; set; } = [];

    /// <summary>The visor's dim light, the rule, at the grey's level.</summary>
    public List<double> Dim { get; set; } = [];

    /// <summary>The tint of the afterglow the words leave as it closes.</summary>
    public List<double> Ghost { get; set; } = [];

    /// <summary>The glass behind the words.</summary>
    public List<double> Glass { get; set; } = [];

    /// <summary>The faint bar rolling down behind the words.</summary>
    public List<double> Roll { get; set; } = [];

    /// <summary>The glass's faint grain.</summary>
    public List<double> Grain { get; set; } = [];

    /// <summary>A notice's orange glass: its light's green, its green again and its red, each taken so much of.</summary>
    public List<double> Orange { get; set; } = [];
}
