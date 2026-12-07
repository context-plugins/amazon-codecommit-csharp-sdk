using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Branch;

/// <summary>
/// The inputs of the GetBranch operation.
/// </summary>
public sealed record GetBranchRequest
{
    public required XAmzTargetGetBranch XAmzTarget { get; init; }
}
