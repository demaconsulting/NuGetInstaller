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

using DemaConsulting.NuGetInstaller.Cli;

namespace DemaConsulting.NuGetInstaller.Tests;

/// <summary>
///     Unit tests for the Program class.
/// </summary>
[Collection("Sequential")]
public class ProgramTests
{
    /// <summary>
    ///     Test that Run with version flag displays version only.
    /// </summary>
    [Fact]
    public void Program_Run_WithVersionFlag_DisplaysVersionOnly()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--version"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains(Program.Version, output);
            Assert.DoesNotContain("Copyright", output);
            Assert.DoesNotContain("NuGet Installer version", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with help flag displays usage information.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_DisplaysUsageInformation()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
            Assert.Contains("--version", output);
            Assert.Contains("--help", output);
            Assert.Contains($"{HelpCommand.ToolName} help [topic]", output);
            Assert.EndsWith(HelpCommand.Default.Footer, output.TrimEnd());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Main answers the help verb from the help cards before the options are parsed.
    /// </summary>
    [Fact]
    public void Program_Main_WithHelpVerb_PrintsHelpIndex()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);

            // Act: invoke Main with the help verb, which is not an option
            var result = Program.Main(["help"]);

            // Assert: the topic index is printed without the banner, and the exit code is success
            var output = outWriter.ToString();
            Assert.Equal(0, result);
            Assert.Contains($"Help topics ({HelpCommand.ToolName} help <topic>):", output);
            Assert.Contains(HelpCommand.RootCardIds[0], output);
            Assert.DoesNotContain("Copyright", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with validate flag runs validation.
    /// </summary>
    [Fact]
    public void Program_Run_WithValidateFlag_RunsValidation()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--validate"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Total Tests:", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with no arguments prints the application banner.
    /// </summary>
    [Fact]
    public void Program_Run_NoArguments_DisplaysBanner()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("NuGet Installer version", output);
            Assert.Contains("Copyright", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with the -v short version flag displays version only.
    /// </summary>
    [Fact]
    public void Program_Run_WithShortVersionFlag_DisplaysVersion()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-v"]);

            // Act: run the program
            Program.Run(context);

            // Assert: version text is in output
            Assert.Contains(Program.Version, outWriter.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with the -? short help flag displays usage information.
    /// </summary>
    [Fact]
    public void Program_Run_WithShortHelpFlag_QuestionMark_DisplaysUsageInformation()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-?"]);

            // Act: run the program
            Program.Run(context);

            // Assert: usage information is displayed
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with the -h short help flag displays usage information.
    /// </summary>
    [Fact]
    public void Program_Run_WithShortHelpFlag_H_DisplaysUsageInformation()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-h"]);

            // Act: run the program
            Program.Run(context);

            // Assert: usage information is displayed
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run installs packages when a valid packages.config is provided.
    /// </summary>
    [Fact]
    public void Program_Run_WithValidPackagesConfig_InstallsPackages()
    {
        // Arrange: create a temporary directory with a packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"program_install_test_{Guid.NewGuid()}");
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

            var originalOut = Console.Out;
            try
            {
                using var outWriter = new StringWriter();
                Console.SetOut(outWriter);
                using var context = Context.Create([configPath, "-o", tempDir]);

                // Act: run the program with a real packages.config and output directory
                Program.Run(context);

                // Assert: exit code is success and the package folder was extracted
                Assert.Equal(0, context.ExitCode);
                var expectedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
                Assert.True(Directory.Exists(expectedFolder),
                    $"Package folder should exist at {expectedFolder}");
            }
            finally
            {
                Console.SetOut(originalOut);
            }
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
    ///     Test that Run installs packages from the default packages.config when no special
    ///     flags are provided, exercising the documented default execution path.
    /// </summary>
    [Fact]
    public void Program_Run_WithNoFlags_InstallsPackagesFromDefaultConfigInCurrentDirectory()
    {
        // Arrange: create a temporary working directory with a default-named packages.config file
        var tempDir = Path.Combine(Path.GetTempPath(), $"program_default_install_test_{Guid.NewGuid()}");
        var originalDirectory = Directory.GetCurrentDirectory();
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
            Directory.SetCurrentDirectory(tempDir);

            var originalOut = Console.Out;
            try
            {
                using var outWriter = new StringWriter();
                Console.SetOut(outWriter);
                using var context = Context.Create([]);

                // Act: run the program with no flags from the temp working directory
                Program.Run(context);

                // Assert: exit code is success and the package folder was extracted into the
                // current directory using the default packages.config
                Assert.Equal(0, context.ExitCode);
                var expectedFolder = Path.Combine(tempDir, "DemaConsulting.NuGet.Caching.1.0.0");
                Assert.True(Directory.Exists(expectedFolder),
                    $"Package folder should exist at {expectedFolder}");
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that version property returns non-empty version string.
    /// </summary>
    [Fact]
    public void Program_Version_ReturnsNonEmptyString()
    {
        // Act: execute the operation being tested
        var version = Program.Version;

        // Assert: verify expected behavior
        Assert.False(string.IsNullOrWhiteSpace(version));
    }

    /// <summary>
    ///     Test that Run with a missing packages.config sets a non-zero exit code.
    /// </summary>
    [Fact]
    public void Program_Run_WithMissingPackagesConfig_ReturnsNonZeroExitCode()
    {
        // Arrange: context pointing to a packages.config that does not exist
        using var context = Context.Create(["non-existent-packages.config"]);

        // Act: run the program — RunToolLogic reports error when the file is missing
        Program.Run(context);

        // Assert: exit code is non-zero when packages.config is missing
        Assert.Equal(1, context.ExitCode);
    }

    /// <summary>
    ///     Test that Main prints an argument error as exactly 'Error: ' and the intended message.
    /// </summary>
    [Fact]
    public void Program_Main_WithInvalidArgs_ReportsErrorWithoutParameterName()
    {
        // Arrange: capture stderr
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with an invalid argument
            var result = Program.Main(["--invalid-argument"]);

            // Assert: exit code 1 and the message carries no "(Parameter 'args')" suffix
            Assert.Equal(1, result);
            Assert.Equal("Error: Unsupported argument '--invalid-argument'", errWriter.ToString().Trim());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test that Main reports a file failure (a log file that cannot be opened) as one 'Error:' line with exit code 1.
    /// </summary>
    [Fact]
    public void Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne()
    {
        // Arrange: a file that stands where the folder of the log file must be; capture stderr
        var blockingFile = Path.Combine(Path.GetTempPath(), $"program_test_{Guid.NewGuid()}.txt");
        File.WriteAllText(blockingFile, "not a folder");
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with a log file that cannot be created
            var result = Program.Main(["--log", Path.Combine(blockingFile, "tool.log")]);

            // Assert: Main's expected-error catch printed one 'Error:' line and returned 1
            var error = errWriter.ToString().Trim();
            Assert.Equal(1, result);
            Assert.StartsWith("Error: Failed to open log file", error);
            Assert.Single(error.Split('\n'));
        }
        finally
        {
            Console.SetError(originalError);
            File.Delete(blockingFile);
        }
    }

    /// <summary>
    ///     Test that the classification used by Main's expected-error catch includes every argument, file, data,
    ///     and feed failure type.
    /// </summary>
    /// <remarks>
    ///     Only the classification is verified here. Main's catch, stderr format, and exit code are verified
    ///     end to end by the Program_Main_* tests and by the malformed packages.config integration test.
    /// </remarks>
    [Fact]
    public void Program_IsExpectedError_ExpectedFailure_ReturnsTrue()
    {
        // Arrange: one failure of every expected kind, including IOException subclasses
        Exception[] failures =
        [
            new ArgumentException("message"),
            new InvalidOperationException("message"),
            new IOException("message"),
            new FileNotFoundException("message"),
            new DirectoryNotFoundException("message"),
            new UnauthorizedAccessException("message"),
            new FormatException("message"),
            new InvalidDataException("message"),
            new System.Xml.XmlException("message"),
            new System.Net.Http.HttpRequestException("message")
        ];

        // Act & Assert: each is classed as an expected error
        Assert.All(failures, failure => Assert.True(Program.IsExpectedError(failure), failure.GetType().Name));
    }

    /// <summary>
    ///     Test that a programming fault is not classed as an expected error.
    /// </summary>
    [Fact]
    public void Program_IsExpectedError_UnexpectedFailure_ReturnsFalse()
    {
        // Arrange: a failure that indicates a defect, not bad input
        var exception = new NullReferenceException("message");

        // Act: classify the failure
        var expected = Program.IsExpectedError(exception);

        // Assert: it is not classed as expected, so it stays on the unexpected-error path
        Assert.False(expected);
    }
}
