using System.Net;
using System.Net.Http.Json;
using Api.IntegrationTests.Shared;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Links;

[TestFixture]
public class PostShould
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private record Request(string url, string slug, DateTime expires_at);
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
    public async Task Return201_WhenCreatingLinkWithExampleParameters()
    {
        // Arrange
        await DatabaseTestUtility.ClearAllTablesAsync();
        var request = new Request(
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            slug: "aktion-2025",
            expires_at: DateTime.UtcNow + TimeSpan.FromSeconds(2)
        );

        // Act
        var httpResponse = await _client.PostAsJsonAsync("/api/links", request);

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await httpResponse.Content.ReadFromJsonAsync<Response>();
        response.Should().NotBeNull();
        response.slug.Should().Be(request.slug);
        response.short_url.Should().Be($"{_client.BaseAddress}{request.slug}");
        response.url.Should().Be(request.url);
        response.expires_at.Should().Be(request.expires_at);
        response.created_at.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        httpResponse.Headers.Location?.ToString().Should().Be($"/{request.slug}");
    }

    [Test]
    public async Task Return409_WhenCreatingLinkWithExistingSlug()
    {
        // Arrange
        var request = new Request(
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            slug: "conflict-with-existing-slug",
            expires_at: DateTime.UtcNow + TimeSpan.FromSeconds(2)
        );

        // Act
        var httpResponse1 = await _client.PostAsJsonAsync("/api/links", request);
        httpResponse1.EnsureSuccessStatusCode();
        var httpResponse2 = await _client.PostAsJsonAsync("/api/links", request);

        // Assert
        httpResponse2.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Test]
    public async Task Return422_WhenPassedInSlugContainsReservedWord()
    {
        // Arrange
        var request = new Request(
            url: "https://www.example.com/sehr/langer/pfad?mit=parametern",
            slug: "admin-page",
            expires_at: DateTime.Parse("2025-12-31T23:59:59Z")
        );

        // Act
        var httpResponse = await _client.PostAsJsonAsync("/api/links", request);

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [TestCase("not-a-url")]
    [TestCase("ftp://wrong-protocol.com/path")]
    [TestCase("//missing-scheme.com")]
    [TestCase("http://")]
    [TestCase("")]
    public async Task Return422_WhenPassedInUrlIsSyntacticallyIncorrect(string invalidUrl)
    {
        // Arrange
        var request = new Request(
            url: invalidUrl,
            slug: "url-is-wrong",
            expires_at: DateTime.Parse("2025-12-31T23:59:59Z")
        );

        // Act
        var httpResponse = await _client.PostAsJsonAsync("/api/links", request);

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    public async Task Return422_WhenPassedInExpirationDateIsInThePast(string invalidUrl)
    {
        // Arrange
        var request = new Request(
            url: invalidUrl,
            slug: "expires-in-the-past",
            expires_at: DateTime.UtcNow - TimeSpan.FromSeconds(1)
        );

        // Act
        var httpResponse = await _client.PostAsJsonAsync("/api/links", request);

        // Assert
        httpResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
