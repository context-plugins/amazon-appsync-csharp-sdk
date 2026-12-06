using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record V1DataplaneEvaluatetemplateRequest
{
    /// <summary>
    /// The mapping template; this can be a request or response template. A template is required for this action.
    /// </summary>
    [JsonPropertyName("template")]
    public required string Template
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The map that holds all of the contextual information for your resolver invocation. A context is required for this action.
    /// </summary>
    [JsonPropertyName("context")]
    public required string Context
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
