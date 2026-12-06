using System.Net.Http;

namespace AmazonAppsync.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
