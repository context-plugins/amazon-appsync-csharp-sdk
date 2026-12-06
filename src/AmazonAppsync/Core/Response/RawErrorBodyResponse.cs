using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAppsync.Core.ErrorResponse;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Core.Response;

internal sealed class RawErrorBodyResponse : IResponse<RawError>
{
    public static RawErrorBodyResponse Instance { get; } = new();

    private RawErrorBodyResponse() { }

    public HttpCompletionOption Completion => HttpCompletionOption.ResponseContentRead;

    public ValueTask<RawError> Map(ResponseContext context, CancellationToken cancellationToken) =>
        new(RawError.Create(context.Response, cancellationToken));
}
