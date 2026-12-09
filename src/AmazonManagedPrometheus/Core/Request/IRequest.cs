using System.Net.Http;

namespace AmazonManagedPrometheus.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
