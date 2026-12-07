using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the EvaluatePullRequestApprovalRules operation.
/// </summary>
public sealed record EvaluatePullRequestApprovalRulesRequest
{
    public required XAmzTargetAwsCodeCommitOperationsApi XAmzTarget { get; init; }
}
