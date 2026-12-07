using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePullRequestDescription operation.
/// </summary>
public sealed record UpdatePullRequestDescriptionRequest
{
    public required XAmzTargetUpdatePullRequestDescription XAmzTarget { get; init; }
}
