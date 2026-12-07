using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Branch;

/// <summary>
/// The inputs of the DeleteBranch operation.
/// </summary>
public sealed record DeleteBranchRequest
{
    public required XAmzTargetDeleteBranch XAmzTarget { get; init; }
}
