---
title: Command-line options
summary: Every option of the tool, the order of a run, and the exit codes.
aliases:
  - options
  - flags
  - arguments
  - usage
  - exit-codes
tags:
  - reference
order: 2
see-also:
  - packages-config
  - output-folders
  - self-validation
examples:
  - name: usage
    kind: command
    language: shell
    description: Print the short usage text. It ends with a pointer to this help.
    content: '{{tool}} --help'
    expect: "Run '{{tool}} help' for topics and examples."
  - name: silent-log
    kind: command
    language: shell
    description: Hide the console output and keep it in a log file.
    content: '{{tool}} --silent --log output.log --version'
  - name: unknown-option
    kind: command
    language: shell
    description: An unknown argument is an error, printed even with --silent. Exits 1.
    content: '{{tool}} --silent --unknown'
    exit: 1
    expect: "Error: Unsupported argument '--unknown'"
  - name: missing-value
    kind: command
    language: shell
    description: An option without its value is an error. Exits 1.
    content: '{{tool}} -o'
    exit: 1
    expect: 'Error: -o requires a directory argument'
---
`{{tool}} [FILE] [options]` installs the packages that the packages.config file FILE lists; without FILE, it reads
packages.config in the current folder. Every operation is an option; the only command is `{{tool}} help`. Common
runs:

```shell
{{tool}} packages.config -o packages
{{tool}} packages.config -o packages -x
{{tool}} packages.config -o packages --silent --log install.log
```

## Options

- FILE: The packages.config file to read: an argument that does not start with `-`. When several are given, the
  last one is used.
- -o DIR, -OutputDirectory DIR: Install into DIR; default the current folder ([[output-folders]]).
- -x, -ExcludeVersion: Name each package folder ID, not ID.VERSION.
- --silent: Hide console output. Errors still exit 1.
- --log FILE: Also write the output to FILE, replacing it. A missing folder is created.
- --validate: Run the self-tests ([[self-validation]]).
- --results FILE: With --validate, save the results as TRX (.trx) or JUnit (.xml). --result is the same.
- --depth N: First heading level of the self-test report, 1 to 6; default 1.
- -v, --version: Print only the version.
- -?, -h, --help: Print the short usage text.

Write the options exactly as shown: they are case-sensitive, and -o, -OutputDirectory, -x, and -ExcludeVersion take
one dash.

## Order of a run

--version, when all arguments are valid, prints only the version and skips everything else; with --silent and
--log, the version goes to the log file only (example: [[#silent-log]]). Without --version, the tool prints a banner,
then handles the first of --help, --validate, or the install.

## Errors and exit codes

An unknown argument or an option without its value prints `Error: ...` and exits 1 (examples: [[#unknown-option]],
[[#missing-value]]). A value that starts with `-` counts as missing, so `--log --silent` is an error, and so is a
--depth outside 1 to 6.

Errors that stop the run print `Error: MESSAGE` and exit 1: a wrong argument, a log file that cannot be opened, an
invalid packages.config, or a package that cannot be installed. They are printed even with --silent and are never
logged. A missing packages.config file, a failed self-test, and a results file that cannot be written follow --silent
and --log instead, and also exit 1.

- 0: Success.
- 1: An error: a wrong argument, a log file that cannot be opened, a missing or invalid packages.config, a package
  or version that no source has, a failed self-test, or a results file problem.
- 2: A wrong use of help, such as an unknown topic ([[troubleshooting]]).

## Help

help is a command, not an option, and must be the first argument, in any letter case. --silent and --log do not
apply to it. To install from a packages.config file named help, give its path as ./help.
