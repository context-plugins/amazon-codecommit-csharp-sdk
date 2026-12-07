using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetMergeCommit operation.
/// </summary>
public sealed record GetMergeCommitRequest
{
    public required XAmzTargetGetMergeCommit XAmzTarget { get; init; }
}
