using Domain;

namespace Infrastructure.Persistence;

public class LinkEntity
{
    public string Slug { get; private set; } = null!;
    public string ShortUrl { get; private set; } = null!;
    public string Url { get; private set; } = null!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LinkEntity() { }

    public LinkEntity(string slug, string shortUrl, string url, DateTime expiresAt, DateTime createdAt)
    {
        Slug = slug;
        ShortUrl = shortUrl;
        Url = url;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public static LinkEntity From(Link link)
    {
        return new LinkEntity(link.Slug, link.ShortUrl, link.Url, link.ExpiresAt, link.CreatedAt);
    }
}
