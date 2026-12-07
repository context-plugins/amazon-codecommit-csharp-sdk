using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetPullRequestOverrideState operation.
/// </summary>
public sealed record GetPullRequestOverrideStateRequest
{
    public required XAmzTargetGetPullRequestOverrideState XAmzTarget { get; init; }
}
