using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;
using AmazonAppsync.Models.Enums;

namespace AmazonAppsync.Models;

public record V1ApisTypesRequestUpdateType
{
    /// <summary>
    /// The new definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definition")]
    public string? Definition { get; init; }

    /// <summary>
    /// The new type format: SDL or JSON.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatV1ApisTypesRequest Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
