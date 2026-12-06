using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record V2ApisChannelNamespacesRequestUpdateChannelNamespace
{
    /// <summary>
    /// The authorization mode to use for subscribing to messages on the channel namespace. This configuration overrides the default Api authorization configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscribeAuthModes")]
    public IReadOnlyList<AuthMode>? SubscribeAuthModes { get; init; }

    /// <summary>
    /// The authorization mode to use for publishing messages on the channel namespace. This configuration overrides the default Api authorization configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishAuthModes")]
    public IReadOnlyList<AuthMode>? PublishAuthModes { get; init; }

    /// <summary>
    /// The event handler functions that run custom business logic to process published events and subscribe requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeHandlers")]
    public string? CodeHandlers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("handlerConfigs")]
    public HandlerConfigs? HandlerConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2ApisChannelNamespacesRequestUpdateChannelNamespace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubscribeAuthModes.ValueEquals(other.SubscribeAuthModes)
            && PublishAuthModes.ValueEquals(other.PublishAuthModes)
            && CodeHandlers.ValueEquals(other.CodeHandlers)
            && HandlerConfigs.ValueEquals(other.HandlerConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubscribeAuthModes);
        hash.AddValue(PublishAuthModes);
        hash.AddValue(CodeHandlers);
        hash.AddValue(HandlerConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
