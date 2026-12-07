using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetOverridePullRequestApprovalRules>))]
public sealed class XAmzTargetOverridePullRequestApprovalRules : OpenStringEnum<XAmzTargetOverridePullRequestApprovalRules>
{
    private XAmzTargetOverridePullRequestApprovalRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetOverridePullRequestApprovalRules CodeCommit20150413OverridePullRequestApprovalRules = new(
        "CodeCommit_20150413.OverridePullRequestApprovalRules");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413OverridePullRequestApprovalRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413OverridePullRequestApprovalRules => onCodeCommit20150413OverridePullRequestApprovalRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413OverridePullRequestApprovalRules, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413OverridePullRequestApprovalRules) onCodeCommit20150413OverridePullRequestApprovalRules();
        else otherwise(Value);
    }
}
