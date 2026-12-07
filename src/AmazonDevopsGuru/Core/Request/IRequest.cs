using System.Net.Http;

namespace AmazonDevopsGuru.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
