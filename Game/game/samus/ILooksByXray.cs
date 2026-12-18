namespace Game;

/// <summary>One who may look by an X-ray scope: what shows them asks after it.</summary>
public interface ILooksByXray
{
    /// <summary>Whether their scope is open.</summary>
    bool XrayIsOpen { get; }
}
