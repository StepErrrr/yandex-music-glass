param([string]$Compiler="${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe")
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
if(Test-Path dist/portable){throw 'Use a clean checkout or move the previous dist/portable before packaging.'}
dotnet publish src -c Release -r win-x64 --self-contained true -o dist/portable -p:RestoreLockedMode=true
if($LASTEXITCODE){throw 'publish failed'}
Copy-Item LICENSE,THIRD-PARTY.md dist/portable
$packages=(dotnet nuget locals global-packages --list).Split(': ',2)[1]
$runtime=(Get-Content dist/portable/YandexMusicGlass.runtimeconfig.json -Raw|ConvertFrom-Json).runtimeOptions.includedFrameworks[0].version
Copy-Item "$packages/microsoft.netcore.app.runtime.win-x64/$runtime/THIRD-PARTY-NOTICES.TXT" dist/portable/
Copy-Item "$packages/microsoft.netcore.app.runtime.win-x64/$runtime/LICENSE.TXT" dist/portable/NET-LICENSE.txt
Copy-Item "$packages/microsoft.windowsdesktop.app.runtime.win-x64/$runtime/LICENSE" dist/portable/Desktop-LICENSE.txt
& $Compiler /Qp installer/Glass.iss
if($LASTEXITCODE){throw 'installer failed'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory("$PWD/dist/portable","$PWD/dist/YandexMusicGlass-Portable-x64.zip",[IO.Compression.CompressionLevel]::Fastest,$false)
Get-ChildItem dist/YandexMusicGlass-* -File | ForEach-Object { (Get-FileHash $_.FullName).Hash.ToLowerInvariant()+'  '+$_.Name } | Set-Content -Encoding ascii dist/SHA256SUMS.txt
