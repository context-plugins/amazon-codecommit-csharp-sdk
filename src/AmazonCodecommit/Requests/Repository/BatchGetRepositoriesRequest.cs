using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the BatchGetRepositories operation.
/// </summary>
public sealed record BatchGetRepositoriesRequest
{
    public required XAmzTargetAwsCodeCommitRepositoryApi XAmzTarget { get; init; }
}
