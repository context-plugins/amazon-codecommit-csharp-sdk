using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePullRequestTitle operation.
/// </summary>
public sealed record UpdatePullRequestTitleRequest
{
    public required XAmzTargetUpdatePullRequestTitle XAmzTarget { get; init; }
}
