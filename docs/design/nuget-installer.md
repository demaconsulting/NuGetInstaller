# System Design

![NuGet Installer System Structure](NuGetInstallerView.svg)

This document describes the system-level design of the NuGet Installer,
including the overall architecture, external interfaces, and system-wide design
decisions that affect all subsystems.

## System Architecture

The NuGet Installer is a command-line application built on the .NET
platform that demonstrates DEMA Consulting best practices for .NET tool
development. The system consists of four primary subsystems working together
to provide a robust, testable, and maintainable command-line tool:

### Major Components

- **CLI Subsystem** — Command-line argument parsing and user interface
  management, providing standardized input processing and output formatting,
  and the built-in `help` command served from help cards embedded in the tool
- **NuGet Subsystem** — Package management functionality including reading
  packages.config, resolving packages from the NuGet global cache, and
  extracting them into the output directory
- **SelfTest Subsystem** — Automated validation framework enabling the tool to
  verify its own functionality and report test results
- **Utilities Subsystem** — Shared utility functions providing common
  functionality across all subsystems

### Component Interactions

The Program unit acts as the system orchestrator, coordinating interactions
between subsystems:

1. **Help Phase** — Program first offers the arguments to the HelpCommand unit
   of the CLI subsystem; when the first argument is `help`, the help command
   answers and the invocation ends with its exit code
2. **Initialization Phase** — Program creates Context from CLI subsystem to
   parse command-line arguments and configure system behavior
3. **Execution Phase** — Program delegates to appropriate subsystem based on
   parsed arguments (help display, version query, self-validation, or package
   installation via NuGet subsystem)
4. **Output Phase** — All subsystems use Context for consistent output
   formatting and logging; the help command, which runs before a Context
   exists, writes to the console itself

## External Interfaces

### Command-Line Interface

The system accepts command-line arguments following standard conventions:

- **Positional Argument**: `[packages.config]` — Path to packages.config file (default: `packages.config`)
- **Version Query**: `-v`, `--version` — Display version information
- **Help Display**: `-?`, `-h`, `--help` — Show usage information
- **Silent Mode**: `--silent` — Suppress console output
- **Self-Validation**: `--validate` — Run internal test suite
- **Results Output**: `--results`/`--result <file>` — Write test results to TRX or JUnit format
- **Heading Depth**: `--depth <#>` — Set heading depth for Markdown output (default: 1)
- **Logging**: `--log <file>` — Write all output to log file
- **Output Directory**: `-o`, `-OutputDirectory <dir>` — Output directory for package installation
  (default: current working directory)
- **Exclude Version**: `-x`, `-ExcludeVersion` — Use `{Id}/` folder naming instead of `{Id}.{Version}/`
- **Help Command**: `help [topic]` as the first argument — Built-in help topics (see *Help Command* below)

Unknown or malformed arguments cause exit code 1 and an `Error:` message on stderr.

*Error reporting and `--silent`/`--log`*: argument errors, and a log file that cannot be opened, are found
while the `Context` is being created, before `--silent` and `--log` take effect, so they are always printed to
stderr and never logged. Every error found after that is reported through `Context.WriteError`: `--silent` hides
it from the console, `--log` records it, and the exit code is 1 either way. An expected failure that escapes to
`Program.Main` (an argument, operation, file-system, bad-data, XML, or HTTP exception) is printed to stderr as
`Error: {message}` with exit code 1; any other exception is printed as `Unexpected error: {message}` and re-thrown.

### Help Command

The built-in help is answered from help cards embedded in the tool assembly:

- **Contract** — `nuget-installer help` prints the topic index and `nuget-installer help <topic>` prints a
  topic card with its examples; HelpCards adds `--example`, `--search`, and `--json`.
- **Exit codes** — 0 for success, 2 for a wrong help argument or an unknown topic, and 70 for a defective
  card catalog.
- **Constraints** — `help` must be the first argument (in any letter case). It is answered before the
  options are parsed, so `--silent` and `--log` do not apply and no banner is printed. A packages.config
  file named `help` must therefore be given with a path, such as `./help`.

### File System Interface

The system interacts with the file system for:

- **Package Configuration** — Reading packages.config XML files
- **NuGet Package Cache** — Resolving and caching .nupkg files from NuGet feeds
- **Package Extraction** — Extracting cached .nupkg contents to the output directory
- **Log File Output** — Optional logging to user-specified file path; a missing folder is created
- **Test Results Output** — Optional test results in TRX or JUnit XML format for CI/CD integration; a missing
  folder is created
