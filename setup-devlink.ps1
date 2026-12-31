<#
.SYNOPSIS
    Creates the live-reload link so Playnite loads this repo's theme directly.

.DESCRIPTION
    Junctions  %APPDATA%\Playnite\Themes\Desktop\Graphite  ->  <repo>\source
    so edits under source/ are picked up by Playnite on its next restart, with no
    copy/deploy step. Junctions do NOT require administrator rights.

    Run this once after cloning the repo (or whenever the link goes missing).
#>
$ErrorActionPreference = "Stop"

$repoSource = Join-Path $PSScriptRoot "source"
$themesDir  = Join-Path $env:APPDATA "Playnite\Themes\Desktop"
$link       = Join-Path $themesDir "Graphite"

if (-not (Test-Path $repoSource)) { throw "Missing theme source folder: $repoSource" }

New-Item -ItemType Directory -Force $themesDir | Out-Null

$id = (Select-String -LiteralPath "$repoSource\theme.yaml" -Pattern '^Id: (.+)$').Matches[0].Groups[1].Value.Trim()
foreach ($folder in Get-ChildItem -LiteralPath $themesDir -Directory -Force) {
    $manifest = Join-Path $folder.FullName 'theme.yaml'
    if ($folder.FullName -eq $link -and $folder.LinkType -eq 'Junction' -and $folder.Target -eq $repoSource) {
        Write-Host 'Development junction already exists.'
        return
    }
    if ($folder.FullName -eq $link -or ((Test-Path -LiteralPath $manifest) -and
        (Select-String -LiteralPath $manifest -SimpleMatch "Id: $id" -Quiet))) {
        throw "Existing theme or conflicting path at $($folder.FullName). Use a separate test profile."
    }
}

New-Item -ItemType Junction -Path $link -Target $repoSource | Out-Null
Write-Host "Linked: $link  ->  $repoSource" -ForegroundColor Green
Write-Host "Restart Playnite, then enable the theme via Settings -> Appearance -> General -> Theme."
