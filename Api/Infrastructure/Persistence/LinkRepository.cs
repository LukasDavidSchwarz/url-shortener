using Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class LinkRepository : ILinkWriteRepository, ILinkReadRepository
{
    private readonly AppDbContext _dbContext;

    public LinkRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> TryCreateAsync(Link link, CancellationToken ct = default)
    {
        var entity = LinkEntity.From(link);
        await _dbContext.Links.AddAsync(entity, ct);
        try
        {
            await _dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException dbEx) 
            when(dbEx.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 })
        {
            // slug is not unique
            return false;
        }
        return true;
    }

    public async Task<Link?> FindLinkAsync(string slug, CancellationToken ct)
    {
        var linkEntity = await _dbContext.Links.FirstOrDefaultAsync(link => link.Slug == slug, cancellationToken: ct);
        return linkEntity?.ToModel();
    }
}
