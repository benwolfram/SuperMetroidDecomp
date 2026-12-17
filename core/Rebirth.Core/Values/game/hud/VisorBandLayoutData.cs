namespace Rebirth.Values;

/// <summary>Where a message's band on the visor lays what it holds, in pixels.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class VisorBandLayoutData
{
    /// <summary>How far its edges lie past what it holds, above and below.</summary>
    public int Pad { get; set; }

    /// <summary>How large the frame about an item's picture is.</summary>
    public int FrameSize { get; set; }

    /// <summary>How far the words lie from the frame.</summary>
    public int FrameGap { get; set; }

    /// <summary>How far it keeps from the HUD above it and the foot of the screen.</summary>
    public int Inset { get; set; }

    /// <summary>How far under the title how the item is used begins.</summary>
    public int TitleGap { get; set; }

    /// <summary>How far apart its large letters' lines lie.</summary>
    public int UseGap { get; set; }

    /// <summary>How far under the last large line the rule lies.</summary>
    public int RuleAbove { get; set; }

    /// <summary>How far under the rule the description begins.</summary>
    public int RuleGap { get; set; }

    /// <summary>How much further apart two of the description's paragraphs lie.</summary>
    public int DescriptionGap { get; set; }

    /// <summary>How wide a space is between the description's small words.</summary>
    public int SmallSpace { get; set; }

    /// <summary>How far apart the description's lines lie.</summary>
    public int SmallLineGap { get; set; }

    /// <summary>How far past its edges its light and its curve reach.</summary>
    public int Reach { get; set; }

    /// <summary>How far its edges lie past what it holds, as its shader draws them.</summary>
    public int EdgeOut { get; set; }

    /// <summary>How wide the words' column is: a column and the item's frame fit on the standard screen with an edge.</summary>
    public int WordsWidth { get; set; }
}
