# Generate synthetic SDK games and matching offline files before the first Desktop launch.
# The caller must supply a newly prepared QA directory. No game has a launch command.
param([Parameter(Mandatory)][string]$Root)
$ErrorActionPreference='Stop'
$Root=(Resolve-Path -LiteralPath $Root).Path
if((Split-Path $Root -Leaf) -notmatch '^GraphiteQA-[0-9a-f]{32}$' -or
   !(Test-Path -LiteralPath "$Root\fixture.only") -or
   (Test-Path -LiteralPath "$Root\playnite.log") -or
   (Test-Path -LiteralPath "$Root\fixture.tonight")){throw 'Fresh Graphite QA profile required'}
$dir=Join-Path $Root 'Extensions\OfflineTimes_Jack'
if(!(Test-Path -LiteralPath "$dir\OfflineTimes.dll") -or (Test-Path -LiteralPath "$dir\library.tsv") -or
   (Test-Path -LiteralPath "$dir\times.tsv")){throw 'Expected an empty offline build'}
$archive=@()
$library=@()
$games=@()
$cases=@(
 # Exported name, current title, state, source ID, main time, alias
 @('North Harbor','North Harbor','ready','7101','1h','Northern Port'),
 @('North Harbor Deluxe','North Harbor Deluxe','ready','7101','1h',''),
 @('Dawn Crossing','Dawn Crossing','ready','7102','1h 30m',''),
 @('Quiet Inlet','Quiet Inlet','hidden','7103','15m',''),
 @('Tide Clock','Tide Clock','uninstalled','7104','30m',''),
 @('Old Pier','Old Pier Remastered','ready','7105','40m',''),
 @('Still Water','Still Water','ready','7106','—','')
)
$seen=@{}
foreach($case in $cases){
 $name,$current,$state,$id,$minutes,$alias=$case
 $guid=[guid]::NewGuid().ToString('D')
 $row=@($name,'Test system','2000',$minutes,'—','—',$id,'2000-01-01','Fixture') -join "`t"
 if(!$seen.ContainsKey($id)){$archive+=$row;$seen[$id]=$true}
 $library+=@($row,$guid,$alias) -join "`t"
 $games+=@($guid,$current,$state) -join "`t"
}
$archive|Set-Content -LiteralPath "$dir\times.tsv" -Encoding utf8
$library|Set-Content -LiteralPath "$dir\library.tsv" -Encoding utf8
$games|Set-Content -LiteralPath "$Root\fixture.tonight" -Encoding utf8
