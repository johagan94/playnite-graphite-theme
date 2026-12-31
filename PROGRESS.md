# Development state

## 2.3.1 preview

The stable tag is v2.3.0. Work on development/2.3.1 remains a candidate.

- Tested with Desktop 10.68. Separate fresh user-data profiles used the packaged theme, first without an extension and separately with a synthetic QA fixture. Repeated starts kept the expected theme ID. The final run included five clean exits, with the ordinary library database hash unchanged while isolated profiles ran.
- The first render exposed missing toolbar commands at 1080 × 720 and clipped text. The revised layout retains controls and wraps the sample title and description. Scores were hidden by default in a fresh profile. Explicitly enabling the native fields showed user 95, critic 86 and community 72. An empty record expanded the remaining Details card. Grid was exercised separately. XML validation covered 90 files and all 22 Toolbox package entries matched source.
- The optional extension now loads validated library data on a worker. Invalid and duplicate records are reported. Missing collections can be handled independently. Thumbnail bounds and eviction were tested. Synthetic tests passed locally and on the hosted Windows runner for the initial validation commit.
- On a large local export the linked-ID checks passed for 6,875 groups. The last run measured 0.0392 ms and 0.0478 ms warm p95 for library and archive searches. Cold archive indexing and first search measured 31.85 to 45.27 ms in new runs against a 24.15 ms reference run. Track the cost of linked aliases. These timings exclude the UI and are sensitive to machine load.
- Tested a hash-prefixed title, exact ID, three local editions, one-hour filter, Clear, Ctrl+F, Down and Enter through desktop control. The selected game appeared with artwork, ratings and times without launching it.
- A stock HowLongToBeat 3.13 sidebar stall was reproduced and mitigated by saving its own filtered-games preference off. The provider was left intact. This does not establish that all possible crashes or online service errors are resolved.

See TESTING.md for replication and BACKLOG.md for open gates. Never copy private evidence into this file.
