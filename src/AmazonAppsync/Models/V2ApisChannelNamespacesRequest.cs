using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record V2ApisChannelNamespacesRequest
{
    /// <summary>
    /// The name of the ChannelNamespace. This name must be unique within the Api
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("handlerConfigs")]
    public HandlerConfigs? HandlerConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2ApisChannelNamespacesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && SubscribeAuthModes.ValueEquals(other.SubscribeAuthModes)
            && PublishAuthModes.ValueEquals(other.PublishAuthModes)
            && CodeHandlers.ValueEquals(other.CodeHandlers)
            && Tags.ValueEquals(other.Tags)
            && HandlerConfigs.ValueEquals(other.HandlerConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(SubscribeAuthModes);
        hash.AddValue(PublishAuthModes);
        hash.AddValue(CodeHandlers);
        hash.AddValue(Tags);
        hash.AddValue(HandlerConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
