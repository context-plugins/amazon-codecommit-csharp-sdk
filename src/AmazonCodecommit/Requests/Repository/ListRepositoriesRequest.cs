using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the ListRepositories operation.
/// </summary>
public sealed record ListRepositoriesRequest
{
    public required XAmzTargetListRepositories XAmzTarget { get; init; }
}
