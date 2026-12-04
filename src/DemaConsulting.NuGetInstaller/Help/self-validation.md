---
title: Self-validation
summary: Prove that the installed tool works, and save the evidence as test results.
aliases:
  - validate
  - qualification
tags:
  - reference
order: 6
see-also:
  - command-line
  - package-sources
examples:
  - name: run
    kind: snippet
    language: shell
    save-as: validate.sh
    description: Run the self-tests; they need nuget.org.
    content: |
      {{tool}} --validate
  - name: trx
    kind: snippet
    language: shell
    save-as: trx.sh
    description: Also write the results as a TRX file.
    content: |
      {{tool}} --validate --results validation.trx
  - name: junit
    kind: snippet
    language: shell
    save-as: junit.sh
    description: Write the results as JUnit XML instead.
    content: |
      {{tool}} --validate --results validation.xml
  - name: depth
    kind: snippet
    language: shell
    save-as: depth.sh
    description: Start the report at heading level 2.
    content: |
      {{tool}} --validate --depth 2
  - name: bad-extension
    kind: command
    language: shell
    description: Any other extension is an error. Exits 1.
    content: '{{tool}} --validate --results validation.txt'
    exit: 1
    expect: 'Unsupported results file format'
---
--validate runs a short set of tests of the tool itself in a temporary folder, so a regulated project can show that
the installed version works on its build machine. Add --results to save the outcome as a test-results file:

```shell
{{tool}} --validate
{{tool}} --validate --results validation.trx
```

The exit code is 0 only when every test passes and, with --results, the results file was written.

## Network

One test installs the package DemaConsulting.NuGet.Caching 1.0.0, so the tests need nuget.org, or a nuget.config in
the current folder with a source that has this package. They also pass offline when the package is already in the
NuGet global packages folder.

## Tests

- `NuGetInstaller_VersionDisplay`: Checks the version output.
- `NuGetInstaller_HelpDisplay`: Checks the usage text.
- `NuGetInstaller_InstallPackage`: Installs the test package.

These names are stable, so a requirements file can list them as the tests that prove the tool works in its
environment.

## Report

The output is Markdown. It starts with a heading and a table of the tool version, machine name, operating system,
.NET runtime, and time stamp. Each test prints a line that says whether it passed, with the reason when it failed,
and the report ends with `Total Tests`, `Passed`, and `Failed` lines. --depth N sets the level of the first heading
(example: [[#depth]]).

## Results files

The extension of the --results file chooses the format:

- .trx: A Visual Studio TRX file (example: [[#trx]]).
- .xml: JUnit XML (example: [[#junit]]).

CI test-report tasks read both. Any other extension is an error after the tests ran: the tool prints the test lines,
then `Unsupported results file format`, and exits 1 (example: [[#bad-extension]]). A missing folder of the results
file is created.
