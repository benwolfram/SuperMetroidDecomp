using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Where on the cartridge, and how, Samus's glitch paths read past their data: extraction's private knowledge, which it
/// decodes once into the Samus overread services (#1474).
/// </summary>
internal static partial class SamusOverreadSourceDefinitions
{
    /// <summary>$91:B010: the table of each pose's animation program, a bank-$91 word per pose number.</summary>
    internal const int SamusAnimationProgramTable = 0x91b010;

    /// <summary>Bank $91, which holds the animation programs the table's words name.</summary>
    internal const int SamusAnimationProgramBank = 0x910000;

    /// <summary>
    /// The lowest animation program byte the interpreter takes as an instruction (#1535); every byte below it is a delay.
    /// An instruction's low four bits select its handler, whatever its high bits.
    /// </summary>
    internal const int FirstAnimationInstructionByte = 0x80;
}
