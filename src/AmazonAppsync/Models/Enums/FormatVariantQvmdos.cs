using System;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Enum;

namespace AmazonAppsync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FormatVariantQvmdos>))]
public sealed class FormatVariantQvmdos : OpenStringEnum<FormatVariantQvmdos>
{
    private FormatVariantQvmdos(string value) : base(value)
    {
    }

    public static readonly FormatVariantQvmdos Sdl = new("SDL");

    public static readonly FormatVariantQvmdos Json = new("JSON");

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
