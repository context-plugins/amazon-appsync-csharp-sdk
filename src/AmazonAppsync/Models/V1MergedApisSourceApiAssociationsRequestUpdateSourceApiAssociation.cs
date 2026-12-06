using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record V1MergedApisSourceApiAssociationsRequestUpdateSourceApiAssociation
{
    /// <summary>
    /// The description field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceApiAssociationConfig")]
    public SourceApiAssociationConfig? SourceApiAssociationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
