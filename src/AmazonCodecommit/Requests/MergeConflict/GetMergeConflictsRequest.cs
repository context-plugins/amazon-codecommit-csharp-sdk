using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.MergeConflict;

/// <summary>
/// The inputs of the GetMergeConflicts operation.
/// </summary>
public sealed record GetMergeConflictsRequest
{
    public required XAmzTargetGetMergeConflicts XAmzTarget { get; init; }
}
