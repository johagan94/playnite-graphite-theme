# Graphite Offline 2.3.1

An optional Playnite GenericPlugin supplies the Graphite_Insights control, a context menu entry and an offline search window. Data stays in local UTF-8 files. The plugin makes no HTTP requests and performs no library writes.

## Build and test

On Windows with Playnite and .NET Framework 4.8, run PowerShell from this directory.

~~~powershell
.\build.ps1 -PlayniteDir "$env:LOCALAPPDATA\Playnite" -Test
.\build.ps1 -PlayniteDir "$env:LOCALAPPDATA\Playnite" -DataDir "D:\MyOfflineIndex" -Test
~~~

The build prints an isolated output directory. Without -DataDir, -Test uses generated fixtures in a separate test directory. The installable output never includes synthetic data. A full benchmark requires your own library and archive exports. Add both TSVs before use. With Playnite fully exited, copy the directory containing the DLL, extension.yaml and TSV files to the Playnite Extensions folder. Only install one copy of this extension ID. Keep the previous directory for rollback.

## Data format

Both files have no header. Separate fields with tabs. Replace tabs and line breaks inside each field with spaces. Store durations as display strings such as 1h 30m, using an em dash for absent estimates. Dates use YYYY-MM-DD.

| Column | times.tsv | library.tsv |
|---|---|---|
| 1 | Archive title | Library game name |
| 2 | Platforms | Platform |
| 3 | Year | Year |
| 4–6 | Main, extras, completionist | Main, extras, completionist |
| 7 | Numeric duration source ID | Matched ID or blank |
| 8 | Checked date | Checked date or blank |
| 9 | Source label | Source label |
| 10 | Omitted | Unique lower-case Playnite GUID |
| 11 | Omitted | Alternate titles, separated by a slash |

Keep both files together when refreshing them. Restart Playnite after switching revisions. The search index is built in memory. Scores are read from the selected game. The source label and date identify the local snapshot, which may differ from live estimates.

Library loading runs on a worker when first needed. A missing or unreadable library leaves native ratings and archive search available. An unavailable archive leaves library search available. The window reports invalid or duplicate records. A row must have the exact column count, a title and a valid key. Preserve the final tab for blank library aliases. The loader skips every occurrence of a duplicate game GUID or duplicate archive ID. Different library editions sharing an archive ID are valid. Correct the export and restart Playnite after any warnings. The test harness fails an export with skipped rows.

The test harness loads the two WPF resources, checks control names and compares search results with the earlier linear implementation. It runs a mixed set of queries and reports p50 and p95 separately for the two indexes. The timings exclude rendering and debounce. A very small fixture with none of the benchmark terms will not pass the workload check.

## When a game changes edition

The optional card and Tonight require both a Playnite game ID and the exported library title. Capitalisation and surrounding spaces may differ. Changing the title, including a localisation or punctuation correction, suspends the link on the next lookup. Native ratings stay visible. You can still browse the archive. A library snapshot row whose game is missing, hidden or renamed offers no cover preview or navigation. Selection checks the current record again before switching views.

Check the edition, regenerate the library export and restart Playnite to refresh the link. A platform-only edit with an unchanged ID and title still requires manual review. The card does not subscribe to edits while open.

## Tonight · experimental Desktop search

With this optional build, open the [Playnite keyboard launcher](https://api.playnite.link/docs/manual/features/keyboardLauncher.html), type **tonight** and press Space. Wait for the context to change before typing your query. The keyword is configurable in Playnite. Ordinary library search is unchanged.

| Query | Behaviour |
|---|---|
| 90m | Installed games with a positive linked main story estimate up to 90 minutes, closest to the limit first |
| 2h mario | The same filter for two hours with title or alias ranking |
| #292 | Installed editions linked to that exact source ID |
| 1942 | A numbered title with no time filter |

Enter on a game selects its library record. It never launches the game. A help or empty-state result opens the broader offline browser. The launcher shows at most 25 results, requires main story data even without a time limit and skips hidden, deleted, renamed and uninstalled games. It checks availability again before selection. A platform or edition change with the same name and ID can still leave stale data. Rebuild the paired exports after edits. Estimates describe an entire main story, not time remaining on a save. Current Playnite filters may hide a selection.

The [SDK search context](https://api.playnite.link/docs/tutorials/extensions/searchSupport.html) delays successive queries by 140 ms. It checks cancellation before and after matching and while resolving candidates. A shared first index build or sort may finish after cancellation. The context does not fetch provider data or request artwork.

## Using search

Open Browse times in Details or use the game context menu. Press Ctrl+F to focus the query, Down to move to the selected result, Enter to use its enabled action and Escape to close. Clear resets the query and time limit. When a time limit leaves no results, Remove time limit keeps your search text. With no limit, Clear search removes the query. Each limit is inclusive. Games without a positive, linked main-story estimate appear under Any length only.

Use the # link to find the current game's source record. From an archive result, My library shows how many editions have that same ID. Select one to navigate to its Playnite entry. The library's own filters can affect visibility. Regenerate the index if games have been added or removed.

Prefix an exact decimal ID with #. Hash-prefixed titles containing letters remain searchable. Separate alternate names with a space, slash and space. Linked games and archive records can also match up to 16 distinct edition titles from the library with the same ID. These are search suggestions only. They never write a new match.

The preview uses relative library artwork only. A short selection delay avoids loading every image while scrolling. It skips remote URLs, missing files and originals over 16 MiB, 32 megapixels or 16,384 pixels on either axis. Thumbnails preserve proportions and fit within 144 × 144 pixels without enlarging smaller images. Up to 32 frozen previews are retained in memory, keyed by path, modification time and file length. Changing content while preserving both length and time can require a restart. There is no disk thumbnail cache or artwork downloader in the plugin.

To run the optional image test, append -CoverTestDir with a path containing at least 45 small valid JPG or PNG files to the test command. The test measures decoder and cache lookup time separately. It also checks duration boundaries and every linked edition group in the supplied library.
