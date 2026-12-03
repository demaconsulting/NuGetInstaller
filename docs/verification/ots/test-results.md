## TestResults Verification

This document provides the verification evidence for the TestResults OTS software item.
Requirements for this OTS item are defined in the TestResults OTS Software Requirements document.

### Required Functionality

TestResults (`NuGetInstaller-OTS-TestResults-Trx` and `NuGetInstaller-OTS-TestResults-JUnit`) shall
serialize the self-validation results to TRX and to JUnit XML.

### Verification Approach

TestResults is a runtime library with no self-validation mode, so it is verified by the tests of
the tool, which run the self-validation and check the results files written through the real
library.

### Test Scenarios

**TRX results**: Self-validation with a `.trx` results file writes a TRX file, in-process and by the
built tool. This scenario is tested by `Validation_Run_WithTrxResultsFile_WritesTrxFile` and
`NuGetInstaller_ValidateWithResults_TrxExtension_GeneratesTrxFile`.

**JUnit results**: Self-validation with an `.xml` results file writes a JUnit XML file, in-process and
by the built tool. This scenario is tested by `Validation_Run_WithXmlResultsFile_WritesXmlFile` and
`NuGetInstaller_ValidateWithResults_XmlExtension_GeneratesJUnitFile`.
