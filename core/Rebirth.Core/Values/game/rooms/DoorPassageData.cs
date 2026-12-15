namespace Rebirth.Values;

/// <summary>
/// The pace of the passage through every door: how far its scroll moves the view an update, and how many parts its fades
/// out and in change the colours in. What it plays as is the cartridge's, at whatever pace this gives.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorPassageData
{
    /// <summary>
    /// How far the view moves on each update of the scroll, in pixels: the cartridge's 4 ($80:AE9D). It divides 32, so
    /// that the scroll's steps fill a screen across and the play area down. The scroll takes as many updates as that
    /// many steps make, and Samus is carried through the doorway that much faster, each door's own step being written
    /// for the cartridge's 4.
    /// </summary>
    public int ScrollStep { get; set; } = 4;

    /// <summary>
    /// The parts a door's fade out and its fade in change the colours in: the cartridge's 12 ($82:D962). A fade takes a
    /// step an update through its parts and one more, and completes on the update after.
    /// </summary>
    public int FadeParts { get; set; } = 12;
}
