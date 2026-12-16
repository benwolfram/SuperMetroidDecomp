; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
RM0001 | Mods | Error | A member marked for mods has a type that does not cross to their code
RM0002 | Mods | Error | A member marked for mods has no summary
RM0003 | Mods | Error | A member marked for mods has a parameter with no comment
RM0004 | Mods | Error | A member marked for mods has a result with no comment
RM0005 | Mods | Error | Something mods reach has no comment
RM0006 | Mods | Error | A data file's form does not say where it lies
RM0007 | Mods | Error | A data class is neither told of nor said to be none of a mod's
RM0008 | Mods | Error | A list of names is neither told of nor said to be none of a mod's
RM0009 | Mods | Error | The comments of the shared core are not given to the generator
