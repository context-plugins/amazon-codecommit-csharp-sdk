using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUnreferencedMergeCommit>))]
public sealed class XAmzTargetCreateUnreferencedMergeCommit : OpenStringEnum<XAmzTargetCreateUnreferencedMergeCommit>
{
    private XAmzTargetCreateUnreferencedMergeCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUnreferencedMergeCommit CodeCommit20150413CreateUnreferencedMergeCommit = new(
        "CodeCommit_20150413.CreateUnreferencedMergeCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreateUnreferencedMergeCommit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413CreateUnreferencedMergeCommit => onCodeCommit20150413CreateUnreferencedMergeCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreateUnreferencedMergeCommit, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413CreateUnreferencedMergeCommit) onCodeCommit20150413CreateUnreferencedMergeCommit();
        else otherwise(Value);
    }
}
