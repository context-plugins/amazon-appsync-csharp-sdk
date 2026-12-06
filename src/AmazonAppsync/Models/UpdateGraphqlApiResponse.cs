using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record UpdateGraphqlApiResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("graphqlApi")]
    public GraphqlApi? GraphqlApi { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
