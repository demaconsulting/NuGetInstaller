# Introduction

## Purpose

NuGet Installer is a command-line tool that installs NuGet packages from a `packages.config`
file into a local output directory. It resolves packages through the NuGet global package
cache, downloading them from NuGet feeds as needed, and extracts their contents for use by
downstream build processes.

The workflow below shows how NuGet Installer is used: list your packages in a `packages.config` file,
run the `nuget-installer` command locally, in a build script, or in a CI pipeline, and use the extracted
package folders from your build system.

![NuGet Installer workflow: list your packages by id and version in a version-controlled packages.config,
run nuget-installer with the output directory, version-less folder, silent, and log options, get extracted package
folders, a populated NuGet global cache, safe re-runs, and a pass/fail exit code, then use the packages from CMake,
Make, Meson, build scripts, or CI/CD pipelines on Windows, Linux, and macOS](workflow.svg)

## Scope

This user guide covers:

- Installation instructions
- Package installation from packages.config
- Usage examples for common tasks
- Command-line options reference
- Built-in help topics and exit codes
- Self-validation and compliance features
- Practical examples for various scenarios

# Continuous Compliance

NuGet Installer follows the
[Continuous Compliance](https://github.com/demaconsulting/ContinuousCompliance) methodology, which ensures
compliance evidence is generated automatically on every CI run.

## Key Practices

- **Requirements Traceability**: Every requirement is linked to passing tests, and a trace matrix is
  auto-generated on each release
- **Linting Enforcement**: LintMark, TextLint, and YamlLint (.NET tools) are enforced before any build proceeds
- **Automated Audit Documentation**: Each release ships with generated requirements, justifications,
  trace matrix, and quality reports
- **CodeQL and SonarCloud**: Security and quality analysis runs on every build

# Installation

Install the tool globally using the .NET CLI:

```bash
dotnet tool install -g DemaConsulting.NuGetInstaller
```

# Usage

## Installing Packages

Install NuGet packages from a `packages.config` file:

```bash
nuget-installer packages.config
```

Specify a custom output directory:

```bash
nuget-installer packages.config -o ./packages
```

Use version-less folder naming (`{Id}/` instead of `{Id}.{Version}/`):

```bash
nuget-installer packages.config -o ./packages -x
```

The `packages.config` file uses the standard NuGet XML format:

```xml
<?xml version="1.0" encoding="utf-8"?>
<packages>
  <package id="NLog" version="5.2.8" />
  <package id="DemaConsulting.NuGet.Caching" version="1.0.0" targetFramework="net8.0" />
</packages>
```

## Display Version

Display the tool version:

```bash
nuget-installer --version
```

## Display Help

Display usage information:

```bash
nuget-installer --help
```

The usage information ends with a pointer to the built-in help.

## Built-in Help

The `help` command prints help topics that explain each task with worked examples, for people and
for AI agents that have only the installed tool. List the topics, then print one with its examples:

```bash
nuget-installer help
nuget-installer help getting-started
```

The topics cover getting started, the command-line options, the `packages.config` file, package
sources and `nuget.config`, output folders, self-validation, and troubleshooting. Add
`--search <words>` to find a topic, `--example <name>` to print one example of a topic, and
`--json` to get any help answer as JSON. `help` is a command, not an option: it must be the first
argument, and `--silent` and `--log` do not apply to it. It exits with code 0 on success, and with
code 2 after printing a hint for an unknown topic or a wrong help argument (see *Exit Codes*).

Because `help` as the first argument is the help command, a `packages.config` file that is named
`help` must be given with a path, such as `nuget-installer ./help`.

## Self-Validation

Self-validation produces a report demonstrating that NuGet Installer is functioning
correctly. This is useful in regulated industries where tool validation evidence is required.

### Running Validation

To perform self-validation:

```bash
nuget-installer --validate
```

To save validation results to a file:

```bash
nuget-installer --validate --results results.trx
```

The results file format is determined by the file extension: `.trx` for TRX (MSTest) format,
or `.xml` for JUnit format.

### Heading Depth

Use `--depth <#>` to control the heading level of the validation output (default: `1`).
This is useful when embedding the validation report into a larger markdown document:

```bash
# Embed validation at heading level 2
nuget-installer --validate --depth 2
```

### Validation Report

The validation report contains the tool version, machine name, operating system version,
.NET runtime version, timestamp, and test results.

Example validation report:

```text
# DEMA Consulting NuGet Installer

| Information         | Value                                              |
| :------------------ | :------------------------------------------------- |
| Tool Version        | 1.0.0                                              |
| Machine Name        | BUILD-SERVER                                       |
| OS Version          | Ubuntu 22.04.3 LTS                                 |
| DotNet Runtime      | .NET 10.0.0                                        |
| Time Stamp          | 2024-01-15 10:30:00 UTC                            |

✓ NuGetInstaller_VersionDisplay - Passed
✓ NuGetInstaller_HelpDisplay - Passed
✓ NuGetInstaller_InstallPackage - Passed

Total Tests: 3
Passed: 3
Failed: 0
```

### Validation Tests

Each test proves specific functionality works correctly:

- **`NuGetInstaller_VersionDisplay`** - `--version` outputs a valid version string.
- **`NuGetInstaller_HelpDisplay`** - `--help` outputs usage and options information.
- **`NuGetInstaller_InstallPackage`** - Installs a NuGet package from a packages.config file.

## Silent Mode

Suppress console output:

```bash
nuget-installer --silent
```

## Skip Existing Packages

NuGet Installer is idempotent. If the output folder for a package already exists, the tool
skips that package and reports it in the output:

```text
Skipping DemaConsulting.NuGet.Caching 1.0.0 (already exists)
```

Re-running the tool against the same output directory is safe and will not re-extract or
overwrite packages that have already been installed.

## Error Handling

When unrecognized arguments are provided, the tool prints an error message to stderr and
returns exit code 1 (see *Exit Codes*):

```bash
nuget-installer --unknown-flag
# Error: Unsupported argument '--unknown-flag'
# Exit code: 1
```

Argument errors, and a log file that cannot be opened, are found before `--silent` and `--log`
take effect, so they are always printed and never logged. Errors that the tool reports while it
runs, such as a missing packages.config or a results file that cannot be written, follow
`--silent` and `--log`. Argument and runtime errors exit with code 1; the `help` command is the
exception and exits with code 2 for an unknown topic or a wrong help argument (see *Exit Codes*).

The folders of the `--log` and `--results` files are created when they do not exist.

## Logging

Write output to a log file:

```bash
nuget-installer --log output.log
```

# Command-Line Options

The following command-line options are supported:

| Option | Description |
| --------------------------------------- | ------------------------------------------------------------ |
| `[packages.config]` | Path to packages.config (default: packages.config) |
| `-x`, `-ExcludeVersion` | Name output folder {Id}/ instead of {Id}.{Version}/ |
| `-o`, `-OutputDirectory <dir>` | Output directory (default: current directory) |
| `-v`, `--version` | Display version information |
| `-?`, `-h`, `--help` | Display help message |
| `--silent` | Suppress console output |
| `--validate` | Run self-validation |
| `--results <file>`, `--result <file>` | Write validation results to file (TRX or JUnit format) |
| `--depth <#>` | Set heading depth for markdown output (default: 1) |
| `--log <file>` | Write output to log file |

## Exit Codes

| Code | Meaning |
| --- | --- |
| `0` | Success |
| `1` | Error — invalid arguments, a missing or invalid `packages.config`, a missing package, or a failed self-test |
| `2` | Unknown help topic or wrong `help` argument |

# Examples

## Example 1: Install Packages

```bash
nuget-installer packages.config -o ./packages
```

## Example 2: Install with Version-less Folders

```bash
nuget-installer packages.config -o ./packages -x
```

## Example 3: Self-Validation with Results

```bash
nuget-installer --validate --results validation-results.trx
```

## Example 4: Silent Mode with Logging

```bash
nuget-installer --silent --log tool-output.log
```
