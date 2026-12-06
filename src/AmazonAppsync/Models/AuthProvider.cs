using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;
using AmazonAppsync.Models.Enums;

namespace AmazonAppsync.Models;

public record AuthProvider
{
    /// <summary>
    /// The authorization type.
    /// </summary>
    [JsonPropertyName("authType")]
    public required AuthType AuthType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cognitoConfig")]
    public CognitoConfig? CognitoConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openIDConnectConfig")]
    public OpenIdConnectConfig? OpenIdConnectConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaAuthorizerConfig")]
    public LambdaAuthorizerConfig? LambdaAuthorizerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
