## NuGet.Caching OTS Design

This document describes the integration and usage design for the `NuGet.Caching` OTS software item
(the `DemaConsulting.NuGet.Caching` NuGet package).

### Purpose

NuGet.Caching resolves a package version into the NuGet global package cache. It reads the
applicable `nuget.config` files, downloads the package from the configured feeds when it is not yet
cached, and returns the cache folder that holds the `.nupkg` file. The tool then only extracts that
file. The package is produced by another DEMA Consulting repository and is treated as an OTS item.

### Features Used

- **`NuGetCache.EnsureCachedAsync(id, version, configRoot)`** — returns the global package cache
  folder of the package version, downloading the package first when needed. `configRoot` is the
  directory from which the applicable `nuget.config` files are discovered (the directory of the
  `packages.config` file); when it is `null`, the current directory is used.

### Integration Pattern

`PackageInstaller` is the only unit that uses the package. It calls `EnsureCachedAsync` once per
package entry, in parallel, and builds the `.nupkg` path from the returned folder with the lowercase
file name that the global package cache uses. Exceptions from the library (for example a package
that no feed provides) propagate to `Program`, which reports them as errors.

The tool project references the package directly and ships it with the tool. Upgrading it requires
a passing build and test run, including the tests that install real packages.
