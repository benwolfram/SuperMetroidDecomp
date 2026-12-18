namespace SuperMetroid.AssetExtraction.Cartridge;

/// <summary>
/// The file given as the cartridge is not the supported one (<see cref="SupportedCartridge"/>): not a 3 MiB image, or
/// another revision, a PAL image or a modified ROM. Its message is written for whoever chose the file, in English; why it was refused is told apart (<see cref="Why"/>). Rebirth's
/// asset program tells it apart from other failures (#4672), so the game can ask for another file.
/// </summary>
public sealed partial class UnsupportedCartridgeException(UnsupportedCartridgeException.Reason why, string message) : Exception(message)
{
    /// <summary>Why a file is not the supported cartridge.</summary>
    public enum Reason
    {
        /// <summary>It is not a 3 MiB image, with or without a copier's header.</summary>
        Size,

        /// <summary>It is a 3 MiB image of another revision, a PAL image or a modified ROM.</summary>
        Revision,
    }

    /// <summary>Why the file is not the supported cartridge: the game says it to the player in their language (#4834).</summary>
    public Reason Why { get; } = why;
}
