# Prioritised backlog

| Priority | Work | Acceptance |
|---|---|---|
| P0 | Stock HLTB filtered sidebar scalability | Mitigation verified with full cache. Prepare upstream change to capture IDs once per filter refresh and check membership with a HashSet. Invalidate on library filter change. Test correctness against an empty set and changed platform. No third-party binary replacement. |
| P1 | Narrow toolbar and progress state | Check simultaneous import progress, cancellation, notification changes and crowded plugin rail on a 900 DIP window. Test mouse and keyboard. |
| P1 | Accessibility | Verify actual focus announcements with a screen reader. Down followed by Enter worked but the automation focus report still identified the query. Check high contrast, scaling, controller and keyboard-only return paths. |
| P1 | Offline performance | Profile archive cold cost with linked aliases. Avoid repeating the alias map construction. Retain identical IDs, order and title boundaries. Compare new and old p95 over multiple trials. |
| P1 | Matching and ratings | Review cross-platform title collisions, missing Main times and inconsistent category ordering without fabricating values. Attribute a score only with source evidence. |
| P1 | Art coverage | Grade regional and platform-correct packaging for missing fronts. Validate provider fallback with timeouts and 429 responses in a fixture. Never merge game file ownership on hash equality alone. |
| P2 | Installation and language | Test reinstall and rollback on another Windows system. Audit bundled authoring assets and localise remaining extension strings. |
| P2 | Visual regression | Compare fixed-size fixture renders with tolerances for system text and dates. Profile selection and scrolling instead of extrapolating from lookup time. |

Archive completed work in CHANGELOG.md. Cross-check GitHub issues and avoid repeating resolved investigations.
