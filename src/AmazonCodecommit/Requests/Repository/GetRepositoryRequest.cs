using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the GetRepository operation.
/// </summary>
public sealed record GetRepositoryRequest
{
    public required XAmzTargetGetRepository XAmzTarget { get; init; }
}
