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
if ($DataDir) { $DataDir = (Resolve-Path -LiteralPath $DataDir).Path }
if ($CoverTestDir) { $CoverTestDir = (Resolve-Path -LiteralPath $CoverTestDir).Path }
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
  Copy-Item -LiteralPath $sdk -Destination $testDir
  if ($DataDir) {
   Copy-Item -LiteralPath "$dest\library.tsv","$dest\times.tsv" -Destination $testDir
  } else {
   # Never place synthetic game data in the installable build.
   $archive = @(
    "Test Mario A`tExample`t2000`t1h`t2h`t3h`t292`t2000-01-01`tTest"
    "#Fixture`tExample`t2001`t15m`t20m`t30m`t293`t2000-01-01`tTest"
   )
   $archive | Set-Content -LiteralPath "$testDir\times.tsv" -Encoding UTF8
   $library = @(
    ($archive[0] + "`t00000000-0000-0000-0000-000000000001`tAlpha / Beta")
    ($archive[0].Replace('Mario A','Mario B') + "`t00000000-0000-0000-0000-000000000002`t")
   )
   $library | Set-Content -LiteralPath "$testDir\library.tsv" -Encoding UTF8
   Write-Output 'Using isolated synthetic fixtures. Timing results are illustrative only.'
  }
  & "$compiler\csc.exe" /nologo /codepage:65001 /optimize+ /platform:x86 /target:exe "/out:$testDir\Bench.exe" @refs Native.cs Browser.cs SearchIndex.cs Bench.cs
  if ($LASTEXITCODE) { throw 'Test compilation failed' }
  if ($CoverTestDir) { & "$testDir\Bench.exe" $CoverTestDir } else { & "$testDir\Bench.exe" }
  if ($LASTEXITCODE) { throw 'Test failed' }
 }
 "Build directory $dest"
} finally { Pop-Location }
