using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// In a comparison of commits or a pull request, whether the change is in the before or after of that comparison.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelativeFileVersion>))]
public sealed class RelativeFileVersion : OpenStringEnum<RelativeFileVersion>
{
    private RelativeFileVersion(string value) : base(value)
    {
    }

    public static readonly RelativeFileVersion Before = new("BEFORE");

    public static readonly RelativeFileVersion After = new("AFTER");

    public TResult Match<TResult>(Func<TResult> onBefore, Func<TResult> onAfter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ => otherwise(Value)
        };

    public void Match(Action onBefore, Action onAfter, Action<string> otherwise)
    {
        if (this == Before) onBefore();
        else if (this == After) onAfter();
        else otherwise(Value);
    }
}
