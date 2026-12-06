using AmazonAppsync.Models;

namespace AmazonAppsync.Requests.DomainNames;

/// <summary>
/// The inputs of the UpdateDomainName operation.
/// </summary>
public sealed record UpdateDomainNameRequest
{
    /// <summary>
    /// The domain name.
    /// </summary>
    public required string DomainName { get; init; }

    public V1DomainnamesRequestUpdateDomainName? Body { get; init; }
}
