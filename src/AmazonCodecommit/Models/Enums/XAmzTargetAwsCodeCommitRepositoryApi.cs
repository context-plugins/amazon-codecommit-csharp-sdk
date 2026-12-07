using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitRepositoryApi>))]
public sealed class XAmzTargetAwsCodeCommitRepositoryApi : OpenStringEnum<XAmzTargetAwsCodeCommitRepositoryApi>
{
    private XAmzTargetAwsCodeCommitRepositoryApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitRepositoryApi CodeCommit20150413BatchGetRepositories = new(
        "CodeCommit_20150413.BatchGetRepositories");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413BatchGetRepositories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413BatchGetRepositories => onCodeCommit20150413BatchGetRepositories(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413BatchGetRepositories, Action<string> otherwise)
    {
        if (this == CodeCommit20150413BatchGetRepositories) onCodeCommit20150413BatchGetRepositories();
        else otherwise(Value);
    }
}
