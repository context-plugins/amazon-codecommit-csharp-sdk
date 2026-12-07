using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergePullRequestBySquash operation.
/// </summary>
public sealed record MergePullRequestBySquashRequest
{
    public required XAmzTargetMergePullRequestBySquash XAmzTarget { get; init; }
}
