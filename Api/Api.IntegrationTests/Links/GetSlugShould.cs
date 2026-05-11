using System.Net;
using System.Net.Http.Headers;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class GetSlugShould : DefaultIntegrationFixture
{
    public override void SetUp()
    {
        base.SetUp();
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [Test]
    public async Task Redirect_WhenLinkIsActive_AndNotExpired()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();
        
        var existingLinkEntity = new LinkEntity(
            slug: "aktion-2025",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.GetAsync($"/{existingLinkEntity.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
        httpResponse.Headers.Location.Should().Be(existingLinkEntity.Url);
    }

    [Test]
    public async Task Redirect_WhenLinkIsActive_AndHasNoExpiration()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();
        
        var existingLinkEntity = new LinkEntity(
            slug: "aktion-2025",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: null,
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.GetAsync($"/{existingLinkEntity.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
        httpResponse.Headers.Location.Should().Be(existingLinkEntity.Url);
    }

    [Test]
    public async Task LogRedirection()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();
        
        var existingLinkEntity = new LinkEntity(
            slug: "aktion-2025",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        const string referrer = "https://twitter.com/";
        const string userAgent = "Mozilla/5.0";
        var request = new HttpRequestMessage {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"/{existingLinkEntity.Slug}"),
            Headers = {
                Referrer = new Uri(referrer),
                UserAgent = { ProductInfoHeaderValue.Parse(userAgent) }
            }
        };

        // Act
        _ = await Client.SendAsync(request);
        await Task.Delay(TimeSpan.FromSeconds(0.5)); // wait for non-blocking creation of click

        // Assert
        var allClicks = await context.Clicks
            .AsNoTracking()
            .Include(c => c.Link)
            .ToListAsync();
        allClicks.Should().ContainSingle();
        var click = allClicks.First();
        click.Link.Should().BeEquivalentTo(existingLinkEntity, config 
            => config.Excluding(l => l.Clicks));
        click.Referrer.Should().Be(referrer);
        click.UserAgent.Should().Be(userAgent);
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();

        // Act
        var httpResponse = await Client.GetAsync("/unknown-slug");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Test]
    public async Task Return410_WhenLinkIsExpired()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        var context = DatabaseTestUtility.CreateContext();
        
        var existingLinkEntity = new LinkEntity(
            slug: "expired-slug",
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            expiresAt: DateTime.UtcNow - TimeSpan.FromMinutes(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(2)
        );
        context.Links.Add(existingLinkEntity);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await Client.GetAsync($"/{existingLinkEntity.Slug}");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Gone);
    }
}
