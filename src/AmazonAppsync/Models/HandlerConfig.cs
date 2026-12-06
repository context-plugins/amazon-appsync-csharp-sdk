using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;
using AmazonAppsync.Models.Enums;

namespace AmazonAppsync.Models;

public record HandlerConfig
{
    /// <summary>
    /// The behavior for the handler.
    /// </summary>
    [JsonPropertyName("behavior")]
    public required Behavior Behavior
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("integration")]
    public required Integration Integration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
