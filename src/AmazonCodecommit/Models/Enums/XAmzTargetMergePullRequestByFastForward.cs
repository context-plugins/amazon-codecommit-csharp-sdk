using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergePullRequestByFastForward>))]
public sealed class XAmzTargetMergePullRequestByFastForward : OpenStringEnum<XAmzTargetMergePullRequestByFastForward>
{
    private XAmzTargetMergePullRequestByFastForward(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergePullRequestByFastForward CodeCommit20150413MergePullRequestByFastForward = new(
        "CodeCommit_20150413.MergePullRequestByFastForward");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergePullRequestByFastForward,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413MergePullRequestByFastForward => onCodeCommit20150413MergePullRequestByFastForward(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergePullRequestByFastForward, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413MergePullRequestByFastForward) onCodeCommit20150413MergePullRequestByFastForward();
        else otherwise(Value);
    }
}
