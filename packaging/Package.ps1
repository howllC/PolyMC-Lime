param([Parameter(Mandatory)] [string]$Source,
      [Parameter(Mandatory)] [string]$Install,
      [Parameter(Mandatory)] [string]$OutDir,
      [Parameter(Mandatory)] [string]$LicenseDir)
$ErrorActionPreference='Stop'
$Install=(Resolve-Path $Install).Path
$Source=(Resolve-Path $Source).Path
$repo=Split-Path $PSScriptRoot -Parent
if ((Split-Path $Install -Leaf) -cne 'PolyMC' -or
    (Get-ChildItem $Install -Force | Where-Object Name -Match '^(accounts|instances|logs|icons|cache|PolyMC-\d|\.lime-|polymc\.cfg)')) {
    throw 'A clean CMake install named PolyMC is required.'
}
New-Item -Type Directory -Force $OutDir | Out-Null
$OutDir=(Resolve-Path $OutDir).Path
foreach ($file in 'portable.txt','polymc.cfg','OKU.txt','translations') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $file) -Destination $Install -Recurse
}
Copy-Item "$Source/LICENSE","$Source/COPYING.md" $Install
Copy-Item -LiteralPath $LicenseDir -Destination "$Install/licenses" -Recurse
& "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /target:winexe /optimize+ /codepage:65001 /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/out:$Install\LimeUpdate.exe" "$PSScriptRoot\LimeUpdate.cs"
if ($LASTEXITCODE) { throw 'Updater compilation failed' }
foreach ($file in 'polymc.exe','LimeUpdate.exe','Qt6Core.dll','platforms/qwindows.dll','jars/NewLaunch.jar','portable.txt','tls/qschannelbackend.dll') {
    if (!(Test-Path -LiteralPath "$Install/$file")) { throw "Missing $file" }
}
& "$env:WINDIR/System32/tar.exe" -a -cf "$OutDir/PolyMC-Lime-Windows-x64.zip" -C (Split-Path $Install -Parent) PolyMC
if ($LASTEXITCODE) { throw 'Windows archive failed' }
& "$env:WINDIR/System32/tar.exe" -a -cf "$OutDir/PolyMC-Lime-Source.zip" --exclude=.git --exclude=HOST.md --exclude=PolyMC-Lime.patch --exclude=DERLEME-TR.txt -C $Source . -C $repo packaging
if ($LASTEXITCODE) { throw 'Source archive failed' }
Get-ChildItem $OutDir -Filter 'PolyMC-Lime-*.zip' | Sort-Object Name | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash $_).Hash.ToLowerInvariant(), $_.Name
} | Set-Content "$OutDir/SHA256SUMS.txt" -Encoding ascii
