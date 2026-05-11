using System.Net;
using System.Net.Http.Json;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class GetLinkShould
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private record Response(string slug, string short_url, string url, DateTime expires_at, DateTime created_at);

    [SetUp]
    public void SetUp()
    {
        _factory = new TestWebAppFactory();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task Return200_WithLinkMetadata_WhenSlugExists()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var expiresAt = DateTime.UtcNow + TimeSpan.FromDays(7);
        var createdAt = DateTime.UtcNow - TimeSpan.FromDays(1);
        var link = new LinkEntity(
            slug: "my-link",
            url: "https://www.example.com/some/long/path",
            expiresAt: expiresAt,
            createdAt: createdAt
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await _client.GetAsync($"/api/links/{link.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var response = await httpResponse.Content.ReadFromJsonAsync<Response>();
        response.Should().NotBeNull();
        response.slug.Should().Be(link.Slug);
        response.short_url.Should().Be($"{_client.BaseAddress}{link.Slug}");
        response.url.Should().Be(link.Url);
        response.expires_at.Should().BeCloseTo(expiresAt, TimeSpan.FromSeconds(1));
        response.created_at.Should().BeCloseTo(createdAt, TimeSpan.FromSeconds(1));
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Act
        var httpResponse = await _client.GetAsync("/api/links/non-existent-slug");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
