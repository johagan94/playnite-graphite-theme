# Regression testing

Use PowerShell 7 on Windows. Start in the repository root. The theme and optional plugin have independent build paths.

~~~powershell
$playnite = Join-Path $env:LOCALAPPDATA Playnite
$out = New-Item -Type Directory (Join-Path $env:TEMP ('GraphitePack-' + [guid]::NewGuid()))
& "$playnite\Toolbox.exe" pack "$PWD\source" $out.FullName
$pkg = (Get-ChildItem $out -Filter '*.pthm').FullName
.\tools\Validate.ps1 -Package $pkg
.\offline\build.ps1 -PlayniteDir $playnite -Test
~~~

Pass the actual program directory if portable. CI uses tools/Test-Sdk.ps1 with a checksum-pinned SDK package from NuGet and a synthetic fixture. The smoke harness exercises parsing, duplicate rejection, ID and alias handling, WPF resources, rating preservation with a missing export, duration boundaries and image invalidation. The full workload adds -DataDir and optional -CoverTestDir as described in [the plugin guide](offline/README.md). Keep these private. Report first-read time, first query, warm median and p95 per collection separately. Test both original and changed builds under equivalent load. A synthetic timing is not representative of the large library.

## Isolated application tests

Close Playnite through its normal menu and wait for the process to exit. The [command line](https://api.playnite.link/docs/manual/advanced/cmdlineArguments.html) targets a single running instance. Run one case at a time. Choose only a locally built, validated package. These scripts never copy a live database.

~~~powershell
$dir = .\tools\New-TestProfile.ps1 -PlayniteDir $playnite -Package $pkg -Width 1080 -Height 720
& "$playnite\Playnite.DesktopApp.exe" --userdatadir $dir --hidesplashscreen
~~~

1. Verify the empty profile loads with no plugin, no startup recovery dialog and no errors in its own playnite.log. Verify the redirected database path, retained theme ID and clean shutdown. First-run creation of fullscreen settings can log warnings.
2. Repeat with -Fixture. This builds a test-only SDK plugin inside a fresh marked directory. The plugin seeds two games only when the local database is empty and exports fixture.png. Check both titles. For repeatable screenshots, close Playnite, set LastSelectedGame in the test config to the first or second line of fixture.ids and reopen with the same --userdatadir. Verify the synthetic title wraps and scores read 95, 86, 72 for user, critic and community respectively. The empty game should show one full-width card. Disable native scores and check they disappear. Repeat with -View 1 for Grid at 1420 × 900. Never install the fixture in a real profile.
3. Reopen the packaged theme with Graphite Offline installed separately. Test a missing file, invalid data, no match and an exact numeric # ID. Try a hash-prefixed title, a regional alias and a source ID with multiple editions. Change collection and length while typing. Clear resets both. Verify Ctrl+F, Down, Enter and Escape. Enter on a selected library row must select without starting a game.
4. Compare a 30-title selection workload in Details and Grid across local, unavailable and remote covers. Record cold versus warm frame timing, process memory and invalidation. Test high DPI, keyboard-only cancellation of a long task, controller mappings where available and upgrade from the last tagged package.
5. Check git diff --check and the package manifest before publishing. If the smoke test fails, preserve the temporary logs, exit normally, choose the prior theme and restore the prior extension directory as one unit. Keep the user's database in place.

## Completion results and cancellation

The x86 harness writes six synthetic results PNGs into the generated test directory. Inspect selected, limited and empty states at 830 × 480 and 1120 × 680 content sizes. Check the header and item columns line up, the reset action fits and the footer remains legible. This exercise uses a detached WPF tree. Real display scale, focus and screen-reader speech require an interactive check.

1. Search for a game with a known main story over an hour, apply Up to 1 h and choose Remove time limit. Verify the query remains. For a nonsense title under Any length choose Clear search. Verify the library returns and the query has focus. A missing export must show its own error.
2. Press Down. Check the focus ring, result announcement and platform after scrolling through recycled rows. Enter must select a game without launching it.
3. For the SDK modal create a fresh profile using the command above with -Fixture -ProgressSeconds 60. After the first fixture render cancel with the keyboard. Check fixture.progress.log for canceled. Reopening should not start another task. Use a new profile and a short interval for completed. Duration is limited to 1–300 seconds. The CI harness exercises the callback with a real SDK token and a simulated dialog host.
4. Separately exercise a cancellable library update on a synthetic profile with the real top-panel indicator visible. The SDK modal cannot establish that the top-panel controls remain reachable.

## Tonight and first-use measurements

1. The normal synthetic test checks inclusive bounds, numeric titles, stale names, no estimate, absent or hidden games, cancellation, result cap, duplicate editions and two separate selection actions.
2. Run the offline build with -Test -ColdRuns 5 and the same paired exports in -DataDir. Each pair uses two fresh x86 processes. Order alternates. Load includes reading, validation and row construction. The first query builds the search table. The archive can load the library for aliases. Retained managed memory is measured after forced collection outside the timers. This excludes native memory and process launch. A warm filesystem cache and collection before the second phase affect results.
3. In a separate fresh profile add -Fixture -Tonight to the profile creation command above. This builds the optional extension and generates a synthetic seven-game library definition with six archive IDs. Enter **tonight** then Space. Search for **60m #7101** and expect North Harbor and North Harbor Deluxe. Enter on the second should select Deluxe without launching. **Northern Port** finds North Harbor. **59m** offers Browse times, **90m** adds Dawn Crossing. Quiet Inlet is hidden, Tide Clock is uninstalled and Still Water lacks an estimate. Change the query quickly and verify stale results disappear. Change visibility while results are open and verify the action rechecks it.
   - Old Pier Remastered has the exported ID of Old Pier. Expect a changed-title notice and no inherited 40m estimate. Find Old Pier in the offline library browser and check that Snapshot only blocks navigation. Inspect the archive separately. Restore the original title in the test profile and reselect to check recovery.
   - Test-Sdk.ps1 checks the generated files and SDK selection callbacks. It cannot verify the Desktop keyword, focus or actual navigation.
4. Repeat with an absent export and a renamed game. Verify a useful recovery action and that standard keyboard search still works with and without the optional extension. Check for keyword conflicts. Record the observed UI before enabling the candidate in a real profile.

## Third-party HLTB performance

For a large library, inspect **Currently filtered games used** on the stock HowLongToBeat Playnite data tab. With this setting on, [the plugin filter](https://github.com/Lacro59/playnite-howlongtobeat-plugin/blob/master/source/Views/HowLongToBeatUserView.xaml.cs) requests [Playnite's FilteredGames list](https://github.com/JosefNemec/Playnite/blob/master/source/Playnite.DesktopApp/Api/MainViewAPI.cs) per row. The getter enumerates the view. This can occupy the UI thread for minutes. Disable the checkbox and use the tab's save button to keep the full cached list independent of the current Playnite view. Recheck after restarting. Do not deliberately repeat this stall on an active user's library. No online login is needed for this test.
