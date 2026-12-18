# Builds the checks' Godot project, Tests/Windows (only where its C# has changed), then runs its checks headless through
# the one test-runner scene, in processes side by side. The one way checks are run.
# Usage: pwsh -File Tests/check.ps1 [name ...]
#   With no names, every check runs. With names, only checks whose class or method name contains one of them run.
# The checks are shared among as many processes as half the machine's processors, each at idle priority: a check runs
# whole in one of them, and one that splits its cases (CheckAttribute.SplitsCases) in all of them, each playing its
# share. A check passes when every process that ran it says so. Godot runs with --headless: nothing is drawn.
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
    $logs = Join-Path $project '.godot'
    $runs = @()
    for ($index = 0; $index -lt $count; $index++) {
        $out = Join-Path $logs "check.$index.out.log"
        $err = Join-Path $logs "check.$index.err.log"
        $arguments = @('--headless', '--path', "`"$project`"", 'res://engine_tests/test_runner.tscn', '--', "--shard=$index/$count") + $args
        $process = Start-Process -FilePath $godot -ArgumentList $arguments -NoNewWindow -PassThru -RedirectStandardOutput $out -RedirectStandardError $err
        $process.PriorityClass = [System.Diagnostics.ProcessPriorityClass]::Idle
        $runs += [pscustomobject]@{ Process = $process; Out = $out; Err = $err }
    }

    $results = [ordered]@{}
    $failedProcesses = 0
    foreach ($run in $runs) {
        $run.Process.WaitForExit()
        foreach ($line in Get-Content $run.Out) {
            if ($line -match '^(pass|FAIL)  (.+)$') {
                $name = $Matches[2]
                if (-not $results.Contains($name) -or $Matches[1] -eq 'FAIL') { $results[$name] = $Matches[1] }
            }
            elseif ($line -notmatch '^\d+ passed, \d+ failed\.$') { Write-Output $line }
        }
        $errors = Get-Content $run.Err
        if ($errors) { $errors | ForEach-Object { [Console]::Error.WriteLine($_) } }
        # A process that ended badly with no check failing in it failed outside any check.
        if ($run.Process.ExitCode -ne 0 -and -not (Select-String -Path $run.Out -Pattern '^FAIL  ' -Quiet)) { $failedProcesses++ }
    }

    foreach ($name in $results.Keys) { Write-Output ('{0}  {1}' -f $results[$name], $name) }
    $failed = @($results.Values | Where-Object { $_ -eq 'FAIL' }).Count
    Write-Output "$($results.Count - $failed) passed, $failed failed."
    if ($results.Count -eq 0) { [Console]::Error.WriteLine('No check ran.'); exit 1 }
    if ($failed -gt 0 -or $failedProcesses -gt 0) { exit 1 }
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}
