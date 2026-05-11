using System.Net;
using System.Net.Http.Json;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class GetLinkShould : DefaultIntegrationFixture
{
    private record Response(
        string slug,
        string short_url,
        string url,
        DateTime? expires_at,
        DateTime created_at,
        bool is_deactivated);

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
        var httpResponse = await Client.GetAsync($"/api/links/{link.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var response = await httpResponse.Content.ReadFromJsonAsync<Response>();
        response.Should().NotBeNull();
        response.slug.Should().Be(link.Slug);
        response.short_url.Should().Be($"{Client.BaseAddress}{link.Slug}");
        response.url.Should().Be(link.Url);
        response.expires_at.Should().BeCloseTo(expiresAt, TimeSpan.FromSeconds(1));
        response.created_at.Should().BeCloseTo(createdAt, TimeSpan.FromSeconds(1));
        response.is_deactivated.Should().BeFalse();
    }

    [Test]
    public async Task Return200_WithIsDeactivatedTrue_WhenLinkIsDeactivated()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var link = new LinkEntity(
            slug: "deactivated-link",
            url: "https://www.example.com/some/long/path",
            expiresAt: null,
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1),
            isDeactivated: true
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.GetAsync($"/api/links/{link.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var response = await httpResponse.Content.ReadFromJsonAsync<Response>();
        response.Should().NotBeNull();
        response.is_deactivated.Should().BeTrue();
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Act
        var httpResponse = await Client.GetAsync("/api/links/non-existent-slug");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
