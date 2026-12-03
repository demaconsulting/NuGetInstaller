## TestResults OTS Design

This document describes the integration and usage design for the `TestResults` OTS software item
(the `DemaConsulting.TestResults` NuGet package).

### Purpose

TestResults provides the in-memory test-result model and its TRX and JUnit XML serializers. The
self-validation of the tool records its results in that model and writes them in the format that
CI systems and ReqStream read. The package is produced by another DEMA Consulting repository and is
treated as an OTS item.

### Features Used

- **`TestResults`, `TestResult`, and `TestOutcome`** — the result model of a self-validation run.
- **`TrxSerializer.Serialize`** — writes the model as TRX for a `.trx` results file.
- **`JUnitSerializer.Serialize`** — writes the model as JUnit XML for an `.xml` results file.

### Integration Pattern

`Validation` is the only unit that uses the package. It creates one `TestResults` object per run,
adds a `TestResult` for each self-validation test, and, when `--results` is given, serializes the
object by the extension of the results file. The tool project references the package directly and
ships it with the tool. Upgrading it requires a passing build and test run, including the tests
that write TRX and JUnit results.
