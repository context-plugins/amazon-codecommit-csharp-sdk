using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergePullRequestByFastForward operation.
/// </summary>
public sealed record MergePullRequestByFastForwardRequest
{
    public required XAmzTargetMergePullRequestByFastForward XAmzTarget { get; init; }
}
