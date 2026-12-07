using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePullRequestStatus>))]
public sealed class XAmzTargetUpdatePullRequestStatus : OpenStringEnum<XAmzTargetUpdatePullRequestStatus>
{
    private XAmzTargetUpdatePullRequestStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePullRequestStatus CodeCommit20150413UpdatePullRequestStatus = new(
        "CodeCommit_20150413.UpdatePullRequestStatus");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdatePullRequestStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UpdatePullRequestStatus => onCodeCommit20150413UpdatePullRequestStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdatePullRequestStatus, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdatePullRequestStatus) onCodeCommit20150413UpdatePullRequestStatus();
        else otherwise(Value);
    }
}
