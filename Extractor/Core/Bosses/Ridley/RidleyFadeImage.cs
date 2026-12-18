namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>One image of one of the Ridley encounters' authored colour runs (#2316).</summary>
public readonly partial record struct RidleyFadeImage
{
    /// <summary>The image at <paramref name="step"/> of <paramref name="fade"/>.</summary>
    internal RidleyFadeImage(RidleyFade fade, int step)
    {
        Fade = fade;
        Step = step;
    }

    /// <summary>The run the image belongs to.</summary>
    public RidleyFade Fade { get; }

    /// <summary>The image's place in its run, from zero: the step of its extracted shade.</summary>
    public int Step { get; }

    /// <inheritdoc/>
    public override string ToString() => $"{Fade} {Step}";
}
