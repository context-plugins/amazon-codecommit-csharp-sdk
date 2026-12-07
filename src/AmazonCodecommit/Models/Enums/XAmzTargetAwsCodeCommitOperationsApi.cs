using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitOperationsApi>))]
public sealed class XAmzTargetAwsCodeCommitOperationsApi : OpenStringEnum<XAmzTargetAwsCodeCommitOperationsApi>
{
    private XAmzTargetAwsCodeCommitOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitOperationsApi CodeCommit20150413EvaluatePullRequestApprovalRules = new(
        "CodeCommit_20150413.EvaluatePullRequestApprovalRules");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413EvaluatePullRequestApprovalRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413EvaluatePullRequestApprovalRules => onCodeCommit20150413EvaluatePullRequestApprovalRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413EvaluatePullRequestApprovalRules, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413EvaluatePullRequestApprovalRules) onCodeCommit20150413EvaluatePullRequestApprovalRules();
        else otherwise(Value);
    }
}
