namespace Domain;

public class Click
{
    public required Link Link { get; init; }
    public required string Referrer { get; init; }
    public required string UserAgent { get; init; }
    public required DateTime CreatedAt { get; init; }
}
