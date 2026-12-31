# Graphite maintenance

Read HANDOFF.md, PROGRESS.md, ROADMAP.md and BACKLOG.md. Check the current branch, working tree, upstream refs, open issues and current Playnite SDK before starting. The checkout can contain work in progress from another contributor. Preserve it. Pick the highest-impact safe item, write an observable acceptance condition and reproduce before changing behaviour.

- Keep the Playnite Desktop theme independent of all extensions. Use documented PART names and settings. Retain the stable theme and plugin identities. Preserve the user's native preferences.
- Treat the optional WPF plugin and external HowLongToBeat provider as distinct components. Keep network calls, credential handling and library writes out of Graphite Offline.
- Use PowerShell 7 and Playnite Toolbox. Follow TESTING.md and DESIGN.md. Review renders at narrow and wide widths, measure before and after, report regressions and distinguish a mock, an isolated run and live evidence.
- Use an empty temporary data directory for tests. Never start another profile while Playnite is running. Never commit personal data, exports, credentials, screenshots of user libraries, build output or local paths.
- Commit coherent changes with checks. Keep incomplete candidate work on a development branch. Push reviewed files only to the authorised development branch. Publishing, tagging and merging require a release decision.
- Update the backlog and handoff when state changes. Include reproducible failures, unresolved gates and the next experiment. Avoid repeated network probes or pointless commits. Keep private local evidence outside this repository.
