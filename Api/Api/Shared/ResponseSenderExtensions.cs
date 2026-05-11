using Domain;
using FastEndpoints;

namespace Api.Shared;

public static class ResponseSenderExtensions
{
    public static async Task ErrorAsync<TRequest, TResponse>(this ResponseSender<TRequest, TResponse> sender,
        Error error,
        CancellationToken ct = default) 
        where TRequest : notnull
    {
        await sender.ErrorsAsync(error.HttpErrorCode, ct);
    }
}
