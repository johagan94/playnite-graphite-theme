# Graphite release history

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
