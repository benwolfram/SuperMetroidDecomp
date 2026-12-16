# Writes the reference of what mods reach (docs/mod-api) from the project as it was last built. Every build runs it
# (godot/Engine.csproj), so it is never run by hand. The documents are made by the compiler (core/Rebirth.Mods.Generator)
# of the game's own classes and their comments, and the build fails on anything a mod reaches that has none.
# Usage: pwsh -File tools/mod-api.ps1 [-Assembly <Engine.dll>]
param([string]$Assembly = (Join-Path $PSScriptRoot '../godot/.godot/mono/temp/bin/Debug/Engine.dll'))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
try {
    # A copy is read, so that the project can be built while this holds it.
    $copy = Join-Path ([IO.Path]::GetTempPath()) "mod-api-$PID.dll"
    Copy-Item $Assembly $copy
    $documents = [Reflection.Assembly]::LoadFrom($copy).GetType('Engine.Mods.ModApi', $true).GetMethod('Documents').Invoke($null, @())
    $folder = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../docs/mod-api'))
    [void](New-Item -ItemType Directory -Force $folder)
    foreach ($name in $documents.Keys) {
        $file = Join-Path $folder $name
        $held = if (Test-Path $file) { (Get-Content -Raw $file) -replace "`r`n", "`n" } else { $null }
        if ($held -ceq $documents[$name]) { continue }
        [IO.File]::WriteAllText($file, $documents[$name])
        Write-Output "Wrote $file."
    }
    # A page that nothing is told of on any more goes.
    Get-ChildItem -File $folder | Where-Object { -not $documents.ContainsKey($_.Name) } | ForEach-Object { Remove-Item $_.FullName; Write-Output "Removed $($_.FullName)." }
    exit 0
}
catch {
    [Console]::Error.WriteLine($_.Exception.ToString())
    exit 2
}
