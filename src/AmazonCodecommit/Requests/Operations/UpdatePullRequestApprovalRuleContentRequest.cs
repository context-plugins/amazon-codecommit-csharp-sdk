using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePullRequestApprovalRuleContent operation.
/// </summary>
public sealed record UpdatePullRequestApprovalRuleContentRequest
{
    public required XAmzTargetUpdatePullRequestApprovalRuleContent XAmzTarget { get; init; }
}
