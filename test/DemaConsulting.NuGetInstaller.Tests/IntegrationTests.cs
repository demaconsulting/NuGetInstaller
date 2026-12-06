// Copyright (c) DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.IO.Compression;
using DemaConsulting.HelpCards.Catalog;
using DemaConsulting.HelpCards.Testing;
using DemaConsulting.NuGetInstaller.Cli;
using DemaConsulting.NuGetInstaller.Utilities;

namespace DemaConsulting.NuGetInstaller.Tests;

/// <summary>
///     Integration tests that run the NuGet Installer application through dotnet.
/// </summary>
public class IntegrationTests
{
    private readonly string _dllPath;

    /// <summary>
    ///     Initialize test by locating the NuGet Installer DLL.
    /// </summary>
    public IntegrationTests()
    {
        // The DLL should be in the same directory as the test assembly
        // because the test project references the main project
        var baseDir = AppContext.BaseDirectory;
        _dllPath = PathHelpers.SafePathCombine(baseDir, "DemaConsulting.NuGetInstaller.dll");

        Assert.True(File.Exists(_dllPath), $"Could not find NuGet Installer DLL at {_dllPath}");
    }

    /// <summary>
    ///     Test that version flag outputs version information.
    /// </summary>
    [Fact]
    public void NuGetInstaller_VersionFlag_FlagProvided_OutputsVersion()
    {
        // Act: run the tool with version flag
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--version");

        // Assert: verify version output and success exit code
        Assert.Equal(0, exitCode);
        Assert.False(string.IsNullOrWhiteSpace(output));
        Assert.DoesNotContain("Error", output);
        Assert.DoesNotContain("Copyright", output);
    }

    /// <summary>
    ///     Test that help flag outputs usage information.
    /// </summary>
    [Fact]
    public void NuGetInstaller_HelpFlag_FlagProvided_OutputsUsageInformation()
    {
        // Act: run the tool with the --help flag
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--help");

        // Assert: verify expected behavior
        Assert.Equal(0, exitCode);
        Assert.Contains("Usage:", output);
        Assert.Contains("Options:", output);
        Assert.Contains("--version", output);
    }

    /// <summary>
    ///     Test that validate flag runs self-validation.
    /// </summary>
    [Fact]
    public void NuGetInstaller_ValidateFlag_FlagProvided_RunsValidation()
    {
        // Act: run the tool with the --validate flag
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--validate");

        // Assert: verify expected behavior
        Assert.Equal(0, exitCode);
        Assert.Contains("Total Tests:", output);
        Assert.Contains("Passed:", output);
    }

    /// <summary>
    ///     Test that validate with results flag generates TRX file.
    /// </summary>
    [Fact]
    public void NuGetInstaller_ValidateWithResults_TrxExtension_GeneratesTrxFile()
    {
        // Arrange: setup test conditions
        var resultsFile = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}.trx");

        try
        {
            // Act: run the tool with --validate and --results flags (TRX file)
            var exitCode = Runner.Run(
                out var _,
                null,
                "dotnet",
                _dllPath,
                "--validate",
                "--results",
                resultsFile);

            // Assert: verify expected behavior
            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(resultsFile), "Results file was not created");

