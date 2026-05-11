using Domain.Shared;

namespace Domain.Links;

public class LinkDeactivator(ILinkReadRepository readRepository, ILinkWriteRepository writeRepository)
{
    public async Task<Result<bool>> DeactivateAsync(string slug, CancellationToken ct = default)
    {
        var link = await readRepository.FindLinkAsync(slug, ct);
        if (link is null)
        {
            return new NoMatchingLinkForSlugError();
        }
        if (link.IsDeactivated)
        {
            return new LinkIsDeactivatedError();
        }

        await writeRepository.UpdateAsync(link with { IsDeactivated = true }, ct);
        return true;
    }
}
