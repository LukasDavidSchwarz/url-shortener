namespace Domain;

public interface ILinkRepository
{
    Task CreateAsync(Link link, CancellationToken ct = default);
}
