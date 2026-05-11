namespace Domain.Links;

public record Link
{
    public required string Slug { get; init; }
    public required string Url { get; init; }
    public required DateTime? ExpiresAt { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required bool IsDeactivated { get; init; }
}