- **Output Folders** — Every output file path passes through `PathHelpers.CreateParentDirectory` before the
  file is written, so a missing folder is created the same way for every output
- **Path Operations** — Safe path combination and validation through Utilities subsystem

### Standard I/O Interface

The system uses standard console I/O streams:

- **Standard Output** — Normal program output and information display
- **Standard Error** — Error messages and exception information; errors reported through the context are
  suppressed by `--silent` (the exit code is still 1), argument errors are always written (see *Error
  reporting* under Command-Line Interface)
- **Color Output** — Red color coding for error messages when supported

## Dependencies

### Runtime OTS Packages

The published tool depends on three published NuGet packages produced outside this program;
per `software-items.md` these are treated as OTS Software Items rather than Shared Packages:

- **`DemaConsulting.NuGet.Caching`** — Resolves and caches NuGet packages from the local global
  package cache. Consumed through its `NuGetCache` type by the NuGet subsystem; see the *Package
  Installer Unit Design* (`docs/design/nuget-installer/nuget/package-installer.md`) for the
  specific interaction.
- **`DemaConsulting.TestResults`** — Provides the in-memory test-result model and TRX/JUnit
  serialization used by self-validation. Consumed by the SelfTest subsystem; see the *SelfTest
  Subsystem Design* (`docs/design/nuget-installer/self-test.md`) for the specific interaction.
- **`DemaConsulting.HelpCards`** — Loads, validates, and serves the built-in help cards for the
  `help` command. Consumed only by the HelpCommand unit of the CLI subsystem; see the *HelpCards OTS Design*
  (`docs/design/ots/help-cards.md`).

The *NuGet.Caching OTS Design* (`docs/design/ots/nuget-caching.md`) and the *TestResults OTS Design*
(`docs/design/ots/test-results.md`) describe the integration of the other two packages. The tools that
build, test, and document the system never ship with it; they are parts of the `Toolchain` described in
the *OTS Software Integration Design* (`docs/design/ots.md`).

### Shared Packages

N/A - the system does not currently consume any packages produced by another repository within
the same DEMA Consulting program; all runtime dependencies above are treated as OTS Software
Items per the categorization criteria in `software-items.md`.

## Risk Control Measures

N/A - the NuGet Installer is a build-automation command-line tool, not a medical device or
safety-classified software item; IEC 62304 §5.3.3 segregation between software items to reduce
risk to an acceptable level is therefore not a formal design requirement.

The design nonetheless provides two forms of practical containment that limit the blast radius
of a defect or malicious input without constituting a formal risk-control architecture:

- **Extraction sandboxing** — The Package Extractor unit validates every archive entry's
  resolved destination path against the target output folder (see the *Package Extractor Unit
  Design*, `docs/design/nuget-installer/nuget/package-extractor.md`, Security subsection) and
  bounds cumulative decompressed bytes, containing the effect of a zip-slip or zip-bomb package
  to the single install operation rather than the whole process or file system.
- **Process isolation** — Each invocation of the tool runs in a separate OS process with no
  persistent or shared state between invocations (see System-Wide Design Constraints,
  Scalability Constraints), so a failure in one invocation cannot corrupt the state of another.

## Data Flow

### Input Processing Flow

1. **Help command** → when the first argument is `help`, the HelpCommand unit builds the card
   catalog, writes its answer to the console, and Program returns its exit code; any other first
   argument returns at once without building the catalog
2. **Command-line arguments** → CLI subsystem parses into Context object
3. **Context object** → Program uses to determine execution path
4. **User input validation** → Context throws typed exceptions for invalid arguments

### Package Installation Flow

1. **packages.config** → PackagesConfigReader parses into a list of PackageEntry objects
2. **PackageEntry list** → PackageInstaller resolves each package from the NuGet global cache
3. **Skip-existing check** → PackageInstaller checks whether the output folder already exists
   for each package; if it does, the package is skipped and a skip message is written to output
4. **Package extraction** → PackageExtractor extracts the .nupkg archive for each new package
   into the output directory using either `{Id}.{Version}/` or `{Id}/` naming depending on the
   exclude-version flag

### Output Processing Flow

1. **Program logic** → Generates output messages and status information
2. **Context formatting** → Applies consistent formatting and color coding
3. **Multi-target output** → Simultaneously writes to console and log file (if enabled)

### Error Handling Flow

1. **Exception generation** → Units throw typed exceptions with context information
2. **Exception catching** → Program catches and categorizes exceptions
3. **Error reporting** → Context formats and displays appropriate error messages
4. **Exit code setting** → Program returns appropriate exit codes for automation

