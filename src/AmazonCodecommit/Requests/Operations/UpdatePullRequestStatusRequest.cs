using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePullRequestStatus operation.
/// </summary>
public sealed record UpdatePullRequestStatusRequest
{
    public required XAmzTargetUpdatePullRequestStatus XAmzTarget { get; init; }
}
