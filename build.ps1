
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
python assets.py
if($LASTEXITCODE){throw "Asset generation failed"}
& $csc /nologo /optimize+ /target:winexe /out:build\data\Tilt.exe Tilt.cs
if($LASTEXITCODE){throw "Engine build failed"}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=Join-Path $PSScriptRoot 'build\pack.zip'
if(Test-Path $zip){Remove-Item -LiteralPath $zip}
[IO.Compression.ZipFile]::CreateFromDirectory("$PSScriptRoot\build\data",$zip)
$opts=@('/nologo','/optimize+','/codepage:65001','/target:winexe','/win32icon:build\app.ico','/resource:build\pack.zip,pack','/resource:build\strip.png,strip','/r:System.IO.Compression.dll','/r:System.Web.Extensions.dll')
& $csc @opts /out:build\TiltCursor.exe App.cs Theme.cs
if($LASTEXITCODE){throw "UI build failed"}

