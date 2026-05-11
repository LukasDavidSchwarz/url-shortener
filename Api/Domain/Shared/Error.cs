namespace Domain.Shared;

public abstract record Error(int HttpErrorCode, string Title, string Detail);
