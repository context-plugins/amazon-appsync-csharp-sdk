using AmazonAppsync.Models;

namespace AmazonAppsync.Requests.Apis;

/// <summary>
/// The inputs of the UpdateGraphqlApi operation.
/// </summary>
public sealed record UpdateGraphqlApiRequest
{
    /// <summary>
    /// The API ID.
    /// </summary>
    public required string ApiId { get; init; }

    public V1ApisRequestUpdateGraphqlApi? Body { get; init; }
}
