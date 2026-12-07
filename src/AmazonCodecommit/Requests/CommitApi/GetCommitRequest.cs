using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommitApi;

/// <summary>
/// The inputs of the GetCommit operation.
/// </summary>
public sealed record GetCommitRequest
{
    public required XAmzTargetGetCommit XAmzTarget { get; init; }
}
