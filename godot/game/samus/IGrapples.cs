namespace Game;

/// <summary>One who may have a grapple line out: what holds them, or what they hold to, asks after it.</summary>
public interface IGrapples
{
    /// <summary>Whether a line of theirs is out.</summary>
    bool LineIsOut { get; }

    /// <summary>Whether a line of theirs holds to something.</summary>
    bool LineHolds { get; }

    /// <summary>Has their line drop them, whether one is out or none: on their next update it ends, and they are stood where they are.</summary>
    void DropFromLine();
}
