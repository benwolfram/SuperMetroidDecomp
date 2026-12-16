# Writes what makers of mods read of what the game offers their code (docs/mod-api): the reference, the types for Luau's
# own checker and editors, and the whole in no language's terms. All three are written by the compiler from what the game's
# classes mark for mods (core/Rebirth.Mods.Generator) and are taken here from the project as it was last built.
# Usage: pwsh -File tools/mod-api.ps1 [-Check]
#   -Check writes nothing, and ends with 1 where a document is not as the project has it.
param([switch]$Check)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
try {
    $root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
    # A copy is read, so that the project can be built while this holds it.
    $copy = Join-Path ([IO.Path]::GetTempPath()) "mod-api-$PID.dll"
    Copy-Item (Join-Path $root 'godot/.godot/mono/temp/bin/Debug/Engine.dll') $copy
    $api = [Reflection.Assembly]::LoadFrom($copy).GetType('Engine.Mods.ModApi', $true)
    $folder = Join-Path $root 'docs/mod-api'
    [void](New-Item -ItemType Directory -Force $folder)
    $stale = 0
    foreach ($document in @(@('Reference', 'reference.md'), @('LuauTypes', 'rebirth.d.luau'), @('Description', 'api.json'))) {
        $text = [string]$api.GetField($document[0]).GetRawConstantValue()
        $file = Join-Path $folder $document[1]
        $held = if (Test-Path $file) { (Get-Content -Raw $file) -replace "`r`n", "`n" } else { '' }
        if ($held -ceq $text) { continue }
        $stale++
        if ($Check) { Write-Output "$file is not as the project has it: run tools/mod-api.ps1." }
        else { [IO.File]::WriteAllText($file, $text); Write-Output "Wrote $file." }
    }
    if ($Check -and $stale -gt 0) { exit 1 }
    exit 0
}
catch {
    [Console]::Error.WriteLine($_.Exception.ToString())
    exit 2
}
