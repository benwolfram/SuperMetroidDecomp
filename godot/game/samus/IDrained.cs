namespace Game;

/// <summary>One whose life may be drained out of them, by a Metroid or a beam: what drains them has them show it, and lets them go.</summary>
public interface IDrained
{
    /// <summary>What a drain is lessened by: what they wear against it, 1 for nothing.</summary>
    int SuitDivisor { get; }

    /// <summary>Whether what drains them keeps their scope from them.</summary>
    bool ScopeWithheld { set; }

    /// <summary>Has them flash as they are drained, or ends it.</summary>
    void SetDrainFlash(bool held);

    /// <summary>Takes one of what they carry, whether any is left or not.</summary>
    void LoseOneToDrain(string amount);

    /// <summary>Holds them in a beam, able to stand afterwards or not.</summary>
    void PinInBeam(bool canStand);

    /// <summary>Lets them fall on their knees, able to stand afterwards or not.</summary>
    void LetFallDrained(bool canStand);
}
