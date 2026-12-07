### Context

![Cli Structure](CliView.svg)

The `Context` class handles command-line argument parsing and program output for the
NuGet Installer. It is the primary interface between the user's command-line invocation
and the tool's internal logic.

#### Overview

`Context` is created once per tool invocation via the `Create` factory method. It parses
the argument list, opens any requested log file, and exposes the parsed flags as read-only
properties. It also owns the two output channels — console and log file — through its
`WriteLine` and `WriteError` methods.

#### Data Model

| Field | Type | Description |
| ---------------------- | ----------------- | ----------------------------------------------------------------------- |
| `_logWriter` | `StreamWriter?` | Log file writer; `null` when logging is disabled. |
| `_hasErrors` | `bool` | Set to `true` on the first `WriteError` call. |
| `Version` | `bool` | `true` when `-v` or `--version` was passed. |
| `Help` | `bool` | `true` when `-?`, `-h`, or `--help` was passed. |
| `Silent` | `bool` | `true` when `--silent` was passed. |
| `Validate` | `bool` | `true` when `--validate` was passed. |
| `ResultsFile` | `string?` | Path supplied after `--results` or `--result`, or `null`. |
| `HeadingDepth` | `int` | Heading depth for markdown output; supplied via `--depth` (default 1). |
| `PackagesConfigFile` | `string` | Positional path to packages.config (default `"packages.config"`). |
| `OutputDirectory` | `string?` | Path supplied after `-o` or `-OutputDirectory`, or `null`. |
| `ExcludeVersion` | `bool` | `true` when `-x` or `-ExcludeVersion` was passed. |
| `ExitCode` | `int` | `1` if `_hasErrors`; `0` otherwise. |

#### Methods

##### Create(string[] args)

Factory method. Parses the argument list using an internal implementation and opens the log
file if `--log` was supplied. Opening the log file first calls `PathHelpers.CreateParentDirectory`,
so a log file in a folder that does not exist yet can be written.

Argument errors are thrown without a parameter name, so the message is exactly
"Unsupported argument '{arg}'" or "{option} requires {description}", with no
`(Parameter 'args')` suffix. A token that starts with `-`, which includes every option of the tool,
is treated as a missing value, so `--log --silent` is an error rather than a log file named `--silent`.

**Throws:** `ArgumentNullException` — when `args` is `null`.
`ArgumentException` — when an unknown argument or missing value is encountered.
`InvalidOperationException` — when the folder of the log file cannot be created or the log file
specified by `--log` cannot be opened.

##### WriteLine(string message)

Writes `message` to `Console.Out` (unless `Silent`) and to `_logWriter` (if open).

##### WriteError(string message)

Sets `_hasErrors = true`, writes `message` to `Console.Error` in red (unless `Silent`),
and to `_logWriter` (if open).

##### Dispose()

Disposes `_logWriter` and sets it to `null`.

#### Interactions

`Context` calls `PathHelpers.CreateParentDirectory` to create the folder of the log file. Otherwise it
uses only .NET base class library types (`Console`, `StreamWriter`).
