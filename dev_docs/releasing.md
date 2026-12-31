# Releasing the package Testalonia

A tag such as `v0.1.0` has `.github/workflows/publish.yml` publish the package on the
[Lidbom Solutions feed](https://github.com/mlidbom/nuget-feed) and as a GitHub release. The version is the tag's, by MinVer.

1. On the branch, move what is to be released in `CHANGELOG.md` from `## [Unreleased]` to a section
   `## [<version>] - <date>`. The publish fails without that section, whose text becomes that of the GitHub release.
2. Commit, push, and see CI pass on the branch.
3. Move `main` to that commit, and see CI pass there.
4. `git tag v<version>`, then `git push origin v<version>`.
5. See that `https://nuget.compze.net/flatcontainer/testalonia/index.json` lists the version.

**The repository needs the Actions secret `NUGET_FEED_KEY`,** the key of the feed. Only the user can add it.

**On nuget.org, the package isn't published yet.** That takes a Trusted Publishing policy on nuget.org, with the values below,
which only the user can create, and the job `nuget-org` from Mavalonia's `publish.yml`.

| Field | Value |
| --- | --- |
| Package owner | MagnusLidbom |
| Repository owner | mlidbom |
| Repository | Testalonia |
| Workflow file | publish.yml |
| Environment | (none) |

## A new version of Avalonia

1. Raise the newest version in the matrix of `.github/workflows/ci.yml`, and push.
2. Start the workflow `record-scenarios.yml` with that version, and compare what it records with the folder `RecordedOnWindows`:
   [what-windows-does.md](what-windows-does.md).
3. If a fact of `Testalonia.Specifications.AvaloniaGaps` fails, Avalonia may have closed a gap itself.
4. If the desktop throws a `NotSupportedException` that names a missing member, Avalonia has changed what it hides. All that
   Testalonia uses of that is in the namespace `Testalonia._private.AvaloniaInternals`.
