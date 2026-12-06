using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Enum;

namespace AmazonAppsync.Models.Enums;

/// <summary>
/// The new type format: SDL or JSON.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatV1ApisTypesRequest>))]
public sealed class FormatV1ApisTypesRequest : OpenStringEnum<FormatV1ApisTypesRequest>
{
    private FormatV1ApisTypesRequest(string value) : base(value)
    {
    }

    public static readonly FormatV1ApisTypesRequest Sdl = new("SDL");

    public static readonly FormatV1ApisTypesRequest Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onSdl, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sdl => onSdl(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onSdl, Action onJson, Action<string> otherwise)
    {
        if (this == Sdl) onSdl();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
