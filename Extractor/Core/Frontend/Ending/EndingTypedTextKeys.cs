namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>
/// The written key of each <see cref="EndingTypedText"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class EndingTypedTextKeys
{
    /// <summary>Each EndingTypedText member's written key.</summary>
    internal static WrittenKeys<EndingTypedText> Written { get; } = new(new Dictionary<EndingTypedText, string>
    {
        [EndingTypedText.OperationWas] = "OperationWas",
        [EndingTypedText.CompletedSuccessfully] = "CompletedSuccessfully",
        [EndingTypedText.ClearTime] = "ClearTime",
    });
}
