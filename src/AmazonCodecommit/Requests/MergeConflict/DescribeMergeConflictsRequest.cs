using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.MergeConflict;

/// <summary>
/// The inputs of the DescribeMergeConflicts operation.
/// </summary>
public sealed record DescribeMergeConflictsRequest
{
    public required XAmzTargetDescribeMergeConflicts XAmzTarget { get; init; }
}
