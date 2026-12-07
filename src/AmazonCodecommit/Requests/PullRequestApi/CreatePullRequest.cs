using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.PullRequestApi;

/// <summary>
/// The inputs of the CreatePullRequest operation.
/// </summary>
public sealed record CreatePullRequest
{
    public required XAmzTargetAwsCodeCommitPullRequestApi XAmzTarget { get; init; }
}
