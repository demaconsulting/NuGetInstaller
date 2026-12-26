# OTS Software Verification

## Overview

The NuGet Installer uses OTS (Off-The-Shelf) software items for its built-in help, package caching,
and self-validation results (runtime OTS items), and for its build, test, documentation, and
quality-reporting pipeline (OTS tools). OTS items are not developed in-house; their integration and
usage design is documented under `docs/design/ots/`.

## Verification Approach

Each OTS item is verified according to its category:

- **Runtime OTS items** ship with the tool and are verified by its unit and integration tests,
  which use the real packages.
- **OTS tools** never ship and are verified by the evidence they produce in CI: their own
  self-validation results (`--validate --results`, where the tool supports it), FileAssert
  assertions on what they produce, or, for a test framework such as xUnit, the test run itself.

Requirements for each OTS item are defined in `docs/reqstream/ots/{ots-name}.yaml` (runtime OTS) or
`docs/reqstream/ots/tools/{tool-name}.yaml` (OTS tools). Test evidence is recorded in the ReqStream
requirements traceability matrix.

## Runtime OTS Items

| OTS Item | Primary Evidence Type |
| --- | --- |
| HelpCards | Unit and integration tests of the tool |
| NuGet.Caching | Unit and integration tests of the tool |
| TestResults | Unit and integration tests of the tool |

## OTS Tools

The verification evidence of the OTS tools is in `ots/tools/`:

| OTS Tool | Primary Evidence Type |
| --- | --- |
| BuildMark | Self-validation |
| CanvasNet | Self-validation |
| FileAssert | Self-validation |
| LintMark | Self-validation |
| PrintMark | FileAssert document validation |
| ReqStream | Self-validation |
| ReviewMark | Self-validation |
| SarifMark | Self-validation |
| SbomMark | Self-validation, `verify` and `check` of the package, FileAssert assertion on its SBOMs |
| SonarMark | Self-validation |
| SonarScanner | FileAssert check of the submitted analysis task |
| SysML2Tools | Self-validation and FileAssert diagram validation |
| TextLint | Self-validation |
| VersionMark | Self-validation |
| xUnit | Test run of the tool |
| YamlLint | Self-validation |
