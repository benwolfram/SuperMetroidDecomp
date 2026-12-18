namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The Baby Metroid's health and waits through Mother Brain's last fight (#2216): its health as it arrives, through the
/// final charge and for the last volley, and how long each of its waits lasts, in the updates it lasts, its last being the
/// update it runs out on (#2311).
/// </summary>
internal static partial class BabyMetroidCutsceneDefinitions
{
    /// <summary>The Baby's health as it arrives; Mother Brain's onion rings wear it down while it shields Samus.</summary>
    internal const int ArrivalHealth = 3200;

    /// <summary>The updates between the images of the Baby's fade to black.</summary>
    internal const int FadeToBlackStepUpdates = 9;
}
