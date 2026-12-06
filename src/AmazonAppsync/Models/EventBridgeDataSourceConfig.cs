using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record EventBridgeDataSourceConfig
{
    /// <summary>
    /// The ARN of the event bus. For more information about event buses, see Amazon EventBridge event buses.
    /// </summary>
    [JsonPropertyName("eventBusArn")]
    public required string EventBusArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
