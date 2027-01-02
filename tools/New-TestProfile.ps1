# Prepares a fresh, independent user data root. Does not start or shut down Playnite.
param([Parameter(Mandatory)][string]$PlayniteDir,
      [Parameter(Mandatory)][string]$Package,
      [ValidateRange(900,2560)][int]$Width=1200,
      [ValidateRange(600,1600)][int]$Height=780,
      [ValidateSet(0,1,2)][int]$View=0,
      [switch]$Fixture, [switch]$Tonight,
      [ValidateRange(1,300)][int]$ProgressSeconds)
if($PSBoundParameters.ContainsKey('ProgressSeconds') -and !$Fixture){throw '-ProgressSeconds requires -Fixture'}
if($Tonight -and !$Fixture){throw '-Tonight requires -Fixture'}
$ErrorActionPreference='Stop'
$Package=(Resolve-Path -LiteralPath $Package).Path
$PlayniteDir=(Resolve-Path -LiteralPath $PlayniteDir).Path
if(!(Test-Path "$PlayniteDir\Playnite.DesktopApp.exe")){throw 'Playnite Desktop required'}
$dir=Join-Path ([IO.Path]::GetTempPath()) ("GraphiteQA-"+[guid]::NewGuid().ToString('N'))
$theme='Graphite_e0580e72-3c3c-4599-9e96-0447f56c6a8d'
$dest="$dir\Themes\Desktop\$theme"
$null=New-Item -ItemType Directory "$dir\library",$dest
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory($Package,$dest)
if(!(Select-String -Path "$dest\theme.yaml" -Pattern "^Id: $theme\s*$" -Quiet)){throw 'Unexpected theme'}
@{Version=7;DatabasePath="$dir\library";FirstTimeWizardComplete=$true;Theme=$theme;Language='english'
  CheckForProgramUpdates=3;CheckForAddonUpdates=3;CheckForLibraryUpdates=0;CheckForEmulatedLibraryUpdates=0
  DetailsVisibility=@{CriticScore=$true;UserScore=$true;CommunityScore=$true}
  AutoBackupEnabled=$false;ViewSettings=@{GamesViewType=$View}
} |ConvertTo-Json -Depth 6|Set-Content "$dir\config.json" -Encoding UTF8
@{Positions=@{Main_V3=@{Position=@{X=20;Y=20};Size=@{X=$Width;Y=$Height};State=0}}}|
 ConvertTo-Json -Depth 6|Set-Content "$dir\windowPositions.json" -Encoding UTF8
if($Fixture){
 $ext="$dir\Extensions\GraphiteFixture"
 $null=New-Item -Type Directory $ext
 $c="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"
 & "$c\csc.exe" /nologo /codepage:65001 /target:library "/out:$ext\Fixture.dll" "/reference:$PlayniteDir\Playnite.SDK.dll" "/reference:$c\WPF\PresentationFramework.dll" "/reference:$c\WPF\PresentationCore.dll" "/reference:$c\WPF\WindowsBase.dll" "/reference:$c\System.Xaml.dll" "$PSScriptRoot\Fixture.cs"
 if($LASTEXITCODE){throw 'Fixture failed to compile'}
 @('Id: GraphiteFixture','Name: Graphite QA','Author: Graphite','Version: 1.0','Type: GenericPlugin','Module: Fixture.dll')|Set-Content "$ext\extension.yaml" -Encoding UTF8
 if($ProgressSeconds){$ProgressSeconds | Set-Content "$dir\fixture.progress" -Encoding ASCII}
 'Isolated test data'|Set-Content "$dir\fixture.only"
}
if($Tonight){
 $log=@(& "$PSScriptRoot\..\offline\build.ps1" -PlayniteDir $PlayniteDir)
 if($log.Count -ne 1 -or $log[0] -notmatch '^Build directory (.+)$'){throw 'Expected a new offline build'}
 $built=$Matches[1]
 $offline=New-Item -ItemType Directory -Path "$dir\Extensions\OfflineTimes_Jack"
 Copy-Item -LiteralPath "$built\extension.yaml","$built\OfflineTimes.dll" -Destination $offline.FullName
 & "$PSScriptRoot\New-TonightFixture.ps1" -Root $dir
}
$dir
