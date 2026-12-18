namespace Game;

/// <summary>One whose shots and charge end as a ride takes them, as an elevator's does.</summary>
public interface ISettlesForARide
{
    /// <summary>Has each of their shots' places keep what is left of what held it.</summary>
    void KeepWhatShotPlacesHold();

    /// <summary>Throws a charge held away.</summary>
    void ForgetCharge();

    /// <summary>Ends the glow a shot lit on them where it stands.</summary>
    void EndShotGlow();
}
