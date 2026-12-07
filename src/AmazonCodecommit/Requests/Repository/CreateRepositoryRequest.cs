using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the CreateRepository operation.
/// </summary>
public sealed record CreateRepositoryRequest
{
    public required XAmzTargetCreateRepository XAmzTarget { get; init; }
}
