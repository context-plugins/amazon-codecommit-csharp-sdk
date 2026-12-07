using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePullRequestApprovalState operation.
/// </summary>
public sealed record UpdatePullRequestApprovalStateRequest
{
    public required XAmzTargetUpdatePullRequestApprovalState XAmzTarget { get; init; }
}
