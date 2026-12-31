# Resume Graphite

1. Read AGENTS.md. Run git status -sb, git log -5 --oneline and git ls-remote origin refs/heads/main refs/heads/development/2.3.1. Check the latest workflow, issues and open pull requests. If the checkout changed, reconcile it before editing. Do not assume a preview was published.
2. Read PROGRESS.md and BACKLOG.md. The branch is development/2.3.1. Work from an isolated profile using tools/New-TestProfile.ps1. The optional test fixture must never enter a real installation.
3. Reproduce the highest-priority remaining issue. For stock HLTB, the local sidebar mitigation is already verified. Test an upstream filtering proposal in a separate source tree. Keep the option disabled on large working libraries. Preserve login and import preferences.
4. Next theme work should test progress cancellation and crowded toolbar states, then improve focus accessibility and cold indexing. Record actual evidence. The empty-profile baseline does not substitute for keyboard, real DPI and controller checks.
5. Use TESTING.md before and after changes. Run tools/Validate.ps1 and the x86 harness. Review git diff --check and staged filenames, update project documents, push the reviewed development branch and verify CI. Never infer permission for a public release or third-party issue submission.

If desktop control is unavailable, check the permission profile and error before resetting the automation host. A path round-trip error happens during sandbox initialization. It cannot be repaired by changing Playnite settings. A fresh workspace rooted only in a local checkout is a diagnostic option. Keep security protections unchanged. Continue with the synthetic WPF harness, package validation, isolated profile logs and render fixture while investigating.
