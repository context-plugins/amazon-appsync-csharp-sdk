using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record Integration
{
    /// <summary>
    /// The unique name of the data source that has been configured on the API.
    /// </summary>
    [JsonPropertyName("dataSourceName")]
    public required string DataSourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaConfig")]
    public LambdaConfig? LambdaConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
