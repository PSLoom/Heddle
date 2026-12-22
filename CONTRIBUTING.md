# Contributing to PSLoom.Heddle

This document covers how to build, validate, submit, and release changes. For how the module works inside, read [Architecture](wiki/Architecture.md).

## Prerequisites

- .NET SDK 10.0.405, pinned by `global.json`.
- PowerShell 7.6 or later in `PATH`, for the end-to-end tests and packaging.
- `mise`, which provides the repository tasks.
- JetBrains ReSharper command line tools, pinned in `dotnet-tools.json`. Run `dotnet tool restore`.

## Building and testing

```bash
mise run build
mise run test:unit
mise run test:e2e
mise run pack       # module folder and package in artifacts/
mise run validate   # everything a pull request needs
```

Tests run on Microsoft.Testing.Platform with xUnit v3. VSTest filters and options do not apply.

`mise run validate` must finish with no inspection findings, no warnings, and no failed tests. When a finding flags a deliberate choice, suppress it with `[SuppressMessage]` at the smallest scope, with the exact ID and a justification.

## Conventions

- **Tests first.** Write the failing test, see it fail for the expected reason, then implement.
- **End-to-end tests wait for a condition**, never for a fixed time.
- **NuGet versions are central.** Put them in `Directory.Packages.props`, and commit the `packages.lock.json` changes that belong to your change.
- **Documentation moves with behavior.** Update `README.md`, `wiki/`, and `en-US/` in the same pull request.
- Code, comments, messages, and documentation are in English.

## Commits and branches

Commits follow [Conventional Commits](https://www.conventionalcommits.org/), and the changelog is generated from them. Branches follow git-flow: start from `develop` on `feature/<name>` or `bugfix/<name>`, and open the pull request against `develop`.

## Continuous integration

`ci.yml` runs on pull requests, only for the areas that changed:

| Job | Checks |
|---|---|
| Formatting & ReSharper inspection | No findings, and `cleanupcode` changes nothing |
| Unit & end-to-end tests | Release build and all tests on Linux and Windows, with PowerShell 7.6.11 |
| Vulnerability & package layout audit | No vulnerable dependency, and a package that imports on its own |
| Changelog configuration & typos check | `git-cliff` can generate the changelog |

The module is one JIT build for every platform, so there is no matrix of architectures. Windows runs because the terminal behaves differently there. macOS has no job.

CI does not run again after the merge. If `develop` has advanced since the last run, merge it into your branch and wait for the new run.

## Releasing

Run the **Release** workflow from `develop` with a version such as `v0.1.0`. It:

1. Checks the version, the tags, and the API key.
2. Validates all of `develop`.
3. Updates `CHANGELOG.md`, merges into `main`, creates the tag, and merges back into `develop`.
4. Packs the tagged commit, publishes it to the PowerShell Gallery, and creates the GitHub Release.

The version comes from the Git tag. Do not edit it in the project or the manifest.

If publishing fails after the tag exists, use **Re-run failed jobs**. A version that is already in the Gallery is skipped.

Publishing needs the repository secret `PSGALLERY_API_KEY`, with permission to push `PSLoom.Heddle`. A version published to the Gallery cannot be deleted, only unlisted.
