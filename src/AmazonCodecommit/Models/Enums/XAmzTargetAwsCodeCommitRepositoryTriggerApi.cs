using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitRepositoryTriggerApi>))]
public sealed class XAmzTargetAwsCodeCommitRepositoryTriggerApi : OpenStringEnum<XAmzTargetAwsCodeCommitRepositoryTriggerApi>
{
    private XAmzTargetAwsCodeCommitRepositoryTriggerApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitRepositoryTriggerApi CodeCommit20150413GetRepositoryTriggers = new(
        "CodeCommit_20150413.GetRepositoryTriggers");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetRepositoryTriggers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetRepositoryTriggers => onCodeCommit20150413GetRepositoryTriggers(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetRepositoryTriggers, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetRepositoryTriggers) onCodeCommit20150413GetRepositoryTriggers();
        else otherwise(Value);
    }
}
