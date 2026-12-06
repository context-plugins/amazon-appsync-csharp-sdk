using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record EventConfig
{
    /// <summary>
    /// A list of authorization providers.
    /// </summary>
    [JsonPropertyName("authProviders")]
    public required IReadOnlyList<AuthProvider> AuthProviders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of valid authorization modes for the Event API connections.
    /// </summary>
    [JsonPropertyName("connectionAuthModes")]
    public required IReadOnlyList<AuthMode> ConnectionAuthModes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of valid authorization modes for the Event API publishing.
    /// </summary>
    [JsonPropertyName("defaultPublishAuthModes")]
    public required IReadOnlyList<AuthMode> DefaultPublishAuthModes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of valid authorization modes for the Event API subscriptions.
    /// </summary>
    [JsonPropertyName("defaultSubscribeAuthModes")]
    public required IReadOnlyList<AuthMode> DefaultSubscribeAuthModes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logConfig")]
    public EventLogConfig? LogConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthProviders.ValueEquals(other.AuthProviders)
            && ConnectionAuthModes.ValueEquals(other.ConnectionAuthModes)
            && DefaultPublishAuthModes.ValueEquals(other.DefaultPublishAuthModes)
            && DefaultSubscribeAuthModes.ValueEquals(other.DefaultSubscribeAuthModes)
            && LogConfig.ValueEquals(other.LogConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthProviders);
        hash.AddValue(ConnectionAuthModes);
        hash.AddValue(DefaultPublishAuthModes);
        hash.AddValue(DefaultSubscribeAuthModes);
        hash.AddValue(LogConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
