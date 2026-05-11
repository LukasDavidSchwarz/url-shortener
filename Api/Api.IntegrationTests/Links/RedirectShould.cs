using System.Net;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class RedirectShould
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    
    [SetUp]
    public void SetUp()
    {
        _factory = new TestWebAppFactory();
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task Return301_WhenSlugIsActive_AndNotExpired()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        var context = DatabaseTestUtility.CreateContext();
        var existingLinkEntity = new LinkEntity(
            slug: "aktion-2025",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: DateTime.UtcNow - TimeSpan.FromDays(+1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(-1)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await _client.GetAsync($"/{existingLinkEntity.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
        httpResponse.Headers.Location.Should().Be(existingLinkEntity.Url);
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();

        // Act
        var httpResponse = await _client.GetAsync("/unknown-slug");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Test]
    public async Task Return410_WhenSlugIsExpired()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        var context = DatabaseTestUtility.CreateContext();
        var existingLinkEntity = new LinkEntity(
            slug: "expired-slug",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: DateTime.UtcNow - TimeSpan.FromMinutes(-1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(-2)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await _client.GetAsync($"/{existingLinkEntity.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Gone);
    }
}
