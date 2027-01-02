# Graphite release history

## 2.3.1 preview · unreleased

- Restore native score controls in Details. Honour native visibility settings when the optional panel is absent. Collapse empty description space and retain title wrapping.
- Let toolbar search contract before commands disappear. Improve keyboard access, Play focus and missing cover labels. Respect individual time visibility settings in Grid.
- Move optional library loading off the UI thread, report unavailable collections, reject duplicate identifiers, and search linked edition names without title-specific rules.
- Preserve hash-prefixed titles, bound thumbnail decoding and invalidate the cache when length or timestamp changes.
- Add isolated Desktop profiles, a synthetic WPF test harness, static validation and pinned Windows CI. The optional development link now refuses to replace another junction.
- Reuse linked edition names across both offline collections. Allocate edition lists only for shared source IDs. Report row preparation separately from first search.
- Label completion results for accessibility, separate keyboard focus from selection and offer a targeted reset when the time limit excludes all results.
- Add two-width WPF result renders and an opt-in one-shot progress fixture for isolated Desktop testing.
- Add the optional Tonight Desktop search context for installed games within a main story budget. Enter selects the exact library edition. Host interaction is awaiting isolated testing.
- Add alternating archive-first and library-first measurements to the x86 harness.
- Withhold stale completion estimates after a game rename. Preserve ratings, explain the change and recheck the target before opening a library edition.
- Provide a seven-game Tonight test profile with paired exports and a Windows CI check.
- See [validation results](PROGRESS.md) for limitations, including cold archive indexing cost.

## 2.3.0

### Desktop
- Give full box fronts more space, darken the backdrop behind the title and tighten the gap above the actions.
- Increase description line spacing, adjust the two detail columns and clarify the title filter.

### Offline extension
- Add inclusive one, three and eight hour filters, exact ID navigation in both directions and a Show in library action.
- Suppress stale actions while a replacement query runs. Add keyboard navigation and a compact height mode.
- Decode only the selected local front on a worker after a short delay. Reuse the 32 most recent thumbnails.
- Test all linked edition groups, duration boundaries, both search collections and optional image cache eviction.

### Validation
- Loaded the desktop theme in Playnite 10.68, rendered the separate search component at two sizes and compiled the x86 test harness with explicit UTF-8.
- Compared the index with the linear reference, including punctuation, accent, alias, ID, empty and short queries. Application navigation and live provider authentication still need interactive testing.
- The desktop package and optional extension are separate builds. Neither includes a library or a duration archive.

## 2.2.0

### Desktop
- Migrate to Playnite desktop theme API 2.10.0 and expose Recent Activity in both overviews.
- Preserve proportional box fronts. Darken the backdrop behind the title and use a larger reading size.
- Let actions wrap at narrow widths. Give truncated library names a tooltip and make search focus clearer.
- Add the optional Graphite_Insights panel and a compact empty state.

### Offline search
- Move queries and archive building off the dispatcher. Ignore stale results after edits, collection switches and window closure.
- Index three-character sequences and source IDs. Verify each possible match and retain exact, prefix, substring and alias priority in stable order.
- Include a local WPF test and benchmark harness. The plugin is optional and ships as source without any user data.

### Validation and limits
- Checked XML, WPF control creation, desktop startup and theme packaging under Playnite 10.68.
- Compared an alternating 300-query workload for each implementation against both collections. Result IDs and ordering matched the reference search across the regression set.
- Search timings measure the in-memory matcher only. Image loading, debounce, layout, cold file reads and main-library filtering are separate workloads.
- Newer data requires a new TSV export. The extension does not refresh the online provider or overwrite manually assigned matches.

## 2.1 and 2.0 development work

These were local iterations before the 2.2.0 repository release. They introduced the darker appearance, a two-column details view, a clearable title filter and local duration lookup. No retroactive tags are assigned to those builds.
