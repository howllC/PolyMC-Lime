param([Parameter(Mandatory)][string]$Install, [Parameter(Mandatory)][string]$Plugin)
$ErrorActionPreference='Stop'
$test=Join-Path (Split-Path (Resolve-Path $Install) -Parent) ("smoke-" + [guid]::NewGuid().ToString("N"))
Copy-Item -LiteralPath $Install -Destination $test -Recurse
Copy-Item -LiteralPath $Plugin -Destination "$test/platforms"
$path=$env:Path
$platform=$env:QT_QPA_PLATFORM
try {
    $env:Path="$env:WINDIR\System32;$env:WINDIR"
    $env:QT_QPA_PLATFORM='offscreen'
    $p=Start-Process -FilePath "$test/polymc.exe" -WorkingDirectory $test -WindowStyle Hidden -PassThru
    try {
        if ($p.WaitForExit(7000)) { throw "Launcher exited with code $($p.ExitCode)" }
        if (!(Select-String -Path "$test/PolyMC-0.log" -Pattern 'Main window shown' -Quiet)) {
            throw 'Main window failed to open'
        }
        Write-Output 'Portable startup succeeded'
    } finally {
        if (!$p.HasExited) { $p.Kill(); $p.WaitForExit() }
    }
} finally {
    $env:Path=$path
    $env:QT_QPA_PLATFORM=$platform
}
