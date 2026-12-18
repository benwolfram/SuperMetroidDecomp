namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>The shape of the cutscene baby Metroid's first image and death fade, apart from its health and pulse palettes.</summary>
public static partial class BabyMetroidCutsceneColorFormat
{

    /// <summary>The colours of the initial image, filling the Baby's colour set after its transparent first colour.</summary>
    public const int InitialColorCount = 15;

    /// <summary>The colours each fade image rewrites, the Baby's colours one through fourteen; the initial black colour fifteen is not rewritten by the fade.</summary>
    public const int FadeColorCount = 14;
}
