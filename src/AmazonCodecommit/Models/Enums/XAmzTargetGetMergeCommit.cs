using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMergeCommit>))]
public sealed class XAmzTargetGetMergeCommit : OpenStringEnum<XAmzTargetGetMergeCommit>
{
    private XAmzTargetGetMergeCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMergeCommit CodeCommit20150413GetMergeCommit = new(
        "CodeCommit_20150413.GetMergeCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetMergeCommit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetMergeCommit => onCodeCommit20150413GetMergeCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetMergeCommit, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetMergeCommit) onCodeCommit20150413GetMergeCommit();
        else otherwise(Value);
    }
}
