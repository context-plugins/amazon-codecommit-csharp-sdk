using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitPullRequestApi>))]
public sealed class XAmzTargetAwsCodeCommitPullRequestApi : OpenStringEnum<XAmzTargetAwsCodeCommitPullRequestApi>
{
    private XAmzTargetAwsCodeCommitPullRequestApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitPullRequestApi CodeCommit20150413CreatePullRequest = new(
        "CodeCommit_20150413.CreatePullRequest");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreatePullRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413CreatePullRequest => onCodeCommit20150413CreatePullRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreatePullRequest, Action<string> otherwise)
    {
        if (this == CodeCommit20150413CreatePullRequest) onCodeCommit20150413CreatePullRequest();
        else otherwise(Value);
    }
}
