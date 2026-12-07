using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the ListBranches operation.
/// </summary>
public sealed record ListBranchesRequest
{
    public required XAmzTargetListBranches XAmzTarget { get; init; }
}
