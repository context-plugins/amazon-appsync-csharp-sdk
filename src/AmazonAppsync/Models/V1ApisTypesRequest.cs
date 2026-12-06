using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;
using AmazonAppsync.Models.Enums;

namespace AmazonAppsync.Models;

public record V1ApisTypesRequest
{
    /// <summary>
    /// The type definition, in GraphQL Schema Definition Language (SDL) format. For more information, see the GraphQL SDL documentation.
    /// </summary>
    [JsonPropertyName("definition")]
    public required string Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type format: SDL or JSON.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatAwsAppSyncTypesApi Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
