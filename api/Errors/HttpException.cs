using System.Net;

namespace Chorganize.Api.Errors;

public class HttpException : Exception
{
    public HttpException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
