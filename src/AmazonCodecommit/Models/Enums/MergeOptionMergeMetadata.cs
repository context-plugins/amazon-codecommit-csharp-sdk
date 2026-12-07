using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The merge strategy used in the merge.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MergeOptionMergeMetadata>))]
public sealed class MergeOptionMergeMetadata : OpenStringEnum<MergeOptionMergeMetadata>
{
    private MergeOptionMergeMetadata(string value) : base(value)
    {
    }

    public static readonly MergeOptionMergeMetadata FastForwardMerge = new("FAST_FORWARD_MERGE");

    public static readonly MergeOptionMergeMetadata SquashMerge = new("SQUASH_MERGE");

    public static readonly MergeOptionMergeMetadata ThreeWayMerge = new("THREE_WAY_MERGE");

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
