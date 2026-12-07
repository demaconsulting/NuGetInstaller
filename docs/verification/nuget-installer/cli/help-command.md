### HelpCommand Unit Verification

#### Verification Approach

`HelpCommand` is verified with unit tests defined in `HelpCommandTests.cs`. Each test creates a
help command with `HelpCommand.Create`, which writes to in-memory writers instead of the console.
No mocking is applied: the tests use the real help cards embedded in the tool assembly and the
real HelpCards library, a documented dependency of the unit.

#### Test Environment

N/A - standard test environment.

#### Acceptance Criteria

- All unit tests pass with zero failures.
- The help verb prints the topic index.
- The shipped catalog passes validation with warnings treated as errors.
- Every card prints in lines of at most 120 characters.
- The prose of every card printed at width 80 fits 80 characters.

#### Test Scenarios

**HelpCommand_TryRun_HelpVerb_PrintsTopicIndexAndReturnsZero**: `TryRun` is called with
`["help"]`; it answers with exit code 0 and the output carries the topic index header
(`Help topics (<tool> help <topic>):`) followed by one `id  description` row for every root topic.
This scenario is tested by `HelpCommand_TryRun_HelpVerb_PrintsTopicIndexAndReturnsZero`.

**HelpCommand_CreateOptions_ShippedCatalog_PassesValidation**: The catalog configuration from
`CreateOptions` is validated with warnings treated as errors; no defect is reported, which proves
that the root cards are exactly `RootCardIds`, that every card carries one purpose tag, and that
every command example parses as a command line of the tool. This scenario is tested by
`HelpCommand_CreateOptions_ShippedCatalog_PassesValidation`.

**HelpCommand_TryRun_EveryCard_FitsMaximumLineWidth**: Every card of the shipped catalog is
printed with its links and tokens expanded and a fixed, long prerelease version in place of the
build's version; each exits with code 0 and has no line longer than 120 characters. This scenario
is tested by `HelpCommand_TryRun_EveryCard_FitsMaximumLineWidth`.

**HelpCommand_TryRun_EveryCardAtTerminalWidth_ProseFitsTerminalWidth**: Every card of the shipped
catalog is printed in text format with `--width 80` and the same fixed version; each exits with
code 0 and has no line outside a fenced code block longer than 80 characters. This scenario is
tested by `HelpCommand_TryRun_EveryCardAtTerminalWidth_ProseFitsTerminalWidth`.

#### Coverage Summary

- `NuGetInstaller-HelpCommand-HelpVerb`:
  - `HelpCommand_TryRun_HelpVerb_PrintsTopicIndexAndReturnsZero`
- `NuGetInstaller-HelpCommand-ValidCards`:
  - `HelpCommand_CreateOptions_ShippedCatalog_PassesValidation`
- `NuGetInstaller-HelpCommand-LineWidth`:
  - `HelpCommand_TryRun_EveryCard_FitsMaximumLineWidth`
- `NuGetInstaller-HelpCommand-TerminalWidth`:
  - `HelpCommand_TryRun_EveryCardAtTerminalWidth_ProseFitsTerminalWidth`
