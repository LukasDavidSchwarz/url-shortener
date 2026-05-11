namespace Domain.Links;

public interface ILinkWriteRepository
{
    /// <summary>
    /// Returns whether the creation succeeded.
    /// Only returns false when <see cref="Link.Slug"/> was not unique.
    /// </summary>
    Task<bool> TryCreateAsync(Link link, CancellationToken ct = default);

    /// <summary> Persists changes to an existing link. </summary>
    Task UpdateAsync(Link link, CancellationToken ct = default);
}
