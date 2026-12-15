namespace Rebirth.Values;

/// <summary>Where a new game begins once the options' START GAME has begun it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class NewGameData
{
    /// <summary>
    /// Whether it begins in Samus's gunship at the Landing Site, with no opening and no Ceres: the game is saved there
    /// at once, its map is shown, and it is taken up from the gunship as a game saved there is. False, as the cartridge
    /// writes it: the opening plays and she comes down Ceres's elevator, as the options' START GAME (<c>$82:EEB4</c>)
    /// gives a slot with no game saved the opening's game state.
    /// </summary>
    public bool BeginsAtGunship { get; set; }
}
