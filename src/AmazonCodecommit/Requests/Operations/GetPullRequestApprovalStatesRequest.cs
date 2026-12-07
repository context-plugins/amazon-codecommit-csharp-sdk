using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetPullRequestApprovalStates operation.
/// </summary>
public sealed record GetPullRequestApprovalStatesRequest
{
    public required XAmzTargetGetPullRequestApprovalStates XAmzTarget { get; init; }
}
