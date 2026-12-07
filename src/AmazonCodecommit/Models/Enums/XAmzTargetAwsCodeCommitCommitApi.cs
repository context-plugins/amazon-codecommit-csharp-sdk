using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitCommitApi>))]
public sealed class XAmzTargetAwsCodeCommitCommitApi : OpenStringEnum<XAmzTargetAwsCodeCommitCommitApi>
{
    private XAmzTargetAwsCodeCommitCommitApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitCommitApi CodeCommit20150413BatchGetCommits = new(
        "CodeCommit_20150413.BatchGetCommits");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413BatchGetCommits, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413BatchGetCommits => onCodeCommit20150413BatchGetCommits(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413BatchGetCommits, Action<string> otherwise)
    {
        if (this == CodeCommit20150413BatchGetCommits) onCodeCommit20150413BatchGetCommits();
        else otherwise(Value);
    }
}