            var trxContent = File.ReadAllText(resultsFile);
            Assert.Contains("<TestRun", trxContent);
            Assert.Contains("</TestRun>", trxContent);
        }
        finally
        {
            if (File.Exists(resultsFile))
            {
                File.Delete(resultsFile);
            }
        }
    }

    /// <summary>
    ///     Test that silent flag suppresses output.
    /// </summary>
    [Fact]
    public void NuGetInstaller_SilentFlag_FlagProvided_SuppressesOutput()
    {
        // Act: run the tool with --silent and --version flags
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--silent",
            "--version");

        // Assert: verify expected behavior
        Assert.Equal(0, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected no output but got: {output}");
    }

    /// <summary>
    ///     Test that log flag writes output to file.
    /// </summary>
    [Fact]
    public void NuGetInstaller_LogFlag_FlagProvided_WritesOutputToFile()
    {
        // Arrange: setup test conditions
        var logFile = Path.GetTempFileName();

        try
        {
            // Act: execute the operation being tested (with --version to produce known output)
            var exitCode = Runner.Run(
                out var _,
                null,
                "dotnet",
                _dllPath,
                "--log",
                logFile,
                "--version");

            // Assert: verify expected behavior
            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(logFile), "Log file was not created");

            var logContent = File.ReadAllText(logFile);
            Assert.False(string.IsNullOrWhiteSpace(logContent), "Log file should contain output");
        }
        finally
        {
            if (File.Exists(logFile))
            {
                File.Delete(logFile);
            }
        }
    }

    /// <summary>
    ///     Test that validate with results flag generates JUnit XML file.
    /// </summary>
    [Fact]
    public void NuGetInstaller_ValidateWithResults_XmlExtension_GeneratesJUnitFile()
    {
        // Arrange: setup test conditions
        var resultsFile = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}.xml");

        try
        {
            // Act: run the tool with --validate and --results flags (JUnit XML file)
            var exitCode = Runner.Run(
                out var _,
                null,
                "dotnet",
                _dllPath,
                "--validate",
                "--results",
                resultsFile);

            // Assert: verify expected behavior
            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(resultsFile), "Results file was not created");

            var xmlContent = File.ReadAllText(resultsFile);
            Assert.Contains("<testsuites", xmlContent);
            Assert.Contains("</testsuites>", xmlContent);
        }
        finally
        {
            if (File.Exists(resultsFile))
            {
                File.Delete(resultsFile);
            }
        }
    }

    /// <summary>
    ///     Test that unknown argument returns error.
    /// </summary>
    [Fact]
    public void NuGetInstaller_UnknownArgument_InvalidFlag_ReturnsNonZeroExitCode()
    {
        // Act: run the tool with an unknown --unknown flag
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--unknown");

        // Assert: verify expected behavior
        Assert.NotEqual(0, exitCode);
        Assert.Contains("Error", output);
    }

    /// <summary>
    ///     Test that the tool installs NuGet packages from a packages.config file into the output directory.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_ValidConfig_ExtractsPackageToOutputDirectory()
    {
        // Arrange: create a temporary directory with a packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_install_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");
            File.WriteAllText(configPath,
                """
                <?xml version="1.0" encoding="utf-8"?>
                <packages>
                  <package id="DemaConsulting.NuGet.Caching" version="1.0.0" />
                </packages>
                """);

            // Act: run the tool to install packages into the temp directory
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                configPath,
                "-o",
                tempDir);

            // Assert: verify the tool exits successfully and the package is extracted
            Assert.Equal(0, exitCode);
            Assert.Contains("Installed", output);

            var expectedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
            Assert.True(Directory.Exists(expectedFolder),
                $"Package folder should exist at {expectedFolder}");
            Assert.NotEmpty(Directory.GetFileSystemEntries(expectedFolder));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that the tool uses {Id}/ folder naming when exclude-version flag is provided.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_ExcludeVersionFlag_UsesFlatFolderNaming()
    {
        // Arrange: create a temporary directory with a packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_excludeversion_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");
            File.WriteAllText(configPath,
                """
                <?xml version="1.0" encoding="utf-8"?>
                <packages>
                  <package id="DemaConsulting.NuGet.Caching" version="1.0.0" />
                </packages>
                """);

            // Act: run the tool with -x (exclude version) flag
            var exitCode = Runner.Run(
                out _,
                null,
                "dotnet",
                _dllPath,
                configPath,
                "-o",
                tempDir,
                "-x");

            // Assert: package folder uses {Id}/ naming, not {Id}.{Version}/
            Assert.Equal(0, exitCode);
            var expectedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching");
            Assert.True(Directory.Exists(expectedFolder),
                $"Version-less package folder should exist at {expectedFolder}");
            var versionedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
            Assert.False(Directory.Exists(versionedFolder),
                "Versioned package folder should not exist when -x flag is used");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that validate with depth flag adjusts heading depth of output.
    /// </summary>
    [Fact]
    public void NuGetInstaller_ValidateDepth_DepthFlagProvided_AdjustsHeadingDepth()
    {
        // Act: run with --validate and --depth 2
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--validate",
            "--depth",
            "2");

        // Assert: output contains level-2 heading
        Assert.Equal(0, exitCode);
        Assert.Contains("## ", output);
    }

    /// <summary>
    ///     Test that the tool skips packages whose output folder already exists.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_ExistingFolder_SkipsInstallation()
    {
        // Arrange: create a temporary directory, pre-create the package output folder
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_skip_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");
            File.WriteAllText(configPath,
                """
                <?xml version="1.0" encoding="utf-8"?>
                <packages>
                  <package id="DemaConsulting.NuGet.Caching" version="1.0.0" />
                </packages>
                """);

            // Pre-create the output folder to simulate an already-installed package
            var existingFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
            Directory.CreateDirectory(existingFolder);

            // Act: run the tool - it should skip the already-existing folder
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                configPath,
                "-o",
                tempDir);

            // Assert: exit code is 0 and the tool reports skipping
            Assert.Equal(0, exitCode);
            Assert.Contains("Skipping", output);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that the tool installs packages into the current working directory when no -o flag is given.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_DefaultOutputDirectory_InstallsToCurrentDirectory()
    {
        // Arrange: create a temporary directory to act as the working directory
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_cwd_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");
            File.WriteAllText(configPath,
                """
                <?xml version="1.0" encoding="utf-8"?>
                <packages>
                  <package id="DemaConsulting.NuGet.Caching" version="1.0.0" />
                </packages>
                """);

            // Act: run with tempDir as the working directory so the tool defaults output there
            var exitCode = Runner.Run(
                out _,
                tempDir,
                "dotnet",
                _dllPath,
                configPath);

            // Assert: tool exits successfully and the package is extracted to the working directory
            Assert.Equal(0, exitCode);
            var expectedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
            Assert.True(Directory.Exists(expectedFolder),
                $"Package folder should exist in the working directory at {expectedFolder}");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that the tool reports an error message for unrecognized arguments.
    /// </summary>
    [Fact]
    public void NuGetInstaller_UnknownArgument_InvalidFlag_ReportsErrorMessage()
    {
        // Act: run the tool with an unknown --unknown flag
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "--unknown");

        // Assert: tool reports an error message identifying the unrecognized flag
        Assert.NotEqual(0, exitCode);
        Assert.Contains("--unknown", output);
    }

    /// <summary>
    ///     Test that the tool reports an error when the packages.config file does not exist.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_MissingConfigFile_ReportsErrorAndReturnsNonZeroExitCode()
    {
        // Arrange: create a temporary directory without a packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_missing_file_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");

            // Act: run the tool against the nonexistent packages.config file
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                configPath,
                "-o",
                tempDir);

            // Assert: the tool reports a not-found error and returns a non-zero exit code
            Assert.NotEqual(0, exitCode);
            Assert.Contains("not found", output);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that the tool reports an error when the packages.config file contains malformed XML.
    /// </summary>
    [Fact]
    public void NuGetInstaller_InstallPackages_MalformedConfigFile_ReportsErrorAndReturnsNonZeroExitCode()
    {
        // Arrange: create a temporary directory with a malformed packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"integration_malformed_xml_test_{Guid.NewGuid()}");

        try
        {
            Directory.CreateDirectory(tempDir);
            var configPath = Path.Combine(tempDir, "packages.config");
            File.WriteAllText(configPath, "<packages><package id=\"test\" version=\"");

            // Act: run the tool against the malformed packages.config file
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                configPath,
                "-o",
                tempDir);

            // Assert: the tool reports the XmlException of the malformed file as an expected
            // error (see Program.IsExpectedError) and returns exit code 1, not a crash.
            Assert.Equal(1, exitCode);
            Assert.Contains("Error:", output);
            Assert.DoesNotContain("Unexpected error", output);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that the help verb lists the help topics.
    /// </summary>
    [Fact]
    public void NuGetInstaller_HelpTopics_HelpVerb_ListsTopics()
    {
        // Arrange: (none — constructor initializes _dllPath)

        // Act: run the tool with the help verb
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "help");

        // Assert: every topic is listed with its description under the topic index header, without the banner
        Assert.Equal(0, exitCode);
        Assert.Contains($"Help topics ({HelpCommand.ToolName} help <topic>):", output);
        foreach (var topic in HelpCommand.RootCardIds)
        {
            Assert.Contains($"\n{topic} ", output.Replace("\r\n", "\n"));
        }

        Assert.DoesNotContain("Copyright", output);
    }

    /// <summary>
    ///     Test that an unknown help topic returns the usage-error exit code.
    /// </summary>
    [Fact]
    public void NuGetInstaller_HelpTopics_UnknownTopic_ReturnsUsageError()
    {
        // Arrange: (none — constructor initializes _dllPath)

        // Act: ask for a topic that does not exist
        var exitCode = Runner.Run(
            out var output,
            null,
            "dotnet",
            _dllPath,
            "help",
            "no-such-topic");

        // Assert: exit code 2 and a message that names the topic
        Assert.Equal(2, exitCode);
        Assert.Contains("no-such-topic", output);
    }

    /// <summary>
    ///     Test that every command example in the help cards gives the result that its card states.
    /// </summary>
    [Fact]
    public void NuGetInstaller_HelpExamples_AllCommandExamples_GiveStatedResults()
    {
        // Arrange: the catalog the tool ships, the nuget.config that the examples use, and the folders of the
        // packages of their local folder feed
        var catalog = HelpCatalog.Create(HelpCommand.CreateOptions().GetCatalogConfiguration());
        var helpExamplesPath = PathHelpers.SafePathCombine(
            PathHelpers.SafePathCombine(AppContext.BaseDirectory, "TestData"),
            "HelpExamples");
        var exampleFiles = Directory.GetFiles(helpExamplesPath);
        var packageFolders = Directory.GetDirectories(PathHelpers.SafePathCombine(helpExamplesPath, "feed-content"));

        // Act: run every command example against the built tool in the runner's scratch folder; the runner
        // compares the exit codes and the 'expect' fragments. Before every command, the nuget.config is copied
        // in, so that the examples install from the local folder feed 'feed' into a local global packages
        // folder without a network, and each package folder is zipped into the feed as {Id}.{Version}.nupkg
        // (packages are not checked in). The packages.config files come from the source examples of the cards.
        var report = HelpExampleRunner.Run(catalog, invocation =>
        {
            foreach (var file in exampleFiles)
            {
                File.Copy(file, PathHelpers.SafePathCombine(invocation.WorkingDirectory, Path.GetFileName(file)), true);
            }

            var feedPath = PathHelpers.SafePathCombine(invocation.WorkingDirectory, "feed");
            Directory.CreateDirectory(feedPath);
            foreach (var folder in packageFolders)
            {
                var package = PathHelpers.SafePathCombine(feedPath, $"{Path.GetFileName(folder)}.nupkg");
                if (!File.Exists(package))
                {
                    ZipFile.CreateFromDirectory(folder, package);
                }
            }

            var exitCode = Runner.Run(
                out var output,
                invocation.WorkingDirectory,
                "dotnet",
                [_dllPath, .. invocation.Arguments]);
            return new HelpExampleOutcome(exitCode, output);
        });

        // Assert: the cards hold command examples, and every one gave the result its card states
        Assert.True(report.CommandsRun > 0, "The help cards contain no command examples.");
        report.AssertSucceeded();
    }

    /// <summary>
    ///     Test that --log and --results write into folders that do not exist yet, creating them.
    /// </summary>
    [Fact]
    public void NuGetInstaller_OutputFiles_MissingFolder_CreatesFolders()
    {
        // Arrange: log and results paths below folders that do not exist
        var rootDir = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}");
        var logFile = Path.Combine(rootDir, "logs", "tool.log");
        var resultsFile = Path.Combine(rootDir, "results", "validation.trx");

        try
        {
            // Act: run validation with both output files in missing folders
            var exitCode = Runner.Run(
                out var _,
                null,
                "dotnet",
                _dllPath,
                "--validate",
                "--log",
                logFile,
                "--results",
                resultsFile);

            // Assert: success, and both files were written into the new folders
            Assert.Equal(0, exitCode);
            Assert.Contains("Total Tests:", File.ReadAllText(logFile));
            Assert.Contains("<TestRun", File.ReadAllText(resultsFile));
        }
        finally
        {
            if (Directory.Exists(rootDir))
            {
                Directory.Delete(rootDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that a log folder that cannot be created is reported as an error with exit code 1.
    /// </summary>
    [Fact]
    public void NuGetInstaller_LogFlag_FolderCannotBeCreated_ReportsError()
    {
        // Arrange: a file that stands where the folder of the log file must be
        var blockingFile = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}.txt");
        File.WriteAllText(blockingFile, "not a folder");

        try
        {
            // Act: run the tool with a log file inside the blocking file
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                "--log",
                Path.Combine(blockingFile, "tool.log"));

            // Assert: a single error line and exit code 1, not a crash
            Assert.Equal(1, exitCode);
            Assert.StartsWith("Error: Failed to open log file", output.Trim());
            Assert.DoesNotContain("Unexpected error", output);
        }
        finally
        {
            File.Delete(blockingFile);
        }
    }

    /// <summary>
    ///     Test that a results folder that cannot be created is reported as an error with exit code 1.
    /// </summary>
    [Fact]
    public void NuGetInstaller_ResultsFlag_FolderCannotBeCreated_ReportsError()
    {
        // Arrange: a file that stands where the folder of the results file must be
        var blockingFile = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}.txt");
        File.WriteAllText(blockingFile, "not a folder");

        try
        {
            // Act: run validation with the results file inside the blocking file
            var exitCode = Runner.Run(
                out var output,
                null,
                "dotnet",
                _dllPath,
                "--validate",
                "--results",
                Path.Combine(blockingFile, "validation.trx"));

            // Assert: the tests ran, the write failure is an error line, and the exit code is 1, not a crash
            Assert.Equal(1, exitCode);
            Assert.Contains("Total Tests:", output);
            Assert.Contains("Error: Failed to write results file:", output);
            Assert.DoesNotContain("Unexpected error", output);
        }
        finally
        {
            File.Delete(blockingFile);
        }
    }

    /// <summary>
    ///     Test that an option of the tool given as the --log value is a missing-value error, not a file name.
    /// </summary>
    [Fact]
    public void NuGetInstaller_LogFlag_FollowedByOption_ReportsMissingValue()
    {
        // Arrange: an empty working folder, so a stray file named '--silent' would be visible
        var workDir = Path.Combine(Path.GetTempPath(), $"integration_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(workDir);

        try
        {
            // Act: run the tool with another option where the log file name belongs
            var exitCode = Runner.Run(
                out var output,
                workDir,
                "dotnet",
                _dllPath,
                "--log",
                "--silent");

            // Assert: exit code 1, the plain missing-value message, and no file created
            Assert.Equal(1, exitCode);
            Assert.Equal("Error: --log requires a filename argument", output.Trim());
            Assert.Empty(Directory.GetFileSystemEntries(workDir));
        }
        finally
        {
            Directory.Delete(workDir, true);
        }
    }
}
