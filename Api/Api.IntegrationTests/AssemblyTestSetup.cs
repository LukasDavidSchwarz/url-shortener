using Api.IntegrationTests.Shared;

[SetUpFixture]
// ReSharper disable once CheckNamespace
// This class MUST NOT be in any namespace in order for NUnit to run its setup and teardown only once for the assembly
public class AssemblyTestSetup
{
    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        await DatabaseTestUtility.RecreateDatabaseAsync();
    }

    [OneTimeTearDown]
    public void RunAfterAnyTests()
    {
    }
}
