using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record AppSyncRuntime
{
    /// <summary>
    /// The name of the runtime to use. Currently, the only allowed value is APPSYNC_JS.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; } = "APPSYNC_JS";

    /// <summary>
    /// The version of the runtime to use. Currently, the only allowed version is 1.0.0.
    /// </summary>
    [JsonPropertyName("runtimeVersion")]
    public required string RuntimeVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
