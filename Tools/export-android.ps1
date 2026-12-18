# Exports one of the repository's Godot projects for Android, signed with the Android SDK's debug key, on the game's own
# Android engine: the checks' (Tests/Android) or the diagnostic's (Diagnostic/Android). A release's package is exported
# and signed by the release, never here.
# Usage: pwsh -File Tools/export-android.ps1 -Project <the project's folder, from the repository's root> -Preset <name> -Out <apk>
# The project's build template (.rebirth-engine/android_source.zip, which its Android presets name) is made from Godot's
# installed one with the game's engine in it (Tools/AndroidEngine/BuildTemplate.cs). Godot is given editor settings of
# its own, naming the Android SDK and Java: the user's are not touched. Every step's output is kept in the project's
# .godot/android-export.
param(
    [Parameter(Mandatory)][string]$Project,
    [Parameter(Mandatory)][string]$Preset,
    [Parameter(Mandatory)][string]$Out
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Get-Setting([string]$Name) {
    foreach ($scope in 'Process', 'User', 'Machine') {
        $value = [Environment]::GetEnvironmentVariable($Name, $scope)
        if ($value) { return $value.TrimEnd('\') }
    }
    throw "$Name is not set. Set it, at user scope, as the Android build needs it."
}

# Runs a program, waits for it alone (an export leaves adb's server running), and throws with its whole output when
# it fails.
function Invoke-Step([string]$Name, [string]$Program, [string[]]$Arguments, [string]$Logs) {
    $stepOut = Join-Path $Logs "$Name.out.log"
    $stepErr = Join-Path $Logs "$Name.err.log"
    $clock = [Diagnostics.Stopwatch]::StartNew()
    $process = Start-Process -FilePath $Program -ArgumentList $Arguments -PassThru -NoNewWindow `
        -RedirectStandardOutput $stepOut -RedirectStandardError $stepErr
    $process.WaitForExit()
    Write-Output "$Name ended with $($process.ExitCode) after $([int]$clock.Elapsed.TotalSeconds) s."
    if ($process.ExitCode -ne 0) {
        Get-Content $stepOut | Write-Output
        Get-Content $stepErr | ForEach-Object { [Console]::Error.WriteLine($_) }
        throw "$Name failed with $($process.ExitCode)."
    }
}

try {
    $root = Split-Path -Parent $PSScriptRoot
    $folder = Join-Path $root $Project
    $godot = Get-Setting 'GODOT4_BIN'
    $sdk = Get-Setting 'ANDROID_HOME'
    $ndkBin = Join-Path (Get-Setting 'ANDROID_NDK_ROOT') 'toolchains\llvm\prebuilt\windows-x86_64\bin'
    $java = Get-Setting 'JAVA_HOME'
    $buildTools = Get-ChildItem (Join-Path $sdk 'build-tools') -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1
    if ($null -eq $buildTools) { throw "No build-tools in $sdk." }
    foreach ($tool in @($godot, (Join-Path $ndkBin 'clang.exe'), (Join-Path $java 'bin\keytool.exe'))) {
        if (-not (Test-Path $tool)) { throw "There is no $tool." }
    }

    $settings = Get-Content -Raw (Join-Path $folder 'project.godot')
    $version = [regex]::Match($settings, 'config/features=PackedStringArray\("(\d+\.\d+)"').Groups[1].Value
    if (-not $version) { throw "$Project's project.godot names no Godot version among its features." }
    $assembly = [regex]::Match($settings, 'project/assembly_name="([^"]+)"').Groups[1].Value
    if (-not $assembly) { throw "$Project's project.godot names no assembly." }

    $work = Join-Path $folder '.godot\android-export'
    New-Item -ItemType Directory -Force $work | Out-Null

    # The build template, Godot's installed one with the game's engine in it.
    $installed = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'Godot\export_templates'
    $versions = @(Get-ChildItem $installed -Directory -Filter "$version.*.mono" -ErrorAction Stop)
    if ($versions.Count -ne 1) { throw "Expected one installed set of Godot $version's .NET export templates in $installed, found $($versions.Count)." }
    & dotnet run --file (Join-Path $PSScriptRoot 'AndroidEngine\BuildTemplate.cs') -- (Join-Path $versions[0].FullName 'android_source.zip') (Join-Path $folder '.rebirth-engine\android_source.zip')
    if ($LASTEXITCODE -ne 0) { throw "The game's Android engine could not be put in the build template ($LASTEXITCODE)." }

    # Godot's editor settings of its own, giving the Android SDK and Java, and the templates' version, which an export asks for.
    $appdata = Join-Path $work 'appdata'
    $editor = Join-Path $appdata 'Godot'
    $ownTemplate = Join-Path $editor "export_templates\$($versions[0].Name)"
    New-Item -ItemType Directory -Force $ownTemplate | Out-Null
    Copy-Item (Join-Path $versions[0].FullName 'version.txt') $ownTemplate -Force
    Set-Content -Encoding utf8 (Join-Path $editor "editor_settings-$version.tres") @"
[gd_resource type="EditorSettings" format=3]

[resource]
export/android/java_sdk_path = "$($java -replace '\\', '/')"
export/android/android_sdk_path = "$($sdk -replace '\\', '/')"
"@

    # Godot and the .NET build it starts read these: the settings above, Java, the NDK's linker.
    $env:APPDATA = $appdata
    $env:JAVA_HOME = $java
    $env:PATH = "$ndkBin;$env:PATH"
    $unsigned = Join-Path $work 'unsigned.apk'
    if (Test-Path $unsigned) { Remove-Item $unsigned }
    Invoke-Step 'import' $godot @('--headless', '--path', "`"$folder`"", '--import') $work
    Invoke-Step 'export' $godot @('--headless', '--path', "`"$folder`"", '--install-android-build-template', '--export-release', "`"$Preset`"", "`"$unsigned`"") $work
    if (-not (Test-Path $unsigned)) { throw "The export made no APK at $unsigned." }
    # Godot ends an export well even when the project's .NET build failed, with an APK that holds none of its code:
    # refused here, pointing at the build's own log.
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $exported = [IO.Compression.ZipFile]::OpenRead($unsigned)
    try { $hasCode = $null -ne $exported.GetEntry("lib/arm64-v8a/lib$assembly.so") } finally { $exported.Dispose() }
    if (-not $hasCode) {
        $buildLog = Get-ChildItem (Join-Path $appdata 'Godot\mono\build_logs') -Recurse -Filter msbuild_log.txt | Sort-Object LastWriteTime | Select-Object -Last 1
        throw "The export holds none of the project's code (lib/arm64-v8a/lib$assembly.so): its .NET build failed. Its log is $($buildLog.FullName)."
    }

    # Signed with the Android SDK's own debug key, made as the SDK makes it when there is none.
    $keystore = Join-Path $env:USERPROFILE '.android\debug.keystore'
    if (-not (Test-Path $keystore)) {
        New-Item -ItemType Directory -Force (Split-Path $keystore) | Out-Null
        & (Join-Path $java 'bin\keytool.exe') -genkeypair -v -keystore $keystore -storepass android -alias androiddebugkey -keypass android `
            -keyalg RSA -keysize 2048 -validity 10000 -dname 'CN=Android Debug,O=Android,C=US'
        if ($LASTEXITCODE -ne 0) { throw "keytool could not make $keystore." }
    }
    $aligned = Join-Path $work 'aligned.apk'
    & (Join-Path $buildTools.FullName 'zipalign.exe') -f -p 4 $unsigned $aligned
    if ($LASTEXITCODE -ne 0) { throw "zipalign failed with $LASTEXITCODE." }
    New-Item -ItemType Directory -Force (Split-Path -Parent ([IO.Path]::GetFullPath($Out))) | Out-Null
    & (Join-Path $buildTools.FullName 'apksigner.bat') sign --ks $keystore --ks-key-alias androiddebugkey --ks-pass pass:android --key-pass pass:android --out $Out $aligned
    if ($LASTEXITCODE -ne 0) { throw "apksigner failed with $LASTEXITCODE." }
    Remove-Item $aligned, $unsigned
    Write-Output "Built $Out ($((Get-Item $Out).Length) bytes)."
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}
