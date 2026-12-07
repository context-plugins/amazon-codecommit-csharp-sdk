using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommitApi;

/// <summary>
/// The inputs of the BatchGetCommits operation.
/// </summary>
public sealed record BatchGetCommitsRequest
{
    public required XAmzTargetAwsCodeCommitCommitApi XAmzTarget { get; init; }
}
