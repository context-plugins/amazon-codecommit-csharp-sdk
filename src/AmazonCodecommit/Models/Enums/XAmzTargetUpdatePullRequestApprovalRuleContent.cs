using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePullRequestApprovalRuleContent>))]
public sealed class XAmzTargetUpdatePullRequestApprovalRuleContent : OpenStringEnum<XAmzTargetUpdatePullRequestApprovalRuleContent>
{
    private XAmzTargetUpdatePullRequestApprovalRuleContent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePullRequestApprovalRuleContent CodeCommit20150413UpdatePullRequestApprovalRuleContent = new(
        "CodeCommit_20150413.UpdatePullRequestApprovalRuleContent");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdatePullRequestApprovalRuleContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdatePullRequestApprovalRuleContent => onCodeCommit20150413UpdatePullRequestApprovalRuleContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdatePullRequestApprovalRuleContent, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdatePullRequestApprovalRuleContent) onCodeCommit20150413UpdatePullRequestApprovalRuleContent();
        else otherwise(Value);
    }
}
