# Has Godot import what one of the repository's Godot projects holds (its pictures, fonts and sounds), as the editor does
# when the project is opened: a project run from the command line, as the checks' is, is never opened in the editor.
# Usage: pwsh -File Tools/import-godot.ps1 -Project <the project's folder, from the repository's root>
# Nothing is imported when no file of the project but its C# has changed since the last import began: the project's own
# files, and those of its resource folders (its setting filesystem/resource_folders), but for what Godot does not read (a
# folder holding .gdignore).
param([Parameter(Mandatory)][string]$Project)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    $repository = Split-Path -Parent $PSScriptRoot
    $folder = Join-Path $repository $Project
    $godotFolder = Join-Path $folder '.godot'
    $stamp = Join-Path $godotFolder 'import.stamp'
    $log = Join-Path $godotFolder 'import.log'

    # Every file Godot reads of the project, its resource folders' too, but its C#, which the build has, and its own folder.
    function Get-Read([string] $path) {
        foreach ($item in Get-ChildItem -LiteralPath $path -Force) {
            if ($item.PSIsContainer) {
                if ($item.Name -eq '.godot' -or (Test-Path -LiteralPath (Join-Path $item.FullName '.gdignore'))) { continue }
                Get-Read $item.FullName
            }
            elseif ($item.Extension -ne '.cs') { $item }
        }
    }
    $settings = Get-Content -Raw (Join-Path $folder 'project.godot')
    $setting = [regex]::Match($settings, '(?ms)^\[filesystem\][^\[]*?^resource_folders=\{([^}]*)\}')
    $resourceFolders = @(if ($setting.Success) {
            [regex]::Matches($setting.Groups[1].Value, '"([^"]+)"\s*:\s*"([^"]+)"') | ForEach-Object { [IO.Path]::GetFullPath((Join-Path $folder $_.Groups[2].Value)) }
        })
    $files = @(@($folder) + $resourceFolders | ForEach-Object { Get-Read $_ })
    $list = ($files | ForEach-Object { $_.FullName } | Sort-Object) -join "`n"
    if ((Test-Path $stamp) -and (Get-Content -Raw $stamp) -eq $list) {
        $importedAt = (Get-Item $stamp).LastWriteTimeUtc
        if (@($files | Where-Object { $_.LastWriteTimeUtc -gt $importedAt }).Count -eq 0) {
            Write-Output "Import up to date: nothing has changed since $($importedAt.ToLocalTime())."
            exit 0
        }
    }

    $godot = $env:GODOT4_BIN
    if (-not $godot) { $godot = [Environment]::GetEnvironmentVariable('GODOT4_BIN', 'User') }
    if (-not $godot) { throw 'GODOT4_BIN is not set. Set it, at user scope, to the Godot .NET executable.' }
    if (-not (Test-Path $godot)) { throw "GODOT4_BIN names a file that does not exist: $godot" }

    New-Item -ItemType Directory -Force -Path $godotFolder | Out-Null
    $began = [DateTime]::UtcNow
    # Godot is a windowed program, which PowerShell would not wait for if it were called as a console one is.
    $errors = Join-Path $godotFolder 'import.err.log'
    $process = Start-Process -FilePath $godot -ArgumentList @('--headless', '--path', "`"$folder`"", '--import') -NoNewWindow -Wait -PassThru `
        -RedirectStandardOutput $log -RedirectStandardError $errors
    if ($process.ExitCode -ne 0) {
        Get-Content $log, $errors | Write-Output
        [Console]::Error.WriteLine("Import failed (exit $($process.ExitCode)). Full output: $log and $errors")
        exit 1
    }

    Set-Content -Path $stamp -Value $list -NoNewline
    (Get-Item $stamp).LastWriteTimeUtc = $began
    Write-Output "Import succeeded."
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}
