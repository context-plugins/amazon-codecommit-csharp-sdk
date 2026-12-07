using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPullRequestApprovalStates>))]
public sealed class XAmzTargetGetPullRequestApprovalStates : OpenStringEnum<XAmzTargetGetPullRequestApprovalStates>
{
    private XAmzTargetGetPullRequestApprovalStates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPullRequestApprovalStates CodeCommit20150413GetPullRequestApprovalStates = new(
        "CodeCommit_20150413.GetPullRequestApprovalStates");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetPullRequestApprovalStates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413GetPullRequestApprovalStates => onCodeCommit20150413GetPullRequestApprovalStates(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetPullRequestApprovalStates, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetPullRequestApprovalStates) onCodeCommit20150413GetPullRequestApprovalStates();
        else otherwise(Value);
    }
}
