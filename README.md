# Graphite for Playnite

This branch previews **2.3.1**. The current stable tag is [v2.3.0](https://github.com/johagan94/playnite-graphite-theme/tree/v2.3.0).

Graphite is a dark desktop theme for Playnite. It keeps the full box front visible, with a restrained backdrop, readable descriptions, and game information beside the overview.

[Compatibility](COMPATIBILITY.md) · [Testing](TESTING.md) · [Roadmap](ROADMAP.md) · [Backlog](BACKLOG.md) · [Design](DESIGN.md) · [Decisions](DECISIONS.md) · [Progress](PROGRESS.md) · [Handoff](HANDOFF.md)

## Install

Use Playnite Desktop with theme API 2.10.0 support. Tested with Playnite 10.68. Fullscreen mode has a separate theme.

1. Clone this repository or download the tagged source.
2. Run `Toolbox.exe pack <absolute-path-to-source> <output-folder>` using Playnite's Toolbox.
3. Open the resulting .pthm, select Graphite in the desktop appearance settings and restart Playnite.

For local development, review `setup-devlink.ps1` before running it. It links the theme folder to this checkout. Keep a copy of your current theme before replacing an existing installation. To revert, select Playnite's Default theme, restart and install the previous package.

## What's in 2.3

- A subdued header with proportional cover art, a wrapping action row and a visible title filter.
- Distinct Description and Details panels with Recent Activity and larger description text.
- Recycled scrolling containers and lightweight list icons. The selected cover retains high-quality scaling.
- Optional offline duration and score panel. Missing data gets a compact prompt when the entire panel is empty.
- Optional achievement grid and extra metadata logo support.

Offline search adds main-story length filters, local cover previews and navigation between a time record and all linked editions. Choose Show in library to select a game in Playnite without starting it.

The title filter works on the current view. The separate offline search supports aliases, accents, punctuation and exact numeric IDs with a leading #.

## Optional integrations

[Graphite Offline](offline/README.md) supplies the custom Details panel and offline search. Build it separately with your own data. No personal library, artwork, authentication data or completion-time dataset is included.

[PlayniteAchievements](https://github.com/justin-delano/PlayniteAchievements) supplies achievement information. ExtraMetadataLoader can provide clear logos. The grid overview can use HowLongToBeat's own bindings. No account is required for the theme itself.

See [release history and validation](CHANGELOG.md). The theme builds on Playnite's Default desktop theme.
