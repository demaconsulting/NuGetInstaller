---
title: Troubleshooting
summary: What the common error messages mean, and how to fix them.
aliases:
  - errors
  - problems
  - faq
tags:
  - troubleshooting
order: 7
see-also:
  - packages-config
  - package-sources
  - command-line
examples:
  - name: no-file
    kind: command
    language: shell
    description: Run in a folder without packages.config. Exits 1.
    content: '{{tool}}'
    exit: 1
    expect: 'packages.config not found: packages.config'
  - name: missing-list
    kind: source
    language: xml
    save-as: missing-package.config
    description: A list with a package that no source has.
    content: |
      <?xml version="1.0" encoding="utf-8"?>
      <packages>
        <package id="Example.Missing" version="9.9.9" />
      </packages>
  - name: missing-package
    kind: command
    language: shell
    description: Install a package that no source has. Exits 1.
    content: '{{tool}} missing-package.config'
    exit: 1
    expect: 'was not found in any configured NuGet source'
  - name: range-list
    kind: source
    language: xml
    save-as: range.config
    description: A list with a version range instead of a version.
    content: |
      <?xml version="1.0" encoding="utf-8"?>
      <packages>
        <package id="Example.Tools" version="[2.0.0,3.0.0)" />
      </packages>
  - name: range
    kind: command
    language: shell
    description: Install from a list with a version range. Exits 1.
    content: '{{tool}} range.config'
    exit: 1
    expect: 'is not a valid version string'
---
Find the message you see, then apply the fix after it.

- `packages.config not found: FILE`: The file does not exist (example: [[#no-file]]). Run the tool in the folder
  of the file, or name the file. The message says packages.config whatever the file is named.
- `was not found in any configured NuGet source`: No source has this package version (example:
  [[#missing-package]]). Check the id and the version, the nuget.config files that the tool reads, the package source
  mapping, and the credentials of a private feed ([[package-sources]]).
- `is not a valid version string`: The version is a range or a floating version (example: [[#range]]). Write the
  exact version ([[packages-config]]).
- `Package element missing 'id' attribute`: A `package` element has no id, or no version when the message says
  'version'. Add it.
- `Could not find file` and a .nupkg path: A version is not in its normal form, such as 2.0 or 2.0.0.0 for 2.0.0.
  Write the version as the package source shows it.
- An XML message, such as `There is an unclosed literal string`: The packages.config file is not valid XML. Fix the
  file.
- `Skipping ID VERSION (already exists)`: The package folder exists from an earlier run. With -x, a changed version
  is not installed until you delete the folder ([[output-folders]]).
- `Unsupported argument` or `requires`: An option is misspelled or has no value. Options are case-sensitive
  ([[command-line]]).
- `Failed to open log file`: The --log file, or its folder, cannot be created, for example because a file has the
  folder's name.
- `NuGetInstaller_InstallPackage - FAILED`: The self-tests could not download their test package
  ([[self-validation]]).
- `Unknown help card`: `{{tool}} help TOPIC` names no topic, and exits 2. The message lists the topics.

## Other symptoms

A run prints nothing: --silent hides almost all output, so read the exit code; 0 means success and 1 means any
error. Errors that stop the run, such as a package that no source has or a version that is not valid, are still
printed with --silent and are not written to the --log file (more in [[command-line]]).
