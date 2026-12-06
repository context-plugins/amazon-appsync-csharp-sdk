using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Enum;

namespace AmazonAppsync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ApiTypeListGraphqlApis>))]
public sealed class ApiTypeListGraphqlApis : OpenStringEnum<ApiTypeListGraphqlApis>
{
    private ApiTypeListGraphqlApis(string value) : base(value)
    {
    }

    public static readonly ApiTypeListGraphqlApis Graphql = new("GRAPHQL");

    public static readonly ApiTypeListGraphqlApis Merged = new("MERGED");

    public TResult Match<TResult>(Func<TResult> onGraphql, Func<TResult> onMerged, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Graphql => onGraphql(),
            _ when this == Merged => onMerged(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraphql, Action onMerged, Action<string> otherwise)
    {
        if (this == Graphql) onGraphql();
        else if (this == Merged) onMerged();
        else otherwise(Value);
    }
}
