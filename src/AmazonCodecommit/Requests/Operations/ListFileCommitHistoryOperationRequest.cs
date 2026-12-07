using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the ListFileCommitHistory operation.
/// </summary>
public sealed record ListFileCommitHistoryOperationRequest
{
    public required XAmzTargetListFileCommitHistory XAmzTarget { get; init; }
}
