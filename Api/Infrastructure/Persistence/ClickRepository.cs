using Domain;

namespace Infrastructure.Persistence;

public class ClickRepository(AppDbContext dbContext) : IClickWriteRepository
{
    public async Task CreateAsync(Click click, CancellationToken ct = default)
    {
        var linkEntity = await dbContext.Links.FindAsync([click.Link.Slug], ct);
        if (linkEntity == null)
        {
            throw new ArgumentOutOfRangeException(nameof(click), click,
                $"Referenced link entity {click.Link} does not exist in database.");
        }

        var entity = new ClickEntity(Guid.NewGuid(), linkEntity, click.Referrer, click.UserAgent, click.CreatedAt);
        await dbContext.Clicks.AddAsync(entity, ct);
        await dbContext.SaveChangesAsync(ct);
    }
}
