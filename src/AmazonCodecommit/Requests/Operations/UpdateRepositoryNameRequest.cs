using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRepositoryName operation.
/// </summary>
public sealed record UpdateRepositoryNameRequest
{
    public required XAmzTargetUpdateRepositoryName XAmzTarget { get; init; }
}
