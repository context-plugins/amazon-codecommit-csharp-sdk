using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.MergeConflict;

/// <summary>
/// The inputs of the BatchDescribeMergeConflicts operation.
/// </summary>
public sealed record BatchDescribeMergeConflictsRequest
{
    public required XAmzTargetAwsCodeCommitMergeConflictApi XAmzTarget { get; init; }
}
