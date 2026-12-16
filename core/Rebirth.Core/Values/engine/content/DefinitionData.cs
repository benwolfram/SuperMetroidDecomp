namespace Rebirth.Values;

/// <summary>
/// What every definition says, whatever it defines (#4975): the scene a thing made from it is made from. The rest of the
/// file is the values of the thing's own class, which reads them itself.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class DefinitionData
{
    /// <summary>The scene, a path of the project's: one of the kinds of thing the game has.</summary>
    public string? Scene { get; set; }
}
