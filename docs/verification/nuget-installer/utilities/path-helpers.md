### PathHelpers Unit Verification

#### Verification Strategy

The `PathHelpers` unit is verified using xUnit unit tests in `PathHelpersTests.cs`. Tests
call `PathHelpers.SafePathCombine` directly with a range of base path and relative path
combinations and assert on the returned combined path or the thrown exception type. Boundary
values include empty relative path, single-dot reference, nested sub-paths, and the
platform-specific Windows absolute path (verified only on Windows).

#### Test Environment

The `SafePathCombine` tests are pure unit tests with no file-system, network, or external service
dependencies — `SafePathCombine` operates only on in-memory strings. The `CreateParentDirectory` tests
create and delete folders under the system temporary folder. The Windows-absolute-path test is
conditionally executed only when running on Windows (via the `windows@` test trait), since
the pattern it rejects is not a meaningful absolute-path form on other platforms.

#### Acceptance Criteria

A unit test passes when `SafePathCombine` returns the expected combined path string for valid
inputs, or throws `ArgumentException` for a relative path that would escape the base path
(via `..` traversal, a rooted `/` path, or a Windows absolute path), or throws
`ArgumentNullException` when either argument is `null`.

#### Test Scenarios

##### Safe Combine Scenario

Tests verify correct combination for valid inputs and rejection for all documented dangerous
patterns.

Test methods:

- `PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly` — asserts a simple relative path
  is combined under the base path
- `PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException` — leading
  `../` traversal is rejected
- `PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException` — embedded `..`
  segment is rejected
- `PathHelpers_SafePathCombine_SlashRootedRelativePath_ThrowsArgumentException` — relative
  path starting with `/` is rejected
- `windows@PathHelpers_SafePathCombine_WindowsAbsolutePath_ThrowsArgumentException` — Windows
  absolute path (e.g. `C:\...`) is rejected (Windows only)
- `PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly` — asserts a multi-segment
  relative path is resolved correctly
- `PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly` — `.` reference
  is resolved to the base path
- `PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath` — empty relative path
  returns the base path unchanged
- `PathHelpers_SafePathCombine_DotDotPrefixedName_CombinesCorrectly` — a file name beginning
  with `..` that is not a traversal segment (e.g. `..myfile`) is accepted

##### Null Input Rejection Scenario

Tests verify that null arguments throw `ArgumentNullException`.

Test methods:

- `PathHelpers_SafePathCombine_NullBasePath_ThrowsArgumentNullException`
- `PathHelpers_SafePathCombine_NullRelativePath_ThrowsArgumentNullException`

##### Output Folder Scenario

Tests verify that `CreateParentDirectory` creates every missing folder of an output file path without
creating the file, leaves an existing folder unchanged, throws `IOException` when a file has the
folder's name, and rejects null, empty, and blank paths. These tests use temporary folders on the
file system.

Test methods:

- `PathHelpers_CreateParentDirectory_MissingFolder_CreatesFolder`
- `PathHelpers_CreateParentDirectory_ExistingFolder_KeepsContents`
- `PathHelpers_CreateParentDirectory_FolderIsFile_ThrowsIOException`
- `PathHelpers_CreateParentDirectory_NullPath_ThrowsArgumentNullException`
- `PathHelpers_CreateParentDirectory_EmptyPath_ThrowsArgumentException`

#### Coverage Summary

- `NuGetInstaller-PathHelpers-SafeCombine`:
  - `PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly`
  - `PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException`
  - `PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException`
  - `PathHelpers_SafePathCombine_SlashRootedRelativePath_ThrowsArgumentException`
  - `windows@PathHelpers_SafePathCombine_WindowsAbsolutePath_ThrowsArgumentException`
  - `PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly`
  - `PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly`
  - `PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath`
  - `PathHelpers_SafePathCombine_DotDotPrefixedName_CombinesCorrectly`
- `NuGetInstaller-PathHelpers-NullInputRejection`:
  - `PathHelpers_SafePathCombine_NullBasePath_ThrowsArgumentNullException`
  - `PathHelpers_SafePathCombine_NullRelativePath_ThrowsArgumentNullException`
- `NuGetInstaller-PathHelpers-OutputFolder`:
  - `PathHelpers_CreateParentDirectory_MissingFolder_CreatesFolder`
  - `PathHelpers_CreateParentDirectory_ExistingFolder_KeepsContents`
  - `PathHelpers_CreateParentDirectory_FolderIsFile_ThrowsIOException`
  - `PathHelpers_CreateParentDirectory_NullPath_ThrowsArgumentNullException`
  - `PathHelpers_CreateParentDirectory_EmptyPath_ThrowsArgumentException`
