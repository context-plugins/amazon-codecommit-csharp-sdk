using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.RepositoryTriggerApi;

/// <summary>
/// The inputs of the TestRepositoryTriggers operation.
/// </summary>
public sealed record TestRepositoryTriggersRequest
{
    public required XAmzTargetTestRepositoryTriggers XAmzTarget { get; init; }
}
