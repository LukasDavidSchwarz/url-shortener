using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Shared;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        
        builder.UseEnvironment("Production");
        string connectionString = DatabaseTestUtility.GetDbConnectionString();
        builder.UseSetting("ConnectionStrings:Database", connectionString);
    }
}
