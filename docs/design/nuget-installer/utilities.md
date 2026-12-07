## Utilities Subsystem

![Utilities Structure](UtilitiesView.svg)

The `Utilities` subsystem provides shared utility functions for the NuGet Installer.
It supplies reusable, independently testable helpers that are consumed by other subsystems.

### Overview

The `Utilities` subsystem contains general-purpose helpers that do not belong to any
specific feature subsystem. Its primary responsibility is safe file-path manipulation,
protecting callers from path-traversal vulnerabilities when constructing paths from
external inputs, and creating the missing folder of an output file before it is written.

### Units

The `Utilities` subsystem contains the following software unit:

| Unit | File | Responsibility |
| --------------- | ---------------------------- | --------------------------------------------- |
| `PathHelpers` | `Utilities/PathHelpers.cs` | Safe path combination, traversal checks, and output folders. |

### Interfaces

The `Utilities` subsystem exposes the following interface to the rest of the tool:

| Interface | Direction | Description |
| ------------------------------- | ----------- | ------------------------------------------------------------------- |
| `PathHelpers.SafePathCombine` | Outbound | Combines paths, rejecting null inputs and traversal sequences. |
| `PathHelpers.CreateParentDirectory` | Outbound | Creates the missing folders of an output file path. |

### Design

`PathHelpers` implements safe path combination as a single stateless algorithm; there is no
internal collaboration between multiple units to describe since the subsystem contains only
one unit. `PathHelpers.CreateParentDirectory` is the one place that prepares an output file path:
every output file the tool writes (the `--log` file opened by `Context` and the `--results` file
written by `Validation`) passes through it first, so a missing folder is created the same way
everywhere. The subsections below describe its external and internal dependencies, the error
conditions it detects, and the algorithm it uses to defeat path-traversal attempts.

#### Interactions

`PathHelpers` has no dependencies on other tool units or subsystems. It uses only .NET base
class library types (`Path`, `Directory`, `ArgumentNullException`).

#### Error Handling

`SafePathCombine` throws the following exceptions:

| Exception | Condition |
| -------------------------- | ------------------------------------------------------------------------------------- |
| `ArgumentNullException` | Either `basePath` or `relativePath` is `null`. |
| `ArgumentException` | The combined path would escape the base directory (path traversal detected). |
| `ArgumentException` | The resolved relative path is rooted (e.g., cross-drive reference on Windows). |
| `NotSupportedException` | A path component contains an unsupported character. |
| `PathTooLongException` | The resulting path exceeds the system's maximum path length. |

`CreateParentDirectory` throws `ArgumentNullException` for a null path and `ArgumentException` for an
empty, blank, or invalid path, and propagates `IOException` (for example, a file has the folder's
name), `UnauthorizedAccessException`, and `NotSupportedException` from the BCL. Callers report these
as an `Error:` message with exit code 1.

#### Algorithm

Both paths are resolved to absolute form via `Path.GetFullPath` before using
`Path.GetRelativePath` for containment checking. This avoids simple prefix-matching
vulnerabilities where a path such as `/base-dir-sibling` could falsely appear to be
inside `/base-dir`.
