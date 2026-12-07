using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDefaultBranch operation.
/// </summary>
public sealed record UpdateDefaultBranchRequest
{
    public required XAmzTargetUpdateDefaultBranch XAmzTarget { get; init; }
}
