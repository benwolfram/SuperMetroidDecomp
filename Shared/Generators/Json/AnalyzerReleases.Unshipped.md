; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
RJ0001 | Json | Error | A [JsonSerializable] class, or a type it is in, is not partial
RJ0002 | Json | Error | A serialized property is of a type the generator does not write
RJ0003 | Json | Error | A serialized property is init-only
RJ0004 | Json | Error | A [JsonSerializable] class is generic
RJ0005 | Json | Error | A [JsonLine] class derives another serializable class
