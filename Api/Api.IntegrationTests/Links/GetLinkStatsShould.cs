using System.Net;
using System.Net.Http.Json;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class GetLinkStatsShould
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private record ClicksPerDayResponse(DateOnly date, int count);
    private record TopReferrerResponse(string referrer, int count);
    private record TopUserAgentResponse(string userAgent, int count);
    private record StatsResponse(
        string slug,
        int total_clicks,
        IReadOnlyList<ClicksPerDayResponse> clicks_per_day,
        IReadOnlyList<TopReferrerResponse> top_referrers,
        IReadOnlyList<TopUserAgentResponse> top_user_agents);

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
    public async Task Return200_WithCorrectStats_WhenSlugHasClicks()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var link = new LinkEntity(
            slug: "stats-test",
            url: "https://www.example.com/some/path",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1)
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        var today = DateTime.UtcNow.Date;
        var yesterday = DateTime.UtcNow.Subtract(TimeSpan.FromDays(1)).Date;
        var twoDaysAgo = DateTime.UtcNow.Subtract(TimeSpan.FromDays(2)).Date;
        context.Clicks.AddRange(
            new ClickEntity(Guid.NewGuid(), link, "https://twitter.com/", "Chrome/120", today),
            new ClickEntity(Guid.NewGuid(), link, "https://twitter.com/", "Chrome/120", yesterday),
            new ClickEntity(Guid.NewGuid(), link, "https://google.com/", "Mozilla/5.0", yesterday),
            new ClickEntity(Guid.NewGuid(), link, "https://youtube.com/", "Mozilla/5.0", twoDaysAgo),
            new ClickEntity(Guid.NewGuid(), link, "https://wikipedia.org/", "Mozilla/5.0", today)
        );
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await _client.GetAsync($"/api/links/{link.Slug}/stats");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var response = await httpResponse.Content.ReadFromJsonAsync<StatsResponse>();
        response.Should().BeEquivalentTo(new StatsResponse(
            slug: link.Slug,
            total_clicks: 5,
            clicks_per_day: [
                new ClicksPerDayResponse(DateOnly.FromDateTime(today), 2),
                new ClicksPerDayResponse(DateOnly.FromDateTime(yesterday), 2),
                new ClicksPerDayResponse(DateOnly.FromDateTime(twoDaysAgo), 1)
            ],
            top_referrers: [
                new TopReferrerResponse("https://twitter.com/", 2),
                new TopReferrerResponse("https://google.com/", 1),
                new TopReferrerResponse("https://youtube.com/", 1),
                new TopReferrerResponse("https://wikipedia.org/", 1)
            ],
            top_user_agents: [
                new TopUserAgentResponse("Mozilla/5.0", 3),
                new TopUserAgentResponse("Chrome/120", 2)
            ]
        ));
    }

    [Test]
    public async Task Return200_WithEmptyStats_WhenSlugExistsButHasNoClicks()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        await using var context = DatabaseTestUtility.CreateContext();

        var link = new LinkEntity(
            slug: "no-clicks",
            url: "https://www.example.com/some/path",
            expiresAt: DateTime.UtcNow + TimeSpan.FromDays(1),
            createdAt: DateTime.UtcNow - TimeSpan.FromDays(1)
        );
        context.Links.Add(link);
        await context.SaveChangesAsync();

        // Act
        var httpResponse = await _client.GetAsync($"/api/links/{link.Slug}/stats");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var response = await httpResponse.Content.ReadFromJsonAsync<StatsResponse>();
        response.Should().BeEquivalentTo(new StatsResponse(
            slug: link.Slug,
            total_clicks: 0,
            clicks_per_day: [],
            top_referrers: [],
            top_user_agents: []
        ));
    }

    [Test]
    public async Task Return404_WhenSlugDoesNotExist()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();

        // Act
        var httpResponse = await _client.GetAsync("/api/links/unknown-slug/stats");

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
