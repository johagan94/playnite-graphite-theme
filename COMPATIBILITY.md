# Compatibility

| Component | Contract |
|---|---|
| Desktop | Tested with Playnite Desktop 10.68 on Windows, theme API 2.10.0. Fullscreen is separate. Other versions need validation. |
| Graphite package | Requires only Playnite. Toolbox includes changed resources. The supported entry point is the packaged theme. No developer junction or local application patches required. |
| Native metadata | Playnite provides artwork, descriptions, ratings, dates and user preferences. Critic, community and user scores can each be hidden by the Details visibility settings. |
| Graphite Offline | Optional SDK 6.20.0 plugin, separate from the theme. Built with the .NET Framework 4.8 tools. Requires local TSV exports for results. See [format](offline/README.md). The original extension ID is retained for compatibility. Install only one version. |
| HowLongToBeat | Separate third-party plugin. Grid uses [documented time fields and visibility settings](https://github.com/Lacro59/playnite-howlongtobeat-plugin/wiki/Addition-in-a-custom-theme). Stock sidebar performance and login are external to the Graphite plugin. |
| Other optional controls | ExtraMetadataLoader can supply logos and PlayniteAchievements can provide achievements. Verify installed versions independently. |
| Development only | The synthetic QA plugin and temporary profiles live outside the theme. No downloader, accounts, emulator, network share, backup or streaming service is a runtime requirement. |

Use the [Playnite theme integration guide](https://api.playnite.link/docs/tutorials/themes/extensionIntegration.html). Keep upstream notices. Historical Blend resources are present in the checkout. Do not add those fonts or image assets to distribution without individual licence review. The current Toolbox archive contains only XAML, HTML and a manifest. No new licence grant is implied for original Graphite work.
