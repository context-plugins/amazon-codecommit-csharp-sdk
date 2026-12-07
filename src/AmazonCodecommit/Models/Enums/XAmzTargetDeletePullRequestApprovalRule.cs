using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePullRequestApprovalRule>))]
public sealed class XAmzTargetDeletePullRequestApprovalRule : OpenStringEnum<XAmzTargetDeletePullRequestApprovalRule>
{
    private XAmzTargetDeletePullRequestApprovalRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePullRequestApprovalRule CodeCommit20150413DeletePullRequestApprovalRule = new(
        "CodeCommit_20150413.DeletePullRequestApprovalRule");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeletePullRequestApprovalRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413DeletePullRequestApprovalRule => onCodeCommit20150413DeletePullRequestApprovalRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeletePullRequestApprovalRule, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413DeletePullRequestApprovalRule) onCodeCommit20150413DeletePullRequestApprovalRule();
        else otherwise(Value);
    }
}
