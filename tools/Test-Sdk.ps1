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
$build=@(& "$PSScriptRoot\..\offline\build.ps1" -PlayniteDir $d -Test)
$build
if($build[-1] -notmatch '^Build directory (.+)$'){throw 'Expected offline build'}
$built=$Matches[1]

$c="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"
$refs=@("/reference:$d\Playnite.SDK.dll","/reference:$c\WPF\PresentationFramework.dll",
 "/reference:$c\WPF\PresentationCore.dll","/reference:$c\WPF\WindowsBase.dll","/reference:$c\System.Xaml.dll")
& "$c\csc.exe" /nologo /codepage:65001 /platform:x86 /target:exe "/out:$d\ProgressTest.exe" @refs "$PSScriptRoot\Fixture.cs" "$PSScriptRoot\ProgressTest.cs"
if($LASTEXITCODE){throw 'Fixture compilation failed'}
& "$d\ProgressTest.exe"
if($LASTEXITCODE){throw 'Progress test failed'}

$qa=Join-Path $d ("GraphiteQA-"+[guid]::NewGuid().ToString('N'))
$dir=New-Item -ItemType Directory -Path "$qa\Extensions\OfflineTimes_Jack" -Force
'Isolated test data'|Set-Content "$qa\fixture.only"
Copy-Item -LiteralPath "$built\OfflineTimes.dll" -Destination $dir.FullName
& "$PSScriptRoot\New-TonightFixture.ps1" -Root $qa
$offline=Join-Path $PSScriptRoot '..\offline'
$sources=@('Native.cs','Browser.cs','SearchIndex.cs','Tonight.cs')|ForEach-Object {Join-Path $offline $_}
& "$c\csc.exe" /nologo /codepage:65001 /platform:x86 /target:exe "/out:$d\TonightTest.exe" @refs @sources "$PSScriptRoot\Fixture.cs" "$PSScriptRoot\TonightTest.cs"
if($LASTEXITCODE){throw 'Tonight fixture compilation failed'}
& "$d\TonightTest.exe" $qa
if($LASTEXITCODE){throw 'Tonight fixture failed'}
