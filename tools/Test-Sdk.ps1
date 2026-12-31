# CI fallback for machines without Playnite. Only fetch the pinned SDK into a new temporary directory.
$ErrorActionPreference='Stop'
$d=Join-Path ([IO.Path]::GetTempPath()) ('GraphiteSDK-'+[guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory $d
Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/playnitesdk/6.20.0/playnitesdk.6.20.0.nupkg' -OutFile "$d\sdk.zip"
if((Get-FileHash "$d\sdk.zip").Hash -ne '350DFE8126842E1A026E3F64288F85E15EEEBD89924A7AAB3B3E6B2D155737B6'){throw 'SDK package checksum mismatch'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[IO.Compression.ZipFile]::OpenRead("$d\sdk.zip")
try{
 [IO.Compression.ZipFileExtensions]::ExtractToFile($zip.GetEntry('lib/net462/Playnite.SDK.dll'),"$d\Playnite.SDK.dll")
}finally{$zip.Dispose()}
& "$PSScriptRoot\..\offline\build.ps1" -PlayniteDir $d -Test
