using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record UpdateDataSourceResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSource")]
    public DataSource? DataSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
