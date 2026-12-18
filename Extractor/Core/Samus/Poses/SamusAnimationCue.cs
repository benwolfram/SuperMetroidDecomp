namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// The cue that closes a run of delays in a Samus animation: where the animation goes next, or which
/// transitional pose it publishes. Each kind is its own record; the animation acts on the kind.
/// </summary>
internal abstract partial record SamusAnimationCue : SamusPoseAnimationStep
{
    /// <summary>Allows only the cues of this namespace's records (#2553).</summary>
    private protected SamusAnimationCue()
    {
    }

    /// <summary>
    /// Whether the animation can go on from the cue to the frame after it, the first frame of the next segment: a hold, the
    /// breathing's low-energy continuation and the drained fall's handover do. Every other cue moves the animation itself
    /// or ends it, and a frame after one of them is no step of the animation
    /// (<c>Compatibility.FramesBeyondAnimation&lt;TAnimation, TFrame, TPlace, TStep&gt;</c>).
    /// </summary>
    internal virtual bool ContinuesToNextSegment => false;
}
