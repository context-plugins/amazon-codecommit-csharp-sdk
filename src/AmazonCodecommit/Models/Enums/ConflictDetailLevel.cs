using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The level of conflict detail to use. If unspecified, the default FILE_LEVEL is used, which returns a not-mergeable result if the same file has differences in both branches. If LINE_LEVEL is specified, a conflict is considered not mergeable if the same file in both branches has differences on the same line.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConflictDetailLevel>))]
public sealed class ConflictDetailLevel : OpenStringEnum<ConflictDetailLevel>
{
    private ConflictDetailLevel(string value) : base(value)
    {
    }

    public static readonly ConflictDetailLevel FileLevel = new("FILE_LEVEL");

    public static readonly ConflictDetailLevel LineLevel = new("LINE_LEVEL");

    public TResult Match<TResult>(Func<TResult> onFileLevel,
        Func<TResult> onLineLevel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FileLevel => onFileLevel(),
            _ when this == LineLevel => onLineLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onFileLevel, Action onLineLevel, Action<string> otherwise)
    {
        if (this == FileLevel) onFileLevel();
        else if (this == LineLevel) onLineLevel();
        else otherwise(Value);
    }
}
