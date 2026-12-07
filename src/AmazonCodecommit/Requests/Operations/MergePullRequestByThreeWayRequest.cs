using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergePullRequestByThreeWay operation.
/// </summary>
public sealed record MergePullRequestByThreeWayRequest
{
    public required XAmzTargetMergePullRequestByThreeWay XAmzTarget { get; init; }
}
