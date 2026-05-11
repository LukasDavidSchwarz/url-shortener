using Domain;

namespace Infrastructure.Persistence;

internal class LinkEntity
{
    public string Slug { get; private set; } = null!;
    public string Url { get; private set; } = null!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public ICollection<ClickEntity> Clicks { get; private set; } = [];

    private LinkEntity() { }

    internal LinkEntity(string slug, string url, DateTime expiresAt, DateTime createdAt)
    {
        Slug = slug;
        Url = url;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public Link ToModel()
    {
        return new Link
        {
            Slug = Slug,
            Url = Url,
            ExpiresAt = ExpiresAt,
            CreatedAt = CreatedAt,
        };
    }

    public static LinkEntity From(Link link)
    {
        return new LinkEntity(link.Slug, link.Url, link.ExpiresAt, link.CreatedAt);
    }
}
