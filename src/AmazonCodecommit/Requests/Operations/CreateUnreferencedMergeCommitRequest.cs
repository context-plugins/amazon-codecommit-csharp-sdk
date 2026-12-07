using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the CreateUnreferencedMergeCommit operation.
/// </summary>
public sealed record CreateUnreferencedMergeCommitRequest
{
    public required XAmzTargetCreateUnreferencedMergeCommit XAmzTarget { get; init; }
}
