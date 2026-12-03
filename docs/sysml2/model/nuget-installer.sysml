package NuGetInstaller {
    public import NuGetInstaller_Program::*;
    public import NuGetInstaller_CliSubsystem::*;
    public import NuGetInstaller_NuGetSubsystem::*;
    public import NuGetInstaller_SelfTestSubsystem::*;
    public import NuGetInstaller_UtilitiesSubsystem::*;
    private import SoftwareItemMetadata::*;
    private import OtsDependencies::*;

    doc
    /*
     * NuGetInstaller is a cross-platform .NET command-line tool that installs
     * the NuGet packages listed in a `packages.config` file into a local output
     * directory, mirroring the behavior of `nuget.exe install`.
     */

    part def NuGetInstallerSystem {
        doc /* The NuGet Installer system as a whole. */

        metadata info : SoftwareInfo {
            testFiles = ("test/DemaConsulting.NuGetInstaller.Tests/IntegrationTests.cs");
            designFiles = ("docs/design/nuget-installer.md");
            verificationFiles = ("docs/verification/nuget-installer.md");
            requirementFiles = ("docs/reqstream/nuget-installer.yaml");
        }

        part program : Program;
        part cli : CliSubsystem;
        part nuget : NuGetSubsystem;
        part selfTest : SelfTestSubsystem;
        part utilities : UtilitiesSubsystem;
        part helpCards : HelpCards;
        part nuGetCaching : NuGetCaching;
        part testResults : TestResults;
    }
}
