# Builds the checks' Godot project, Tests/Windows (only where its C# has changed), then runs its checks headless through
# the one test-runner scene, in processes side by side. The one way checks are run.
# Usage: pwsh -File Tests/check.ps1 [name ...]
#   With no names, every check runs. With names, only checks whose class or method name contains one of them run.
# The checks are shared among as many processes as half the machine's processors, each at idle priority: a check runs
# whole in one of them, and one that splits its cases (CheckAttribute.SplitsCases) in all of them, each playing its
# share. A check passes when every process that ran it says so. Godot runs with --headless: nothing is drawn.
# Each run keeps its processes' logs in a folder of its own, Tests/Windows/.godot/checks/<when it began>, which it names as
# it begins, so that no run writes over another's; and each check's result, with what its process says, is printed as it
# comes, so that a run stopped part of the way says how far it went. At the end the failures are said again, with how many
# passed and failed.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\build-godot.ps1') -Project 'Tests\Windows'
    if ($LASTEXITCODE -ne 0) { exit 1 }
    & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\import-godot.ps1') -Project 'Tests\Windows'
    if ($LASTEXITCODE -ne 0) { exit 1 }

    $godot = $env:GODOT4_BIN
    if (-not $godot) { $godot = [Environment]::GetEnvironmentVariable('GODOT4_BIN', 'User') }
    if (-not $godot) { throw 'GODOT4_BIN is not set. Set it, at user scope, to the Godot .NET executable.' }
    if (-not (Test-Path $godot)) { throw "GODOT4_BIN names a file that does not exist: $godot" }

    $count = [Math]::Max(1, [int][Math]::Floor([Environment]::ProcessorCount / 2))
    $project = Join-Path $PSScriptRoot 'Windows'
    $logs = Join-Path $project ".godot\checks\$((Get-Date).ToString('yyyyMMdd-HHmmss-fff'))"
    New-Item -ItemType Directory -Path $logs -Force | Out-Null
    Write-Output "Logs: $logs"
    $runs = @()
    for ($index = 0; $index -lt $count; $index++) {
        $out = Join-Path $logs "check.$index.out.log"
        $err = Join-Path $logs "check.$index.err.log"
        $arguments = @('--headless', '--path', "`"$project`"", 'res://engine_tests/test_runner.tscn', '--', "--shard=$index/$count") + $args
        $process = Start-Process -FilePath $godot -ArgumentList $arguments -NoNewWindow -PassThru -RedirectStandardOutput $out -RedirectStandardError $err
        $process.PriorityClass = [System.Diagnostics.ProcessPriorityClass]::Idle
        $runs += [pscustomobject]@{ Process = $process; Out = $out; Err = $err; OutAt = [long]0; ErrAt = [long]0; OutLeft = ''; ErrLeft = ''; Done = $false }
    }

    $results = [ordered]@{}
    $failedProcesses = 0

    # The whole lines a log has gained since it was last read, from where it was read to; what follows the last line is kept for the next read.
    function Read-Lines($run, [string] $which) {
        $file = $run.$which
        if (-not (Test-Path $file)) { return @() }
        $stream = [System.IO.File]::Open($file, 'Open', 'Read', 'ReadWrite')
        try {
            $null = $stream.Seek($run."$($which)At", 'Begin')
            $reader = [System.IO.StreamReader]::new($stream)
            $text = $run."$($which)Left" + $reader.ReadToEnd()
            $run."$($which)At" = $stream.Position
        }
        finally { $stream.Dispose() }
        $end = $text.LastIndexOf("`n")
        if ($end -lt 0) { $run."$($which)Left" = $text; return @() }
        $run."$($which)Left" = $text.Substring($end + 1)
        return $text.Substring(0, $end).Split("`n") | ForEach-Object { $_.TrimEnd("`r") }
    }

    # Prints what the processes have said since last asked: each check's result the first time it comes, and every failure.
    function Show-Progress {
        foreach ($run in $runs) {
            if ($run.Done) { continue }
            $ended = $run.Process.HasExited
            foreach ($line in Read-Lines $run 'Out') {
                if ($line -match '^(pass|FAIL)  (.+)$') {
                    $name = $Matches[2]
                    if (-not $results.Contains($name) -or ($Matches[1] -eq 'FAIL' -and $results[$name] -ne 'FAIL')) {
                        $results[$name] = $Matches[1]
                        Write-Output $line
                    }
                }
                elseif ($line -notmatch '^\d+ passed, \d+ failed\.$') { Write-Output $line }
            }
            foreach ($line in Read-Lines $run 'Err') { [Console]::Error.WriteLine($line) }
            if ($ended) {
                if ($run.OutLeft) { Write-Output $run.OutLeft }
                if ($run.ErrLeft) { [Console]::Error.WriteLine($run.ErrLeft) }
                $run.Done = $true
                # A process that ended badly with no check failing in it failed outside any check.
                if ($run.Process.ExitCode -ne 0 -and -not (Select-String -Path $run.Out -Pattern '^FAIL  ' -Quiet)) { $script:failedProcesses++ }
            }
        }
    }

    while (@($runs | Where-Object { -not $_.Done }).Count -gt 0) {
        Show-Progress
        if (@($runs | Where-Object { -not $_.Done }).Count -gt 0) { Start-Sleep -Milliseconds 500 }
    }

    $failedNames = @($results.Keys | Where-Object { $results[$_] -eq 'FAIL' })
    foreach ($name in $failedNames) { Write-Output "FAIL  $name" }
    $failed = $failedNames.Count
    Write-Output "$($results.Count - $failed) passed, $failed failed."
    if ($results.Count -eq 0) { [Console]::Error.WriteLine('No check ran.'); exit 1 }
    if ($failed -gt 0 -or $failedProcesses -gt 0) { exit 1 }
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}
