using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the DeleteRepository operation.
/// </summary>
public sealed record DeleteRepositoryRequest
{
    public required XAmzTargetDeleteRepository XAmzTarget { get; init; }
}
