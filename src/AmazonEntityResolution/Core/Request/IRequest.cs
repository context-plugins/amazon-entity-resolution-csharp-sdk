using System.Net.Http;

namespace AmazonEntityResolution.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
