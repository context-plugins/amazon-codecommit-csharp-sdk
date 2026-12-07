using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the DeletePullRequestApprovalRule operation.
/// </summary>
public sealed record DeletePullRequestApprovalRuleRequest
{
    public required XAmzTargetDeletePullRequestApprovalRule XAmzTarget { get; init; }
}
