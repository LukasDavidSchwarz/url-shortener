using Domain.Links;

namespace Infrastructure.Persistence;

internal class LinkEntity
{
    public string Slug { get; private set; } = null!;
    public string Url { get; private set; } = null!;
    public DateTime? ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsDeactivated { get; private set; }
    public ICollection<ClickEntity> Clicks { get; private set; } = [];

    private LinkEntity() { }

    internal LinkEntity(string slug,
        string url,
        DateTime? expiresAt,
        DateTime createdAt,
        bool isDeactivated = false)
    {
        Slug = slug;
        Url = url;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
        IsDeactivated = isDeactivated;
    }

    internal void ApplyFrom(Link link)
    {
        IsDeactivated = link.IsDeactivated;
    }

    public Link ToModel()
    {
        return new Link
        {
            Slug = Slug,
            Url = Url,
            ExpiresAt = ExpiresAt,
            CreatedAt = CreatedAt,
            IsDeactivated = IsDeactivated,
        };
    }

    public static LinkEntity From(Link link)
    {
        return new LinkEntity(link.Slug, link.Url, link.ExpiresAt, link.CreatedAt, link.IsDeactivated);
    }
}
