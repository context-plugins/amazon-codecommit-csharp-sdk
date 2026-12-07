using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePullRequestApprovalState>))]
public sealed class XAmzTargetUpdatePullRequestApprovalState : OpenStringEnum<XAmzTargetUpdatePullRequestApprovalState>
{
    private XAmzTargetUpdatePullRequestApprovalState(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePullRequestApprovalState CodeCommit20150413UpdatePullRequestApprovalState = new(
        "CodeCommit_20150413.UpdatePullRequestApprovalState");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdatePullRequestApprovalState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdatePullRequestApprovalState => onCodeCommit20150413UpdatePullRequestApprovalState(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdatePullRequestApprovalState, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdatePullRequestApprovalState) onCodeCommit20150413UpdatePullRequestApprovalState();
        else otherwise(Value);
    }
}
