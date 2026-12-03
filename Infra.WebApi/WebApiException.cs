namespace Infra.WebApi;

/// <summary>Any failure of a request to the remote service.</summary>
public sealed class WebApiException : InvalidOperationException
{
    public WebApiException(string message) : base(message) { }
    public WebApiException(string message, Exception inner) : base(message, inner) { }
}