using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record LambdaDataSourceConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the Lambda function.
    /// </summary>
    [JsonPropertyName("lambdaFunctionArn")]
    public required string LambdaFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
