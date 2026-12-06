using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Enum;

namespace AmazonAppsync.Models.Enums;

/// <summary>
/// The new data source type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeV1ApisDatasourcesRequestUpdateDataSource>))]
public sealed class TypeV1ApisDatasourcesRequestUpdateDataSource : OpenStringEnum<TypeV1ApisDatasourcesRequestUpdateDataSource>
{
    private TypeV1ApisDatasourcesRequestUpdateDataSource(string value) : base(value)
    {
    }

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AwsLambda = new("AWS_LAMBDA");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AmazonDynamodb = new("AMAZON_DYNAMODB");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AmazonElasticsearch = new(
        "AMAZON_ELASTICSEARCH");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource None = new("NONE");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource Http = new("HTTP");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource RelationalDatabase = new("RELATIONAL_DATABASE");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AmazonOpensearchService = new(
        "AMAZON_OPENSEARCH_SERVICE");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AmazonEventbridge = new("AMAZON_EVENTBRIDGE");

    public static readonly TypeV1ApisDatasourcesRequestUpdateDataSource AmazonBedrockRuntime = new(
        "AMAZON_BEDROCK_RUNTIME");

    public TResult Match<TResult>(Func<TResult> onAwsLambda,
        Func<TResult> onAmazonDynamodb,
        Func<TResult> onAmazonElasticsearch,
        Func<TResult> onNone,
        Func<TResult> onHttp,
        Func<TResult> onRelationalDatabase,
        Func<TResult> onAmazonOpensearchService,
        Func<TResult> onAmazonEventbridge,
        Func<TResult> onAmazonBedrockRuntime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsLambda => onAwsLambda(),
            _ when this == AmazonDynamodb => onAmazonDynamodb(),
            _ when this == AmazonElasticsearch => onAmazonElasticsearch(),
            _ when this == None => onNone(),
            _ when this == Http => onHttp(),
            _ when this == RelationalDatabase => onRelationalDatabase(),
            _ when this == AmazonOpensearchService => onAmazonOpensearchService(),
            _ when this == AmazonEventbridge => onAmazonEventbridge(),
            _ when this == AmazonBedrockRuntime => onAmazonBedrockRuntime(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsLambda,
        Action onAmazonDynamodb,
        Action onAmazonElasticsearch,
        Action onNone,
        Action onHttp,
        Action onRelationalDatabase,
        Action onAmazonOpensearchService,
        Action onAmazonEventbridge,
        Action onAmazonBedrockRuntime,
        Action<string> otherwise)
    {
        if (this == AwsLambda) onAwsLambda();
        else if (this == AmazonDynamodb) onAmazonDynamodb();
        else if (this == AmazonElasticsearch) onAmazonElasticsearch();
        else if (this == None) onNone();
        else if (this == Http) onHttp();
        else if (this == RelationalDatabase) onRelationalDatabase();
        else if (this == AmazonOpensearchService) onAmazonOpensearchService();
        else if (this == AmazonEventbridge) onAmazonEventbridge();
        else if (this == AmazonBedrockRuntime) onAmazonBedrockRuntime();
        else otherwise(Value);
    }
}
