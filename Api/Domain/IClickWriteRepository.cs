namespace Domain;

public interface IClickWriteRepository
{
    Task CreateAsync(Click click, CancellationToken ct = default);
}
