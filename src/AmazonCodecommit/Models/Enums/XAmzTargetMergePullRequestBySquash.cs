using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergePullRequestBySquash>))]
public sealed class XAmzTargetMergePullRequestBySquash : OpenStringEnum<XAmzTargetMergePullRequestBySquash>
{
    private XAmzTargetMergePullRequestBySquash(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergePullRequestBySquash CodeCommit20150413MergePullRequestBySquash = new(
        "CodeCommit_20150413.MergePullRequestBySquash");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergePullRequestBySquash,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413MergePullRequestBySquash => onCodeCommit20150413MergePullRequestBySquash(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergePullRequestBySquash, Action<string> otherwise)
    {
        if (this == CodeCommit20150413MergePullRequestBySquash) onCodeCommit20150413MergePullRequestBySquash();
        else otherwise(Value);
    }
}
