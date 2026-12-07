using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The merge option or strategy you want to use to merge the code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MergeOption>))]
public sealed class MergeOption : OpenStringEnum<MergeOption>
{
    private MergeOption(string value) : base(value)
    {
    }

    public static readonly MergeOption FastForwardMerge = new("FAST_FORWARD_MERGE");

    public static readonly MergeOption SquashMerge = new("SQUASH_MERGE");

    public static readonly MergeOption ThreeWayMerge = new("THREE_WAY_MERGE");

    public TResult Match<TResult>(Func<TResult> onFastForwardMerge,
        Func<TResult> onSquashMerge,
        Func<TResult> onThreeWayMerge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FastForwardMerge => onFastForwardMerge(),
            _ when this == SquashMerge => onSquashMerge(),
            _ when this == ThreeWayMerge => onThreeWayMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onFastForwardMerge, Action onSquashMerge, Action onThreeWayMerge, Action<string> otherwise)
    {
        if (this == FastForwardMerge) onFastForwardMerge();
        else if (this == SquashMerge) onSquashMerge();
        else if (this == ThreeWayMerge) onThreeWayMerge();
        else otherwise(Value);
    }
}
