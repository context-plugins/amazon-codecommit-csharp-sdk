using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the CreatePullRequestApprovalRule operation.
/// </summary>
public sealed record CreatePullRequestApprovalRuleRequest
{
    public required XAmzTargetCreatePullRequestApprovalRule XAmzTarget { get; init; }
}
