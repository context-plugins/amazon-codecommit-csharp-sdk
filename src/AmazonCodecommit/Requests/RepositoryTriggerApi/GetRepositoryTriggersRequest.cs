using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.RepositoryTriggerApi;

/// <summary>
/// The inputs of the GetRepositoryTriggers operation.
/// </summary>
public sealed record GetRepositoryTriggersRequest
{
    public required XAmzTargetAwsCodeCommitRepositoryTriggerApi XAmzTarget { get; init; }
}
