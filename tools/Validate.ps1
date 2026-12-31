# Offline checks for the source tree. Package checks use the installed Toolbox output.
param([string]$Package)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
function Get-VersionValue($file){
 $lines=@(Get-Content -LiteralPath $file|Where-Object {$_ -match '^Version: \d+\.\d+\.\d+$'})
 if($lines.Count -ne 1){throw "Missing or ambiguous version $file"}
 $lines[0].Substring(9)
}
$version=Get-VersionValue "$root\source\theme.yaml"
if((Get-VersionValue "$root\offline\extension.yaml") -ne $version){throw 'Plugin version drift'}
$files=@(Get-ChildItem "$root\source","$root\offline" -File -Filter '*.xaml' -Recurse|Where-Object {$_.FullName -notmatch '[\\/](out|obj|bin)[\\/]'})
foreach($f in $files){
 $reader=[xml.XmlReader]::Create($f.FullName,[xml.XmlReaderSettings]::new())
 try{while($reader.Read()){}}finally{$reader.Dispose()}
 $text=Get-Content -LiteralPath $f.FullName -Raw
 if($text -match '(?i)[a-z]:\\Users\\|(?:Source|UriSource)="file:'){throw "Local dependency $f"}
}
foreach($view in 'Details','Grid'){
 $text=Get-Content -LiteralPath "$root\source\Views\$($view)ViewGameOverview.xaml" -Raw
 foreach($part in 'TextCriticScore','TextCommunityScore','TextUserScore','ElemCriticScore','ElemCommunityScore','ElemUserScore','ButtonEditGame'){
  if([regex]::Matches($text,'Name="PART_'+$part+'"').Count -ne 1){throw "Unexpected count $view $part"}
 }
}
foreach($field in 'ShowMainTime','ShowExtraTime','ShowCompletionistTime'){
 if(!$text.Contains("Path=$field,")){throw "Missing Grid preference $field"}
}
"$($files.Count) XAML files parsed. Native score parts, Grid preferences and versions verified for $version."
if($Package){
 Add-Type -AssemblyName System.IO.Compression.FileSystem
 $zip=[IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Package).Path)
 try{
  $found=@{}
  foreach($entry in $zip.Entries){
   $n=$entry.FullName.Replace([char]92,[char]47)
   if($n -notmatch '^[A-Za-z0-9_/-]+\.(yaml|xaml|html)$' -or $n.StartsWith('/') -or $found[$n]){throw "Unexpected package entry $n"}
   $found[$n]=$true
   $stream=$entry.Open()
   try{$digest=(Get-FileHash -InputStream $stream).Hash}finally{$stream.Dispose()}
   if((Get-FileHash -LiteralPath "$root\source\$n").Hash -ne $digest){throw "Package drift $n"}
  }
  foreach($n in 'theme.yaml','Views/DetailsViewGameOverview.xaml','Views/GridViewGameOverview.xaml','Views/TopPanel.xaml','DerivedStyles/GridViewItemTemplate.xaml','DerivedStyles/PlayButton.xaml','DescriptionView.html'){
   if(!$found[$n]){throw "Missing $n"}
  }
  "$($found.Count) package entries verified against source."
 }finally{$zip.Dispose()}
}
