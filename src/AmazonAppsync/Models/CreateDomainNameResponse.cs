using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record CreateDomainNameResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainNameConfig")]
    public DomainNameConfig? DomainNameConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
