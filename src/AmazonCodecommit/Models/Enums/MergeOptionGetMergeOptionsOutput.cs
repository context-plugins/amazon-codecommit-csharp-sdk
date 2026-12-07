using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MergeOptionGetMergeOptionsOutput>))]
public sealed class MergeOptionGetMergeOptionsOutput : OpenStringEnum<MergeOptionGetMergeOptionsOutput>
{
    private MergeOptionGetMergeOptionsOutput(string value) : base(value)
    {
    }

    public static readonly MergeOptionGetMergeOptionsOutput FastForwardMerge = new("FAST_FORWARD_MERGE");

    public static readonly MergeOptionGetMergeOptionsOutput SquashMerge = new("SQUASH_MERGE");

    public static readonly MergeOptionGetMergeOptionsOutput ThreeWayMerge = new("THREE_WAY_MERGE");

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
