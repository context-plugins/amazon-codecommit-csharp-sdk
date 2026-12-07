using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The replacement type to use when determining how to resolve the conflict.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplacementType>))]
public sealed class ReplacementType : OpenStringEnum<ReplacementType>
{
    private ReplacementType(string value) : base(value)
    {
    }

    public static readonly ReplacementType KeepBase = new("KEEP_BASE");

    public static readonly ReplacementType KeepSource = new("KEEP_SOURCE");

    public static readonly ReplacementType KeepDestination = new("KEEP_DESTINATION");

    public static readonly ReplacementType UseNewContent = new("USE_NEW_CONTENT");

    public TResult Match<TResult>(Func<TResult> onKeepBase,
        Func<TResult> onKeepSource,
        Func<TResult> onKeepDestination,
        Func<TResult> onUseNewContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeepBase => onKeepBase(),
            _ when this == KeepSource => onKeepSource(),
            _ when this == KeepDestination => onKeepDestination(),
            _ when this == UseNewContent => onUseNewContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeepBase,
        Action onKeepSource,
        Action onKeepDestination,
        Action onUseNewContent,
        Action<string> otherwise)
    {
        if (this == KeepBase) onKeepBase();
        else if (this == KeepSource) onKeepSource();
        else if (this == KeepDestination) onKeepDestination();
        else if (this == UseNewContent) onUseNewContent();
        else otherwise(Value);
    }
}
