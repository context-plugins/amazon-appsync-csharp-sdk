using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record ApiModel
{
    /// <summary>
    /// The Api ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiId")]
    public string? ApiId { get; init; }

    /// <summary>
    /// The name of the Api.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The owner contact information for the Api
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerContact")]
    public string? OwnerContact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The DNS records for the API. This will include an HTTP and a real-time endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dns")]
    public IReadOnlyDictionary<string, string>? Dns
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the Api.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiArn")]
    public string? ApiArn { get; init; }

    /// <summary>
    /// The date and time that the Api was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// A flag indicating whether to use X-Ray tracing for this Api.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("xrayEnabled")]
    public bool? XrayEnabled { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the WAF web access control list (web ACL) associated with this Api, if one exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wafWebAclArn")]
    public string? WafWebAclArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventConfig")]
    public EventConfig? EventConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApiId.ValueEquals(other.ApiId)
            && Name.ValueEquals(other.Name)
            && OwnerContact.ValueEquals(other.OwnerContact)
            && Tags.ValueEquals(other.Tags)
            && Dns.ValueEquals(other.Dns)
            && ApiArn.ValueEquals(other.ApiArn)
            && Created.ValueEquals(other.Created)
            && XrayEnabled.ValueEquals(other.XrayEnabled)
            && WafWebAclArn.ValueEquals(other.WafWebAclArn)
            && EventConfig.ValueEquals(other.EventConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApiId);
        hash.AddValue(Name);
        hash.AddValue(OwnerContact);
        hash.AddValue(Tags);
        hash.AddValue(Dns);
        hash.AddValue(ApiArn);
        hash.AddValue(Created);
        hash.AddValue(XrayEnabled);
        hash.AddValue(WafWebAclArn);
        hash.AddValue(EventConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
