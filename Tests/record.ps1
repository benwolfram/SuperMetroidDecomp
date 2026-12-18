# Renders the game as a video: the attract sequence (#4071), the title's opening, then every set of the title's demos
# straight through, one after another with no return to the title between them, stopping at the end of the last demo;
# or a recorded movie played through the game as Tests/movie.ps1 plays it, checked against the cartridge as it goes.
# The game records itself (Tests/Game/tools/recorder, Recording), in the checks' Godot project (Tests/Windows): every frame at 1920x1080, as fast as the machine draws them,
# encoded losslessly by ffmpeg on the graphics card's own HEVC encoder as it goes, and its sound mixed an update at a time.
# The two are then put together in the codec -Codec names, which must be given wherever the recording is encoded:
#   -Codec VP9: a WebM in the codecs and at the rates of the stream YouTube serves most viewers of the game's 1080p60
#   footage, so its re-encode stays in the same format: VP9, 8-bit 4:2:0, at 1309 kbps, with Opus at 130 kbps, in one
#   pass of libvpx, never two. Slow: for a video to upload.
#   -Codec H264: an MP4 to watch and review, H.264 8-bit 4:2:0 at a constant quality on the graphics card's own encoder,
#   in one pass, with AAC at 192 kbps. Quick.
# Usage: pwsh -File Tests/record.ps1 [-Movie <movie> [-Until N] | -Demos N | -Ending | -Showcase] [-NoLights] [-No3D] [-Darkness N] [-Out <file>] [-Clean] (-Codec H264|VP9 | -Lossless | -Hashes) [-NoBuild]
#   -Movie records that movie, a folder under Tests/TestFixtures/replay-traces (full-100-percent, ...) or a path, in
#   place of the attract sequence; -Until N stops after its update N.
#   -Out is where the video is written; <movie>.webm (.mp4 for H264), or attract.webm, in the current folder unless given. Beside it the
#   index of its rooms is written (<out>.rooms.json): each stretch of frames spent in one room, in order, with its
#   frames and seconds, to find and cut out a room's part of the video by.
#   -Demos N stops the attract sequence after its first N demos (a short one).
#   -Ending records the ending by itself, the game cleared in an hour with every item, in place of the attract
#   sequence; ending.webm unless -Out is given.
#   -Showcase records the showcase of the look's settings by itself, in place of the attract sequence: the title's
#   opening, the options' graphics page with the 3D effects switched off and on and the darkness taken from where it
#   starts down to none, up to its most and back, and a new game begun, to the first update it is played on; showcase.webm unless -Out is given.
#   -Lossless writes the recording as it was made, its video lossless and its sound in FLAC, in a Matroska file (-Out
#   ending .mkv), in place of an encode (-Codec): to cut and join recordings before their one lossy encode.
#   -NoLights draws the recording with the lights off (ENABLE LIGHTS), -No3D with the 3D effects off (3D EFFECTS),
#   -Darkness N at the darkness N (DARKNESS: 0 is none, 40 where it starts) in place of where it starts.
#   -Hashes writes, in place of the video and its sound, the SHA-256 of every frame's pixels, one line a frame,
#   "<frame> <hash>", to -Out (<movie>.hashes.txt, or attract.hashes.txt, unless given), drawn without the line over
#   the picture: two recordings of the same play hash every frame alike unless something drawn changed, and the first
#   line that differs names the frame. Its rooms are indexed beside it as with a video.
#   -Clean leaves out the line over the picture that gives each frame's number, the game's update, the movie's update
#   and the room in play,
#   and the timeline written beside the video (<out>.timeline.csv) of how long the frames took and the lights drawn.
#   -RenderingDriver names the driver Godot draws with (opengl3, opengl3_angle), in place of the one it picks itself.
#   -NoBuild renders the project as it was last built.
# It ends with 0 when the video is written, Godot failing as it shuts down after the recording is whole told of and
# the video written all the same, and 2 on an error.
[CmdletBinding(DefaultParameterSetName = 'Encoded')]
param(
    [Parameter(Mandatory, ParameterSetName = 'Encoded')][ValidateSet('H264', 'VP9')][string]$Codec,
    [string]$Movie = '',
    [int]$Until = 0,
    [string]$Out = '',
    [int]$Demos = 0,
    [switch]$Ending,
    [switch]$Showcase,
    [switch]$NoLights,
    [switch]$No3D,
    [switch]$Clean,
    [Parameter(Mandatory, ParameterSetName = 'Lossless')][switch]$Lossless,
    [Parameter(Mandatory, ParameterSetName = 'Hashes')][switch]$Hashes,
    [int]$Darkness = 0,
    [string]$RenderingDriver = '',
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    if ($Until -gt 0 -and -not $Movie) { throw '-Until is a movie''s update; give it with -Movie.' }
    if ($Demos -gt 0 -and $Movie) { throw '-Demos is the attract sequence''s; a movie is recorded without it.' }
    if ($Ending -and ($Movie -or $Demos -gt 0)) { throw '-Ending records the ending by itself; give it without -Movie and -Demos.' }
    if ($Showcase -and ($Ending -or $Movie -or $Demos -gt 0)) { throw '-Showcase records the showcase by itself; give it without -Ending, -Movie and -Demos.' }
    $trace = ''
    if ($Movie) {
        $trace = $Movie
        if (-not (Test-Path $trace)) { $trace = Join-Path $PSScriptRoot "TestFixtures\replay-traces\$Movie" }
        if (-not (Test-Path $trace)) { throw "No movie trace at $Movie or under Tests/TestFixtures/replay-traces." }
        $trace = (Resolve-Path $trace).Path
    }
    if (-not $Out) { $Out = Join-Path (Get-Location) ($(if ($trace) { (Split-Path $trace -Leaf) } elseif ($Ending) { 'ending' } elseif ($Showcase) { 'showcase' } else { 'attract' }) + $(if ($Hashes) { '.hashes.txt' } elseif ($Lossless) { '.mkv' } elseif ($Codec -eq 'H264') { '.mp4' } else { '.webm' })) }
    if ($Lossless -and [IO.Path]::GetExtension($Out) -ne '.mkv') { throw "-Lossless writes a Matroska file; give -Out ending .mkv, not $Out." }
    if ($Codec -eq 'H264' -and [IO.Path]::GetExtension($Out) -ne '.mp4') { throw "-Codec H264 writes an MP4; give -Out ending .mp4, not $Out." }
    if ($Codec -eq 'VP9' -and [IO.Path]::GetExtension($Out) -ne '.webm') { throw "-Codec VP9 writes a WebM; give -Out ending .webm, not $Out." }

    # The assets as the extractor makes them now, made again only where its sources changed since they were made.
    & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Game\assets.ps1') -IfStale
    if ($LASTEXITCODE -ne 0) { exit 2 }
    if (-not $NoBuild) {
        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\build-godot.ps1') -Project 'Tests\Windows'
        if ($LASTEXITCODE -ne 0) { exit 2 }
        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\import-godot.ps1') -Project 'Tests\Windows'
        if ($LASTEXITCODE -ne 0) { exit 2 }
    }

    $godot = $env:GODOT4_BIN
    if (-not $godot) { $godot = [Environment]::GetEnvironmentVariable('GODOT4_BIN', 'User') }
    if (-not $godot) { throw 'GODOT4_BIN is not set. Set it, at user scope, to the Godot .NET executable.' }
    if (-not (Test-Path $godot)) { throw "GODOT4_BIN names a file that does not exist: $godot" }
    $ffmpeg = if ($Hashes) { '' } else { (Get-Command ffmpeg -ErrorAction Stop).Source }

    $Out = [IO.Path]::GetFullPath($Out)
    $folder = Split-Path $Out -Parent
    New-Item -ItemType Directory -Force $folder | Out-Null
    # The game's own recording, its pictures and its sound apart, put together once both are whole.
    $video = [IO.Path]::ChangeExtension($Out, '.video.mp4')
    $sound = [IO.Path]::ChangeExtension($Out, '.sound.wav')
    $log = [IO.Path]::ChangeExtension($Out, '.log')
    $errors = [IO.Path]::ChangeExtension($Out, '.err.log')
    $timeline = [IO.Path]::ChangeExtension($Out, '.timeline.csv')
    $index = [IO.Path]::ChangeExtension($Out, '.rooms.json')

    # A fixed sixtieth of a second a frame, however long each takes to draw: the game runs one update a frame, and the
    # recording keeps its pictures and sound in step. The window is the recording's size.
    $arguments = @('--path', "`"$(Join-Path $PSScriptRoot 'Windows')`"", '--resolution', '1920x1080', '--fixed-fps', '60', '--disable-vsync',
        'res://game_tests/tools/recorder/recorder.tscn')
    if ($RenderingDriver) { $arguments += @('--rendering-driver', $RenderingDriver) }
    $arguments += @('--', '--index', "`"$index`"", '--overlay', "$(-not ($Clean -or $Hashes))".ToLowerInvariant())
    if ($Hashes) { $arguments += @('--hashes', "`"$Out`"") }
    else { $arguments += @('--ffmpeg', "`"$ffmpeg`"", '--video', "`"$video`"", '--sound', "`"$sound`"") }
    if ($trace) { $arguments += @('--movie', "`"$trace`"") }
    if ($Until -gt 0) { $arguments += @('--until', "$Until") }
    if ($Demos -gt 0) { $arguments += @('--demos', "$Demos") }
    if ($Ending) { $arguments += @('--ending', 'true') }
    if ($Showcase) { $arguments += @('--showcase', 'true') }
    if ($NoLights) { $arguments += @('--lights', 'false') }
    if ($No3D) { $arguments += @('--effects-3d', 'false') }
    if ($PSBoundParameters.ContainsKey('Darkness')) { $arguments += @('--darkness', "$Darkness") }
    if (-not $Clean) { $arguments += @('--timeline', "`"$timeline`"") }
    # A recording plays a movie or the game's own play, never a controller: Godot is started with the SDL hints of
    # Tools/no-controllers.json, and reads none. A controller dropping off USB froze every Godot run that read
    # controllers (#4754); a recording that reads none goes on.
    $noControllers = @{}
    (Get-Content -Raw (Join-Path $PSScriptRoot '..\Tools\no-controllers.json') | ConvertFrom-Json).PSObject.Properties |
        ForEach-Object { $noControllers[$_.Name] = $_.Value }
    $process = Start-Process -FilePath $godot -ArgumentList $arguments -Wait -PassThru -Environment $noControllers `
        -RedirectStandardOutput $log -RedirectStandardError $errors
    # The recording is whole once the game has said what it recorded, which it says only after the encoder has taken
    # every frame and the sound's header is written, and has written the index after it. Godot can still fail after
    # that, as it shuts down (a long recording has crashed it there): the recording is put together all the same, and
    # the failure told of. Any failure before that is the recording's own.
    $finished = (Test-Path $index) -and [bool](Get-Content $log | Where-Object { $_ -like 'Recorded *' })
    if ($process.ExitCode -ne 0 -and -not $finished) {
        Get-Content $errors | ForEach-Object { [Console]::Error.WriteLine($_) }
        throw "The recording ended with $($process.ExitCode) before it was whole; its output is in $log and $errors."
    }
    if ($process.ExitCode -ne 0) {
        [Console]::Error.WriteLine("Godot ended with $($process.ExitCode) after the recording was whole, as it shut down; its errors are in $errors.")
    }
    if ($Hashes) {
        if (-not (Test-Path $Out)) { throw "The recording wrote no hashes at $Out." }
        if (-not (Test-Path $index)) { throw "The recording wrote no index of its rooms at $index." }
        Get-Content $log | Where-Object { $_ -like 'Recorded *' -or $_ -like 'The movie *' } | ForEach-Object { Write-Output $_ }
        Write-Output "Written $Out, its rooms indexed in $index"
        exit 0
    }
    if (-not (Test-Path $video)) { throw "The recording wrote no video at $video." }
    if (-not (Test-Path $sound)) { throw "The recording wrote no sound at $sound." }
    if (-not (Test-Path $index)) { throw "The recording wrote no index of its rooms at $index." }
    Get-Content $log | Where-Object { $_ -like 'Recorded *' -or $_ -like 'The movie *' } | ForEach-Object { Write-Output $_ }

    if ($Lossless) {
        & $ffmpeg -hide_banner -loglevel error -y -i $video -i $sound -map 0:v -map 1:a -c:v copy -c:a flac $Out
        if ($LASTEXITCODE -ne 0) { throw "ffmpeg ended with $LASTEXITCODE putting $video and $sound together as $Out." }
        Remove-Item $video, $sound
        Write-Output "Written $Out, its rooms indexed in $index"
        exit 0
    }
    if ($Codec -eq 'H264') {
        & $ffmpeg -hide_banner -loglevel error -y -i $video -i $sound -map 0:v -map 1:a -c:v h264_nvenc -preset p5 `
            -rc constqp -qp 18 -pix_fmt yuv420p -g 120 -c:a aac -b:a 192k -movflags +faststart $Out
    }
    else {
        & $ffmpeg -hide_banner -loglevel error -y -i $video -i $sound -map 0:v -map 1:a -c:v libvpx-vp9 -b:v 1309k `
            -deadline good -cpu-used 2 -row-mt 1 -tile-columns 2 -pix_fmt yuv420p -g 120 -c:a libopus -b:a 130k $Out
    }
    if ($LASTEXITCODE -ne 0) { throw "ffmpeg ended with $LASTEXITCODE putting $video and $sound together as $Out." }
    Remove-Item $video, $sound
    Write-Output "Written $Out, its rooms indexed in $index"
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 2
}
