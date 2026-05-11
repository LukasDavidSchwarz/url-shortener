
using Domain.Clicks;

namespace Infrastructure.Persistence;

internal class ClickEntity
{
    public Guid Id { get; private set; }
    public LinkEntity Link { get; private set; }
    public string Referrer { get; private set; }
    public string UserAgent { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ClickEntity() { }

    internal ClickEntity(Guid id, LinkEntity link, string referrer, string userAgent, DateTime createdAt)
    {
        Id = id;
        Link = link;
        Referrer = referrer;
        UserAgent = userAgent;
        CreatedAt = createdAt;
    }

    public Click ToModel()
    {
        return new Click
        {
            Link = Link.ToModel(),
            Referrer = Referrer,
            UserAgent = UserAgent,
            CreatedAt = CreatedAt
        };
    }

    public static ClickEntity From(Click click)
    {
        var linkEntity = LinkEntity.From(click.Link);
        return new ClickEntity(Guid.Empty, linkEntity, click.Referrer, click.UserAgent, click.CreatedAt);
    }
}
