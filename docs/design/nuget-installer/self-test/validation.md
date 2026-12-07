### Validation

![SelfTest Structure](SelfTestView.svg)

The `Validation` class provides the self-validation framework for the NuGet Installer.
It runs a suite of internal tests that demonstrate the tool is functioning correctly in the
deployment environment.

#### Purpose

`Validation` is responsible for orchestrating and executing the tool's built-in
self-validation test suite. `Validation.Run` prints a header, executes each test,
accumulates results into a `DemaConsulting.TestResults.TestResults` object, prints a
summary, and optionally writes a results file in TRX or JUnit XML format.

#### Data Model

`Validation` holds no instance state. All state is local to `Run` and the private test methods.
Two constants size the information table: `MinimumNameWidth` (19) and `MinimumValueWidth` (50).

#### Key Methods

##### Run(Context context)

Orchestrates the validation sequence:

1. Calls `PrintValidationHeader` to emit a Markdown heading and a table with tool and
   environment metadata. The heading level is controlled by `context.HeadingDepth`
   (default `1`, producing a `#` heading; `--depth 2` produces `##`, etc.).
2. Constructs a `TestResults` object named `"NuGet Installer Self-Validation"`.
3. Calls each test runner (`RunVersionTest`, `RunHelpTest`, `RunInstallPackageTest`).
4. Prints three aggregate summary lines: `Total Tests: N`, `Passed: N`, `Failed: N`.
   Failed count is written via `WriteError` (red) when non-zero; otherwise via `WriteLine`.
5. Calls `WriteResultsFile` if `context.ResultsFile` is set.

##### PrintValidationHeader(Context context)

Writes a heading at `context.HeadingDepth`, then a two-column Markdown table of the tool version,
machine name, OS version, .NET runtime, and UTC time stamp. The rows are collected first; the name
column is `MinimumNameWidth` (19) characters wide and the value column `MinimumValueWidth` (50), or as
wide as the longest entry when one is longer. The header, the separator, and every row are padded to
those two computed widths, so all lines of the table have the same width.

##### RunVersionTest / RunHelpTest

Each of these test methods:

1. Creates a temporary directory via `TemporaryDirectory`.
2. Constructs a log-file path using `PathHelpers.SafePathCombine`.
3. Invokes `Program.Run` with the relevant arguments and captures the output log.
4. Validates the output against expected content.
5. Records pass or fail in the shared `TestResults`.

##### RunInstallPackageTest

This test method exercises the package installation API directly:

1. Creates a temporary directory via `TemporaryDirectory`.
2. Writes a `packages.config` file referencing a known NuGet package.
3. Reads the package list via `PackagesConfigReader.Read`.
4. Installs the packages via `PackageInstaller.InstallAsync`.
5. Verifies the expected package folder exists and is non-empty.
6. Records pass or fail in the shared `TestResults`.

##### WriteResultsFile(Context context, TestResults testResults)

Writes `testResults` to `context.ResultsFile`. The format is determined by the file extension:
`.trx` for TRX (MSTest), `.xml` for JUnit. Before writing, it calls `PathHelpers.CreateParentDirectory`
so the folder of the results file is created when it does not exist. Folder-creation and file-write
exceptions (`IOException`, `UnauthorizedAccessException`, `NotSupportedException`, and the
`ArgumentException` of a malformed path) are caught by a broad `catch (Exception)` and reported via
`context.WriteError` as `Error: Failed to write results file: {message}`, which sets exit code 1.

#### Error Handling

Exceptions thrown inside individual test methods (`RunVersionTest`, `RunHelpTest`,
`RunInstallPackageTest`) are caught by a try/catch block inside each runner. The exception
message is recorded as the test failure reason in the shared `TestResults` object, and
execution continues with the next test.

#### Dependencies

| Dependency | Direction | Purpose |
| ------------------------------ | ----------- | ---------------------------------------------- |
| `Context` | Uses | Output channel for header and summary lines. |
| `Program` | Uses | `Program.Run` called to exercise the tool. |
| `PathHelpers` | Uses | `SafePathCombine` for temp-dir file paths; `CreateParentDirectory` for the results folder. |
| `PackagesConfigReader` | Uses | Reads packages.config in install test. |
| `PackageInstaller` | Uses | Installs packages in install test. |
| `DemaConsulting.TestResults` | Uses | Result model, TRX and JUnit serialization. |

#### Callers

| Caller | Direction | Purpose |
| ----------- | ----------- | ------------------------------------------------------------- |
| `Program` | Calls | Invokes `Validation.Run` when the user passes `--validate`. |
