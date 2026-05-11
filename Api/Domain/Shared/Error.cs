namespace Domain.Shared;

public abstract record Error
{
    public int HttpErrorCode { get; }

    protected Error(int httpErrorCode)
    {
        HttpErrorCode = httpErrorCode;
    }
}
