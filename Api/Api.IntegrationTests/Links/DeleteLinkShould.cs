using System.Net;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class DeleteLinkShould : DefaultIntegrationFixture
{
    [Test]
    public async Task Return204_AndDeactivateLink_WhenSlugExists()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var link = new LinkEntity(
            slug: "to-deactivate",
            url: "https://www.example.com/some/path",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1),
            isDeactivated: false
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.DeleteAsync($"/api/links/{link.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var stored = await context.Links.AsNoTracking().FirstOrDefaultAsync(l => l.Slug == link.Slug);
        stored.Should().NotBeNull();
        stored.IsDeactivated.Should().BeTrue();
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();

        // Act
        var httpResponse = await Client.DeleteAsync("/api/links/non-existent-slug");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Return410_WhenLinkIsAlreadyDeactivated()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var link = new LinkEntity(
            slug: "already-deactivated",
            url: "https://www.example.com/some/path",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1),
            isDeactivated: true
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.DeleteAsync($"/api/links/{link.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Gone);
    }
}
