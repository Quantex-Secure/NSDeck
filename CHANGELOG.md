# Changelog

## 0.7.2 preview — 2026-12-26

- Fixed false Add and Delete pairs after reopening a saved draft or restoring a snapshot.
- Fixed confirmed discard when refreshing or switching zones. Failed and cancelled reads keep the original draft.
- Added Undo for individual pending changes and a deletion summary before Apply.
- New records inherit the existing record set's TTL on Azure DNS, Google Cloud DNS, and Route 53.
- Added Azure Artifact Signing support to the Windows release build.

See [the draft recovery release notes](docs/RELEASE_NOTES_0.7.2.md).

## 0.7.1 preview — 2026-09-10

- Added a profile dropdown beside Accounts for immediate switching.
- Fixed Save and connect to activate the selected profile and remember it after restart.
- Limited provider connections and Change Lab inventory to the active profile.
- Empty profiles show setup guidance without falling back to Default or demo zones.

See [the profile-switching release notes](docs/RELEASE_NOTES_0.7.1.md).

## 0.7.0 preview — 2026-09-10

- Added the local best-practice scanner and guided record templates.
- Added named/read-only account profiles, encrypted drafts, and scoped history.
- Fixed partial-write recovery, concurrent rollback, obsolete Cloudflare IDs, Azure prevalidation, and failed provider selection.
- Added stable provider zone identity and private-zone propagation controls.
- Added protected record display, custom TTL editing, TXT normalization, and verified update downloads.
- Added core/provider regressions, desktop interaction tests, and a preview packaging workflow.

See [the release notes](docs/RELEASE_NOTES_0.7.md) for migration and limitations.


All notable changes to NSDeck will be documented in this file. The project follows [Semantic Versioning](https://semver.org/).

## Unreleased

## 0.6.0 - 2026-08-18

Initial Quantex Secure public release candidate.

### Added

- Unified zone and record management for Namecheap, Azure DNS, GoDaddy, Cloudflare, AWS Route 53, Google Cloud DNS, and Microsoft Windows DNS Server.
- Least-privilege Windows DNS administration through a constrained PowerShell JEA endpoint.
- Persistent Windows DNS JEA sessions for fast zone navigation after the initial connection.
- Guarded writes with validation, optimistic-concurrency checks, pre-change snapshots, post-write verification, and rollback support.
- DNS Change Lab for coordinated multi-zone changes with dependency and blast-radius analysis.
- Public DNS propagation radar using Cloudflare and Google recursive resolvers.
- Credential-free audit logging and anonymized shareable diagnostic reports.
- Quantex Secure product metadata, open-source licensing, CI, dependency updates, and GitHub community health files.
