using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record ListGraphqlApisResponse
{
    /// <summary>
    /// The GraphqlApi objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("graphqlApis")]
    public IReadOnlyList<GraphqlApi>? GraphqlApis { get; init; }

    /// <summary>
    /// An identifier to pass in the next request to this operation to return the next set of items in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListGraphqlApisResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphqlApis.ValueEquals(other.GraphqlApis)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphqlApis);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
