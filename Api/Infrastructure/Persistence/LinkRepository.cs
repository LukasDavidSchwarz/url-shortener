using Domain;

namespace Infrastructure.Persistence;

public class LinkRepository : ILinkRepository
{
    private readonly AppDbContext _dbContext;

    public LinkRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task CreateAsync(Link link, CancellationToken ct = default)
    {
        var entity = LinkEntity.From(link);
        await _dbContext.Links.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
    }
}
