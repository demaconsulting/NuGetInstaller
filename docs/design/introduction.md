# Introduction

This document provides the detailed design for the NuGet Installer, a .NET command-line
application that installs the NuGet packages listed in a `packages.config` file into a local
output directory. It covers local software items (the system, its subsystems, and units) and
the OTS software items consumed by the tool and by this project's build pipeline.

## Purpose

The purpose of this document is to define the design for each software item in the NuGet
Installer — full architectural and detailed design for local items (system, subsystems, and
units) and integration and usage design for OTS software items. A reviewer should be able to
understand how each item satisfies its requirements without reading source code. The document
does not restate requirements; it explains how they are realized.

## Scope

This document covers the following software items:

Local items:

- **NuGetInstaller**: system, subsystem, and unit design for all local components.

OTS items are also in scope; each has integration and usage design documented under
`docs/design/ots/` (runtime OTS) or `docs/design/ots/tools/` (OTS tools):

- **Runtime OTS**: **HelpCards**, **NuGet.Caching**, **TestResults**.
- **OTS tools**: **BuildMark**, **CanvasNet**, **FileAssert**, **LintMark**, **PrintMark**,
  **ReqStream**, **ReviewMark**, **SarifMark**, **SbomMark**, **SonarMark**, **SonarScanner**, **SysML2Tools**,
  **TextLint**, **VersionMark**, **xUnit**, **YamlLint**.

The following topics are out of scope:

- External library internals
- Build pipeline configuration
- Deployment and packaging
- Test projects

## Software Structure

The software structure is modeled in SysML2 under `docs/sysml2/` and rendered to the
diagram below by SysML2Tools as part of the build pipeline. AI agents should query the
SysML2 model directly (see the `sysml2tools-query` skill) rather than parsing this
diagram or the prose below. The model covers the `NuGetInstaller` system and its
subsystems/units. The runtime OTS libraries are declared in `docs/sysml2/model/ots.sysml` and
are parts of the system, with a dependency from each unit that uses one. The OTS tools are
declared in `docs/sysml2/model/tools.sysml` as parts of the `Toolchain`, which the
*OTS Software Integration Design* draws; they never ship with the system.

![Software Structure](SoftwareStructureView.svg)

The diagram below complements the structure view by showing how data flows at run time: the
`nuget-installer` entry point passes command-line flags to the Cli subsystem, PackagesConfigReader
parses `packages.config`, PackageInstaller resolves each package from the NuGet feeds and global
cache, and PackageExtractor unpacks it into the output directory; Utilities provides safe path
handling and SelfTest runs the built-in checks.

![NuGet Installer architecture: the nuget-installer Program entry point passes flags to the Cli subsystem,
PackagesConfigReader parses packages.config, PackageInstaller resolves packages from the NuGet feeds and global
cache, and PackageExtractor unpacks them into extracted packages in the output directory, with Utilities and
SelfTest supporting](architecture.svg)

## Folder Layout

The source code folder structure mirrors the top-level subsystem breakdown above, giving
reviewers an explicit navigation aid from design to code:

```text
src/DemaConsulting.NuGetInstaller/
├── Program.cs                  — entry point and execution orchestrator
├── Cli/
│   ├── Context.cs              — command-line argument parser and I/O owner
│   └── HelpCommand.cs          — built-in help command
├── Help/                       — built-in help cards (Markdown), embedded in the assembly
├── NuGet/
│   ├── Models/
│   │   └── PackageEntry.cs     — package entry data model
│   ├── PackagesConfigReader.cs — XML parser for packages.config files
│   ├── PackageExtractor.cs     — ZIP extraction wrapper for .nupkg files
│   └── PackageInstaller.cs     — parallel install orchestrator
├── SelfTest/
│   └── Validation.cs           — self-validation test runner
└── Utilities/
    └── PathHelpers.cs          — safe path combination utilities
```

## Document Conventions

Throughout this document:

- Class names, method names, property names, and file names appear in `monospace` font.
- The word **shall** denotes a design constraint that the implementation must satisfy.
- Section headings within each unit chapter follow a consistent structure: overview, data model,
  methods/algorithms, and interactions with other units.
- Text tables are used in preference to diagrams, which may not render in all PDF viewers.

## Companion Artifact Structure

Each in-house software item has corresponding artifacts in parallel directory trees:

- Requirements: `docs/reqstream/{system-name}.yaml`, `docs/reqstream/{system-name}/.../{item}.yaml`
- Design docs: `docs/design/{system-name}.md`, `docs/design/{system-name}/.../{item}.md`
- Verification: `docs/verification/{system-name}.md`, `docs/verification/{system-name}/.../{item}.md`
- Source code: `src/{SystemName}/.../{Item}.cs` (PascalCase for C#)
- Tests: `test/{SystemName}.Tests/.../{Item}Tests.cs` (PascalCase for C#)

OTS items have integration and usage design docs describing how the NuGet Installer integrates
each third-party library or tool; their artifacts sit parallel to system folders, with OTS tools
in an extra `tools/` folder:

- Requirements: `docs/reqstream/ots/{ots-name}.yaml`, `docs/reqstream/ots/tools/{tool-name}.yaml`
- Design: `docs/design/ots/{ots-name}.md`, `docs/design/ots/tools/{tool-name}.md`
- Verification: `docs/verification/ots/{ots-name}.md`, `docs/verification/ots/tools/{tool-name}.md`

Review-sets for all items are defined in `.reviewmark.yaml` at the repository root.

## References

- NuGet Installer System Requirements (`docs/reqstream/nuget-installer.yaml`)
- NuGet Installer User Guide (`docs/user_guide/introduction.md`)
- NuGet Installer Repository: <https://github.com/demaconsulting/NuGetInstaller>
