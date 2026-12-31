# Graphite Offline 2.3.0

An optional Playnite GenericPlugin supplies the Graphite_Insights control, a context menu entry and an offline search window. Data stays in local UTF-8 files. The plugin makes no HTTP requests and performs no library writes.

## Build and test

On Windows with Playnite and .NET Framework 4.8, run PowerShell from this directory.

~~~powershell
.\build.ps1 -PlayniteDir "$env:LOCALAPPDATA\Playnite" -DataDir "D:\MyOfflineIndex" -Test
~~~

The build produces an isolated directory in out. Without -DataDir it only compiles the source. Add both TSVs before use. With Playnite fully exited, copy the directory containing the DLL, extension.yaml and TSV files to the Playnite Extensions folder. Only install one copy of this extension ID. Keep the previous directory for rollback.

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

The test harness loads the two WPF resources, checks control names and compares search results with the earlier linear implementation. It runs a mixed set of queries and reports p50 and p95 separately for the two indexes. The timings exclude rendering and debounce. A very small fixture with none of the benchmark terms will not pass the workload check.

## Using search

Open Browse times in Details or use the game context menu. Press Ctrl+F to focus the query, Down to move to the selected result, Enter to use its enabled action and Escape to close. Clear resets the query and time limit. Each limit is inclusive. Games without a positive, linked main-story estimate appear under Any length only.

Use the # link to find the current game's source record. From an archive result, My library shows how many editions have that same ID. Select one to navigate to its Playnite entry. The library's own filters can affect visibility. Regenerate the index if games have been added or removed.

The preview uses relative library artwork only. A short selection delay avoids loading every image while scrolling. It skips remote URLs, missing files and originals larger than 16 MiB. Up to 32 frozen previews are retained in memory, keyed by path and modification time. There is no disk thumbnail cache or artwork downloader in the plugin.

To run the optional image test, append -CoverTestDir with a path containing at least 45 small valid JPG or PNG files to the test command. The test measures decoder and cache lookup time separately. It also checks duration boundaries and every linked edition group in the supplied library.
