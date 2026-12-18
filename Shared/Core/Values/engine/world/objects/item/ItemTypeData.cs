namespace Rebirth.Values;

/// <summary>A kind of item: what it grants, and how it is shown and announced.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ItemTypeData
{
    /// <summary>The scene a thing placed by this file is made from (<see cref="DefinitionData"/>); none for values no thing is placed by.</summary>
    public string? Scene { get; set; }

    /// <summary>Its name.</summary>
    public string Name { get; set; } = "";

    /// <summary>The equipment it grants.</summary>
    public string? GrantsEquipment { get; set; }

    /// <summary>The amount whose capacity it raises.</summary>
    public string? Expands { get; set; }

    /// <summary>How far it raises the capacity.</summary>
    public int? ExpandsBy { get; set; }

    /// <summary>How much of the amount it gives; what it raises the capacity by when not given.</summary>
    public int? Adds { get; set; }

    /// <summary>Whether it fills the amount.</summary>
    public bool? Fills { get; set; }

    /// <summary>The equipment it switches off.</summary>
    public List<string>? SwitchesOff { get; set; }

    /// <summary>The message it shows.</summary>
    public string? Message { get; set; }

    /// <summary>Its picture.</summary>
    public string? Picture { get; set; }

    /// <summary>Its timeline.</summary>
    public string? Timeline { get; set; }

    /// <summary>Its fanfare.</summary>
    public string? Fanfare { get; set; }

    /// <summary>How many updates its message is held.</summary>
    public int? MessageHoldUpdates { get; set; }

    /// <summary>Its sound.</summary>
    public string? Sound { get; set; }

    /// <summary>How it is heard when held in a shell; as anywhere else when not given.</summary>
    public ItemInShellData? InShell { get; set; }

    /// <summary>The kinds of hit that strike it.</summary>
    public List<string>? StruckBy { get; set; }
}
