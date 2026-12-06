using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record ApiKeyValidityOutOfBoundsExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
