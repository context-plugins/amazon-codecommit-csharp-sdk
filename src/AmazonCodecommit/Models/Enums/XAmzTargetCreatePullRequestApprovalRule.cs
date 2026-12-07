using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePullRequestApprovalRule>))]
public sealed class XAmzTargetCreatePullRequestApprovalRule : OpenStringEnum<XAmzTargetCreatePullRequestApprovalRule>
{
    private XAmzTargetCreatePullRequestApprovalRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePullRequestApprovalRule CodeCommit20150413CreatePullRequestApprovalRule = new(
        "CodeCommit_20150413.CreatePullRequestApprovalRule");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreatePullRequestApprovalRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413CreatePullRequestApprovalRule => onCodeCommit20150413CreatePullRequestApprovalRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreatePullRequestApprovalRule, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413CreatePullRequestApprovalRule) onCodeCommit20150413CreatePullRequestApprovalRule();
        else otherwise(Value);
    }
}
