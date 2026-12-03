## NuGet.Caching Verification

This document provides the verification evidence for the NuGet.Caching OTS software item.
Requirements for this OTS item are defined in the NuGet.Caching OTS Software Requirements document.

### Required Functionality

NuGet.Caching (`NuGetInstaller-OTS-NuGetCaching-Resolve`) shall return the global package cache folder
of a package version, downloading the package when needed from the package sources of the `nuget.config`
files that apply to a directory.

### Verification Approach

NuGet.Caching is a runtime library with no self-validation mode, so it is verified by the tests of
the tool, which install real packages through the real library.

### Test Scenarios

**Package resolution**: A package is resolved into the cache and extracted to the output directory,
in-process and by the built tool. This scenario is tested by
`PackageInstaller_InstallAsync_DefaultNaming_ExtractsPackageToVersionedFolder` and
`NuGetInstaller_InstallPackages_ValidConfig_ExtractsPackageToOutputDirectory`.

**Configuration discovery**: A package only available from a feed in a repository-local `nuget.config`
is installed when that file applies, and is not found when it does not. This scenario is tested by
`Program_Run_WithRepoLocalNugetConfigAboveNestedPackagesConfig_InstallsFromLocalSource` and
`Program_Run_WithoutRepoLocalNugetConfig_PackageNotFound_ThrowsInvalidOperationException`.
