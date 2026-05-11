namespace Domain;

public interface ILinkReadRepository
{
    Task<Link?> FindLinkAsync(string slug, CancellationToken ct = default);
}
