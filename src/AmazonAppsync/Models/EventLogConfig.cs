using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;
using AmazonAppsync.Models.Enums;

namespace AmazonAppsync.Models;

public record EventLogConfig
{
    /// <summary>
    /// The type of information to log for the Event API.
    /// </summary>
    [JsonPropertyName("logLevel")]
    public required LogLevelEnum LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM service role that AppSync assumes to publish CloudWatch Logs in your account.
    /// </summary>
    [JsonPropertyName("cloudWatchLogsRoleArn")]
    public required string CloudWatchLogsRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
