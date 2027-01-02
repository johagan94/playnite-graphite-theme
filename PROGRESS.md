# Development state

## 2.3.1 preview

The stable tag is v2.3.0. Work on development/2.3.1 remains a candidate.

### 2 January 2027

- Reproduced a stale 15-minute time after a synthetic rename to a remaster. The revised WPF card preserves the critic score, explains the missing estimate and restores it when the title matches again. Reviewed 700 and 1,250 DIP renders. The browser rechecks identity on selection. The actual host action still needs an isolated test.
- The new seven-game QA data passed the pinned SDK checks. A separate empty test database retained the seven IDs and game states on reopen. Actual Desktop input is pending. On the full offline workload, all 6,875 linked groups passed and result order matched. Warm p95 was 0.0365 ms for library and 0.0446 ms for archive. Two first-use pairs measured 104–109 ms library-first and 209–222 ms archive-first including load and first lookup. These are observations from one environment, excluding Desktop rendering.
- The third-party HLTB 3.13 filtering prototype compiled twice with matching output, including 48 compiled WPF pages and the same 11 warnings as the baseline. This isolated experiment used C# 7.3 and a local shared dependency. Packaging, minimum runtime and actual host behaviour remain open. No third-party code or binaries ship with Graphite.

### Earlier checks

- Tested with Desktop 10.68. Separate fresh user-data profiles used the packaged theme, first without an extension and separately with a synthetic QA fixture. Repeated starts kept the expected theme ID. The final run included five clean exits, with the ordinary library database hash unchanged while isolated profiles ran.
- The first render exposed missing toolbar commands at 1080 × 720 and clipped text. The revised layout retains controls and wraps the sample title and description. Scores were hidden by default in a fresh profile. Explicitly enabling the native fields showed user 95, critic 86 and community 72. An empty record expanded the remaining Details card. Grid was exercised separately. XML validation covered 90 files and all 22 Toolbox package entries matched source.
- The optional extension now loads validated library data on a worker. Invalid and duplicate records are reported. Missing collections can be handled independently. Thumbnail bounds and eviction were tested. Synthetic tests passed locally and on the hosted Windows runner for the initial validation commit.
- On a large local export the linked-ID checks passed for 6,875 groups. The last run measured 0.0392 ms and 0.0478 ms warm p95 for library and archive searches. Cold archive indexing and first search measured 31.85 to 45.27 ms in new runs against a 24.15 ms reference run. Track the cost of linked aliases. These timings exclude the UI and are sensitive to machine load.
- Tested a hash-prefixed title, exact ID, three local editions, one-hour filter, Clear, Ctrl+F, Down and Enter through desktop control. The selected game appeared with artwork, ratings and times without launching it.
- A stock HowLongToBeat 3.13 sidebar stall was reproduced and mitigated by saving its own filtered-games preference off. The provider was left intact. This does not establish that all possible crashes or online service errors are resolved.

## Search and test infrastructure follow-up

Five alternating pairs of fresh x86 processes used identical files and SDK 6.20.0. Each trial built the library before the archive. Medians in milliseconds are given below. The baseline used the previous implementation with the same row timing instrumentation. Reading and validating the exports, rendering and user input are outside these measurements.

| Stage | Before | Candidate |
|---|---:|---:|
| Library row preparation | 35.05 | 35.12 |
| Archive row preparation | 37.51 | 29.83 |
| Library index and first search | 12.46 | 13.59 |
| Archive index and first search | 25.95 | 22.43 |
| Median of each run's four-stage total | 111.03 | 101.07 |
| Library warm p95 | 0.0384 | 0.0362 |
| Archive warm p95 | 0.0452 | 0.0449 |

The local first query regressed by 1.13 ms. Keep tracking it separately. Reusing the linked names map saves work on the second collection and retains that map for the lifetime of the library snapshot. A first archive-only lookup can still pay that cost. No claim about whole-app startup or peak memory follows from these tests. Search order matched the reference and all 6,875 local source groups passed, including 1,362 shared IDs.

A live baseline exposed System.String[] as the accessible result name and a large blank area above a filtered-out result message. Detached WPF tests now verify the generated container label, reset behaviour and dimensions. Reviewed synthetic narrow and wide renders. An actual screen reader, Windows focus report and interactive reset still need verification. The isolated SDK fixture compiled and its synthetic callback passed cancellation, completion and one-shot tests. Interactive modal cancellation and top-panel cancellation are separate open checks.

The separate HLTB filter proposal passed 15 simulated transitions with a stub data source. A full build and live test of the upstream plugin remain open. No replacement provider binary is distributed.

## Desktop launcher candidate and load order

The optional Tonight context is on the development branch. Synthetic SDK tests passed. A local adapter used 19,124 exported games with snapshot installation flags. It returned three installed editions for a shared ID and excluded then included a longer game at four and five hours. For 280 warm queries, median matching and item construction took 0.011 ms and p95 took 1.343 ms. This excludes Playnite's live database access, input delay and drawing. The Desktop interaction is unverified.

Five fresh process pairs measured library first at 88.10 ms followed by archive at 132.24 ms, or archive first at 199.77 ms followed by library at 39.29 ms. These are individual medians including load through first result. Both orders retained roughly 48.89 MiB of managed memory after loading both collections. The library alone retained 16.79 MiB. This workload includes file reads, unlike the earlier four-stage comparison.

The standalone HLTB investigation now passes 19 WPF checks. Patched sidebar code compiled twice against generated WPF partials and installed plugin references with identical output. This is component validation only. A complete upstream build, real filter refresh and keyboard verification remain separate from this repository.

See TESTING.md for replication and BACKLOG.md for open gates. Never copy private evidence into this file.
