using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMergeOptions>))]
public sealed class XAmzTargetGetMergeOptions : OpenStringEnum<XAmzTargetGetMergeOptions>
{
    private XAmzTargetGetMergeOptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMergeOptions CodeCommit20150413GetMergeOptions = new(
        "CodeCommit_20150413.GetMergeOptions");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetMergeOptions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetMergeOptions => onCodeCommit20150413GetMergeOptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetMergeOptions, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetMergeOptions) onCodeCommit20150413GetMergeOptions();
        else otherwise(Value);
    }
}
