namespace Game;

/// <summary>One who takes things in their hand to use: what shows them asks what is chosen.</summary>
public interface IHoldsItems
{
    /// <summary>What is in their hand, by name; empty for nothing.</summary>
    string Selected { get; }

    /// <summary>What is shown as chosen, in their hand or not yet.</summary>
    string ShownSelected { get; }

    /// <summary>What they can take in their hand, in the order the choice goes round it, with what each fires.</summary>
    IReadOnlyDictionary<string, HandItemData> HandItems { get; }

    /// <summary>Puts <paramref name="item"/> in their hand; empty for nothing.</summary>
    void Select(string item);
}
