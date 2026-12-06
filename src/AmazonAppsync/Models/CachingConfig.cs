using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record CachingConfig
{
    /// <summary>
    /// The TTL in seconds for a resolver that has caching activated. Valid values are 1–3,600 seconds.
    /// </summary>
    [JsonPropertyName("ttl")]
    public required int Ttl { get; init; }

    /// <summary>
    /// The caching keys for a resolver that has caching activated. Valid values are entries from the $context.arguments, $context.source, and $context.identity maps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cachingKeys")]
    public IReadOnlyList<string>? CachingKeys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CachingConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ttl.ValueEquals(other.Ttl)
            && CachingKeys.ValueEquals(other.CachingKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ttl);
        hash.AddValue(CachingKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
