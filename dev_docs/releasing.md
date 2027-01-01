# Releasing the package Testalonia

Pushing a tag such as `v0.1.0` starts `.github/workflows/publish.yml`, which publishes the package on the
[Lidbom Solutions feed](https://github.com/mlidbom/nuget-feed) and as a GitHub release. MinVer determines the version from the tag.

1. On the branch, move the changes to be released in `CHANGELOG.md` from `## [Unreleased]` to a section
   `## [<version>] - <date>`. Without that section, the workflow fails. Its text becomes the text of the GitHub release.
2. Commit, push, and wait until CI has passed on the branch.
3. Move `main` to that commit, push it, and wait until CI has passed on `main`.
4. `git tag v<version>`, then `git push origin v<version>`.
5. Check that `https://nuget.compze.net/flatcontainer/testalonia/index.json` lists the version.

**The repository requires the Actions secret `NUGET_FEED_KEY`,** which is the key of the feed. Only the user can add it.

**The package is not yet published on nuget.org.** That requires the job `nuget-org` from Mavalonia's `publish.yml`, and a Trusted
Publishing policy on nuget.org with the values below, which only the user can create.

| Field | Value |
| --- | --- |
| Package owner | MagnusLidbom |
| Repository owner | mlidbom |
| Repository | Testalonia |
| Workflow file | publish.yml |
| Environment | (none) |

## A new version of Avalonia

1. Change the newest version in the matrix of `.github/workflows/ci.yml` to the new version, and push.
2. Start the workflow `record-scenarios.yml` with that version, and compare its recordings with the folder `RecordedOnWindows`:
   [what-windows-does.md](what-windows-does.md).
3. If a fact of `Testalonia.Specifications.AvaloniaGaps` fails, Avalonia may have closed that gap.
4. If the creation of the desktop throws a `NotSupportedException` that names a missing member, Avalonia has changed its private API.
   Testalonia accesses private API only in the namespace `Testalonia._private.AvaloniaInternals`.

## A new version of .NET

`DesktopOptions.SkipAnimationsBeforeScreenshots` uses a private field of .NET, `Stopwatch._elapsed`, in
`Testalonia._private.AvaloniaInternals.CompositorClock`. Run `Testalonia.Specifications.UsingHeadlessUnitTestSession` with the new
version. If the field is missing, the creation of a desktop with that option throws a `NotSupportedException` that names it.
