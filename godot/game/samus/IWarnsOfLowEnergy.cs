namespace Game;

/// <summary>One who sounds a warning while their energy is low.</summary>
public interface IWarnsOfLowEnergy
{
    /// <summary>Turns the warning off.</summary>
    void SilenceLowEnergyWarning();
}
