# Run from PowerShell on Windows with .NET Framework 4.8 and Playnite installed.
param(
 [string]$PlayniteDir = "$env:LOCALAPPDATA\Playnite",
 [string]$DataDir,
 [string]$CoverTestDir, [switch]$Test
)
$ErrorActionPreference = 'Stop'
$compiler = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"
$sdk = Join-Path $PlayniteDir 'Playnite.SDK.dll'
if (!(Test-Path -LiteralPath $sdk)) { throw 'Pass the directory containing Playnite.SDK.dll with -PlayniteDir' }
if ($Test -and !$DataDir) { throw 'The benchmark requires both local TSV files. Pass -DataDir.' }
if ($DataDir) { $DataDir = (Resolve-Path -LiteralPath $DataDir).Path }
Push-Location $PSScriptRoot
try {
 $dest = Join-Path $PSScriptRoot ('out\' + [guid]::NewGuid().ToString('N'))
 $null = New-Item -ItemType Directory -Path $dest
 $refs = @("/reference:$sdk", "/reference:$compiler\WPF\PresentationFramework.dll",
    "/reference:$compiler\WPF\PresentationCore.dll", "/reference:$compiler\WPF\WindowsBase.dll",
    "/reference:$compiler\System.Xaml.dll", '/resource:Insights.xaml,Stats','/resource:Search.xaml,View')
 & "$compiler\csc.exe" /nologo /codepage:65001 /target:library "/out:$dest\OfflineTimes.dll" @refs Native.cs Browser.cs SearchIndex.cs
 if ($LASTEXITCODE) { throw 'Plugin compilation failed' }
 Copy-Item -LiteralPath extension.yaml -Destination $dest
 if ($DataDir) {
  foreach ($n in 'times.tsv','library.tsv') {
   Copy-Item -LiteralPath (Join-Path $DataDir $n) -Destination $dest
  }
 }
 if ($Test) {
  $testDir = New-Item -ItemType Directory -Path "$dest-tests"
  Copy-Item -LiteralPath $sdk,"$dest\library.tsv","$dest\times.tsv" -Destination $testDir
  & "$compiler\csc.exe" /nologo /codepage:65001 /optimize+ /platform:x86 /target:exe "/out:$testDir\Bench.exe" @refs Native.cs Browser.cs SearchIndex.cs Bench.cs
  if ($LASTEXITCODE) { throw 'Test compilation failed' }
  if ($CoverTestDir) { & "$testDir\Bench.exe" $CoverTestDir } else { & "$testDir\Bench.exe" }
  if ($LASTEXITCODE) { throw 'Test failed' }
 }
 "Build directory $dest"
} finally { Pop-Location }
