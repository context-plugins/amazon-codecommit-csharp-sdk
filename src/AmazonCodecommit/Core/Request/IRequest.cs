using System.Net.Http;

namespace AmazonCodecommit.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