## System-Wide Design Constraints

### .NET Runtime Requirements

The system targets multiple .NET runtime versions to maximize compatibility:

- **.NET 10.0** — Long-term support baseline
- **.NET 11.0** — Latest runtime for forward compatibility

The tool package sets `RollForward` to `LatestMajor` so the installed tool also runs on newer
.NET runtimes when the targeted runtimes are not installed.

### Parameter Passing Architecture

All subsystems follow explicit parameter passing patterns:

- **Static utility classes** — Subsystems expose static methods with explicit parameters
- **Context propagation** — The shared `Context` object is passed explicitly to methods that need it
- **Testability focus** — Design enables comprehensive unit testing through controlled inputs and outputs

### Error Handling Strategy

System-wide error handling follows consistent patterns:

- **Typed exceptions** — Use specific exception types (ArgumentException, InvalidOperationException)
- **Context preservation** — Exception messages include sufficient troubleshooting information
- **Audit logging** — When logging is enabled (for example, via `--log`), all errors are logged for
  compliance and debugging purposes

### Thread Safety

The system operates primarily as a single-threaded console application with
parallel package installation:

- **No shared mutable state** — Units avoid static mutable state
- **Immutable design** — Configuration objects use init-only properties
- **Parallel installation** — PackageInstaller uses `Task.WhenAll` for concurrent
  package resolution; each task operates on independent data
- **Resource cleanup** — IDisposable pattern for file handles and resources

## Integration Patterns

### Test Integration

The system integrates with external testing infrastructure:

- **TRX output format** — Compatible with MSTest and ReqStream requirements traceability
- **Exit code conventions** — Returns 0 for success, non-zero for failures
- **Structured logging** — Consistent output format for automated processing

### CI/CD Integration

The system supports automated build and deployment:

- **Multi-framework compilation** — Single codebase targets multiple .NET versions
- **Self-validation capability** — Built-in testing for deployment verification
- **Logging integration** — File-based logging for automated analysis

### Requirements Traceability

The system design supports compliance and audit requirements:

- **ReqStream integration** — Test output format compatible with requirements management
- **Documentation generation** — Design documents provide implementation traceability
- **Review evidence** — Structured design enables formal code review processes

## Cross-Platform Design

The NuGet Installer targets Windows, Linux, and macOS as required by the platform
requirements. Cross-platform compatibility is achieved by relying exclusively on
.NET platform-independent APIs:

- **File system operations** — Use `System.IO` APIs (`Path`, `File`, `Directory`,
  `StreamWriter`) that abstract OS-specific path separators and file semantics.
- **Process model** — The tool is a single-process application with no platform
  native code calls or P/Invoke dependencies.
- **NuGet package cache** — The `DemaConsulting.NuGet.Caching` library handles
  platform-specific cache directory resolution internally, keeping the installer
  free of OS-conditional logic.
- **Console I/O** — Standard input/output streams provided by the .NET runtime
  handle platform encoding and line-ending differences transparently.
- **Multi-target compilation** — The project file targets `net10.0` and `net11.0`, and
  the CI pipeline builds and tests on all three target platforms,
  providing continuous verification of cross-platform behavior.

## Performance Characteristics

### Startup Performance

The system prioritizes fast startup for command-line usage:

- **Minimal initialization** — Only essential components loaded at startup
- **Lazy evaluation** — Resource-intensive operations deferred until needed
- **Efficient argument parsing** — Linear-time parsing with early validation

### Memory Usage

The system maintains low memory footprint:

- **Streaming I/O** — File operations use streaming for large outputs
- **Bounded allocation** — No unbounded collection growth
- **Prompt disposal** — Resources released immediately after use

### Scalability Constraints

As a command-line tool, the system has defined scalability boundaries:

- **Single-user operation** — Designed for individual command execution
- **Stateless execution** — No persistent state between invocations
- **Process isolation** — Each invocation runs in separate process

## Security Considerations

### Input Validation

All external inputs receive validation:

- **Argument validation** — Command-line arguments checked for validity and safety
- **Path validation** — File paths validated to prevent directory traversal
- **Exception handling** — Input errors reported without exposing system internals

### File System Access

File system operations follow security best practices:

- **Controlled access** — Only user-specified paths accessed
- **Permission handling** — Graceful degradation for insufficient permissions
- **Path sanitization** — All file paths validated and sanitized

### Information Disclosure

The system prevents unintended information disclosure:

- **Error message filtering** — Exception details limited to necessary information
- **Log content control** — Sensitive information excluded from log files
- **Version information** — Only public version information exposed
