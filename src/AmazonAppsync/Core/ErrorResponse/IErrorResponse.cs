using System.Threading;
using System.Threading.Tasks;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
