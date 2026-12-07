# OTS Software Integration Design

This chapter provides the integration and usage design for all off-the-shelf (OTS) software items
used by the NuGet Installer. The internal design of OTS items is out of scope; only how this project
integrates and uses each item is documented.

## Runtime OTS Items

Runtime OTS items are NuGet packages that are linked into the tool and ship with it. They are parts
of the system in `docs/sysml2/model/ots.sysml`, and each unit that uses one declares a dependency on
it:

| OTS Item | Role |
| :---------- | :---------------------------------------------------------------------------- |
| HelpCards | Serves the built-in `help` command and tests the help cards; used by `HelpCommand` |
| NuGet.Caching | Resolves packages into the NuGet global package cache; used by `PackageInstaller` |
| TestResults | Models the self-validation results and writes TRX or JUnit XML; used by `Validation` |

Their design documents are *HelpCards OTS Design*, *NuGet.Caching OTS Design*, and
*TestResults OTS Design*.

## OTS Tools

OTS tools build, test, and document the tool but never ship. They are parts of the `Toolchain` in
`docs/sysml2/model/tools.sysml`, and their design documents are in `ots/tools/`:

![OTS Tools](ToolchainView.svg)

| OTS Tool | Role |
| :--- | :--- |
| BuildMark | Generates build-notes documentation from GitHub Actions metadata |
| CanvasNet | Renders the diagrams of the documents through its Pandoc filter and draws the hero image |
| FileAssert | Asserts content of generated HTML, PDF, and SVG files in the build pipeline |
| LintMark | Lints and auto-fixes the Markdown files |
| Pandoc | Converts Markdown source documents to HTML for each document collection |
| ReqStream | Enforces requirements traceability against TRX test-result files |
| ReviewMark | Generates review plan and review report from the review configuration |
| SarifMark | Converts CodeQL SARIF results into a human-readable Markdown report |
| SonarMark | Generates a SonarCloud quality and security metrics report |
| SonarScanner | Submits the static analysis and coverage of the build to SonarCloud |
| SysML2Tools | Validates the SysML2 architecture model and renders its views to SVG diagrams |
| TextLint | Spell-checks the documentation, configuration, and source files |
| VersionMark | Captures and publishes tool-version information for each CI job |
| WeasyPrint | Converts HTML documents to PDF for release artifact archiving |
| xUnit | Discovers, executes, and reports unit tests; produces TRX output |
| YamlLint | Lints and auto-fixes the YAML files |

## Selection Criteria

OTS items are selected for use in this project against the following criteria:

- **License compatibility**: the item's license must permit use in the build pipeline and, where
  applicable, distribution of the produced artifacts, without imposing reciprocal licensing
  requirements on this project's source code.
- **Active maintenance**: the item must have recent release activity and an active public issue
  tracker, indicating ongoing support and timely security responses.
- **Community adoption**: preference is given to items with broad .NET or general-purpose
  community adoption, which reduces abandonment risk and simplifies onboarding for contributors.
- **Security track record**: critical vulnerabilities must be publicly disclosed and patched in a
  timely manner by the vendor or maintainer.
- **Functional fit**: the item must address the required capability with a documented API and
  without requiring significant wrapper code to adapt its interface.

## Version Management Policy

All dotnet tools are pinned to specific versions in `.config/dotnet-tools.json` and restored with
`dotnet tool restore` at the start of each CI job. This ensures reproducible builds and provides an
audit record of which tool version produced each release artifact.

OTS items that are NuGet package dependencies (the runtime OTS items and xUnit) are managed via the
project files (`*.csproj`). Version changes are reviewed in pull requests and must be accompanied by
a passing build and full test suite before merging.

Version numbers are not recorded in design documentation — they are managed in SBOMs and the tool
manifest outside of the design artifact set.

## General Integration Approach

- **Runtime NuGet packages** (HelpCards, NuGet.Caching, TestResults) — referenced in the tool project
  file, shipped with the tool, and each used by one unit; see their OTS design documents.
- **dotnet tools** (all OTS tools except xUnit) — restored from `.config/dotnet-tools.json` and
  invoked as command-line executables by `lint.ps1`, `fix.ps1`, and the GitHub Actions workflow. No
  wrapper code is written; tools are invoked directly with documented command-line options. A
  non-zero exit code from any tool step fails the CI job.
- **Test framework** (xUnit) — referenced in the test project file and consumed through standard
  .NET package restore by `dotnet test`.

Error handling across all tool invocations relies on exit-code contracts documented in each
tool's own user guide. No custom error-recovery logic is applied.

## Qualification Strategy

OTS items are qualified for use in this project through a combination of the following
approaches:

- **Tool self-validation**: OTS tools that support `--validate` run their built-in test suite in the
  CI job that uses them and write the results (`--validate --results`) as evidence for ReqStream.
- **Pipeline assertions**: FileAssert asserts the outputs of the tools without self-validation of
  their own (the SonarScanner analysis task) and the documents and diagrams the tools produce.
- **Runtime OTS tests**: the tests of the tool use the real runtime packages, so a defect in one of
  them that affects the tool fails the build.
- **Local unit tests** (xUnit): the xUnit framework is implicitly qualified by the passing of all
  unit and integration tests in each CI run.
- **Release-note review**: before accepting any OTS version upgrade, the team reviews the vendor
  release notes for breaking changes, deprecations, and security advisories.
