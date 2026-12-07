using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.PullRequestApi;

/// <summary>
/// The inputs of the GetPullRequest operation.
/// </summary>
public sealed record GetPullRequest
{
    public required XAmzTargetGetPullRequest XAmzTarget { get; init; }
}
