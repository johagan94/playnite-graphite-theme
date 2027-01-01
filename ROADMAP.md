# Roadmap

## Patch cycle 2.3.1
Stabilise vanilla Desktop with no plugins, missing artwork and a small window. Verify native score visibility, optional time controls, malformed exports, exact ID navigation and bounded previews. Reproduce the stock sidebar hang separately. Require a clean package test, UI review and rollback evidence before proposing a release.

## Next minor version
Test real displays at 100%, 125%, 150% and 200%. Improve keyboard focus order and accessible labels. Profile selection latency and memory over 30 different covers in Details and Grid. Compare the same library, view, cache state and scaling before and after. Design a locale-aware offline panel and an explicit manual refresh for validated, paired data files.

## Companion projects

Keep the theme usable on its own. Each project below has a separate acceptance test. Avoid running catalogue scans, provider requests or backup jobs from a XAML binding.

| Project | First useful milestone | Verification |
|---|---|---|
| Tonight search | Optional Desktop launcher context for a time budget and title | Select the right installed edition, never launch, preserve native search |
| Library Health | Local report of metadata gaps, artwork and time coverage | Reconcile IDs against a snapshot, show proposals separately, avoid external requests |
| Download Watch | Read rotated logs without touching the active job | Distinguish attempts from confirmed writes and compare a closed snapshot |
| Edition review | Compare regional names, platform, year and release type | Evaluate labelled ambiguous pairs and retain rejected matches |
| Original packaging | Cache verified box fronts with platform branding | Verify hashes, decode and preserve changed links at import |
| Critic evidence | Keep provider, original scale and platform with proposed scores | Require explicit provenance and preserve user ratings |
| Save coverage | Check emulator-specific save locations and backup scope | Restore samples to a scratch directory and validate file content |
| ROM scanner preview | Preview missing shares and duplicate scan paths | Repeating a scan plan has no effect and never deletes unavailable titles |
| Game Night | Track simultaneous local players and controller profiles | Verify separate player input, reconnect, owner exit and save recovery |
| Achievement sessions | Surface cached achievement availability by edition | Distinguish no set, no login, stale data and unsupported editions |
| Couch interface | Independent controller-first fullscreen prototype | Reach every action with a visible focus indicator on a TV |

Private deployments, provider data, guest permissions and user catalogues stay outside this repository.

## Longer term
Build a documented exporter contract with source date, edition confidence and conflict reporting. Keep optional services outside the theme. Explore controller-friendly navigation, reduced-motion preferences and layout regression fixtures for more languages. Keep the local game ID authoritative for any companion catalogue. Guest access, save restoration and streaming are separate operational work.

Use [the backlog](BACKLOG.md) for current priorities and [compatibility](COMPATIBILITY.md) for scope.
