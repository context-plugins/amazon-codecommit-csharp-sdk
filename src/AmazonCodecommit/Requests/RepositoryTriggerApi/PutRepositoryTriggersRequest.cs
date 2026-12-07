using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.RepositoryTriggerApi;

/// <summary>
/// The inputs of the PutRepositoryTriggers operation.
/// </summary>
public sealed record PutRepositoryTriggersRequest
{
    public required XAmzTargetPutRepositoryTriggers XAmzTarget { get; init; }
}
