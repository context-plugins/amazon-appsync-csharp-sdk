using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record V1DomainnamesApiassociationRequest
{
    /// <summary>
    /// The API ID. Private APIs can not be associated with custom domains.
    /// </summary>
    [JsonPropertyName("apiId")]
    public required string ApiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
