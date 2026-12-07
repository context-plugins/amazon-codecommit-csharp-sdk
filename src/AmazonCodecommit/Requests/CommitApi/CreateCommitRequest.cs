using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommitApi;

/// <summary>
/// The inputs of the CreateCommit operation.
/// </summary>
public sealed record CreateCommitRequest
{
    public required XAmzTargetCreateCommit XAmzTarget { get; init; }
}
