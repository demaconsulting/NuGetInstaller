### PathHelpers Design

![Utilities Structure](UtilitiesView.svg)

#### Overview

`PathHelpers` is a static utility class for file paths. It creates the missing folder of an output
file before the file is written, and its safe path-combination method protects callers against
path-traversal attacks by verifying the resolved combined path stays
within the base directory. Note that `Path.GetFullPath` normalizes `.`/`..` segments but does
not resolve symlinks or reparse points, so this check guards against string-level traversal
only.

#### Class Structure

##### SafePathCombine Method

```csharp
internal static string SafePathCombine(string basePath, string relativePath)
```

Combines `basePath` and `relativePath` safely, ensuring the resulting path remains within
the base directory.

**Parameters:**

| Parameter | Type | Description |
| --- | --- | --- |
| `basePath` | `string` | The base directory path. |
| `relativePath` | `string` | The relative path to append. |

**Validation steps:**

1. Reject null inputs via `ArgumentNullException.ThrowIfNull`.
2. Combine the paths with `Path.Combine` to produce the candidate path (preserving the
   caller's relative/absolute style).
3. Resolve both `basePath` and the candidate to absolute form with `Path.GetFullPath`.
4. Compute `Path.GetRelativePath(absoluteBase, absoluteCombined)` and reject the input if
   the result is exactly `".."`, starts with `".."` followed by `Path.DirectorySeparatorChar`
   or `Path.AltDirectorySeparatorChar`, or is itself rooted (absolute), which would indicate
   the combined path escapes the base directory.
5. When a traversal is detected, throw `ArgumentException` identifying `relativePath` as
   the problematic parameter.

##### CreateParentDirectory Method

```csharp
internal static void CreateParentDirectory(string filePath)
```

Creates the folder that will hold an output file. `filePath` is absolute or relative to the current
directory. Steps: (1) reject a null, empty, or blank path via `ArgumentException.ThrowIfNullOrWhiteSpace`;
(2) resolve the path with `Path.GetFullPath` and take its folder with `Path.GetDirectoryName`, returning
when there is none (a root path); (3) call `Directory.CreateDirectory`, which creates every missing folder
and leaves an existing folder unchanged. The file itself is not created. Callers: `Context` (before
opening the log file) and `Validation` (before writing the results file).

#### Design Decisions

- **`Path.GetRelativePath` for containment check**: Using `GetRelativePath` to verify
  containment handles root paths (e.g. `/`, `C:\`), platform case-sensitivity, and
  directory-separator normalization natively. The containment test should treat `..` as an
  escaping segment only when it is the entire relative result or is followed by a directory
  separator, avoiding false positives for valid in-base names such as `..data`.
- **Post-combine canonical-path check**: Resolving paths after combining handles all traversal
  patterns — `../`, embedded `/../`, absolute-path overrides, and platform edge cases —
  without fragile pre-combine string inspection of `relativePath`.
- **`ArgumentException` on traversal**: When a traversal is detected, `SafePathCombine`
  throws `ArgumentException` identifying `relativePath` as the problematic parameter.
  Callers that need domain-specific error messages (e.g. zip-slip detection) should perform
  their own path validation before calling this method.
- **No logging or error accumulation**: `SafePathCombine` is a pure utility method that throws
  on invalid input; it does not interact with the `Context` or any output mechanism.

#### Error Handling

| Exception | Condition |
| --------------------------- | ---------------------------------------------------------------------------- |
| `ArgumentNullException` | `basePath` or `relativePath` is null. |
| `ArgumentException` | Resolved path escapes the base directory (traversal or rooted path). |
| `ArgumentException` | A path component is invalid (from `Path.Combine` or `Path.GetFullPath`). |
| `NotSupportedException` | A supplied path contains an unsupported format (propagated from `Path`). |
| `PathTooLongException` | The combined or resolved path exceeds the system-defined maximum length. |

`CreateParentDirectory` throws `ArgumentNullException` for a null path and `ArgumentException` for an
empty, blank, or invalid path, and propagates `IOException` (for example, a file has the folder's name),
`UnauthorizedAccessException`, and `NotSupportedException`. It does not report errors itself; callers turn
these exceptions into an `Error:` message and exit code 1.
