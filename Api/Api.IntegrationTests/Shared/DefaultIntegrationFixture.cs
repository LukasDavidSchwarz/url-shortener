using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Shared;

public abstract class DefaultIntegrationFixture
{
    protected WebApplicationFactory<Program> Factory = null!;
    protected HttpClient Client = null!;

    [SetUp]
    public virtual void SetUp()
    {
        Factory = new TestWebAppFactory();
        Client = Factory.CreateClient();
    }

    [TearDown]
    public virtual void TearDown()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}
