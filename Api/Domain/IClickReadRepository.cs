namespace Domain;

public interface IClickReadRepository
{
    Task<IReadOnlyList<Click>> GetClicksForSlugAsync(string slug, CancellationToken ct = default);
}
