using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Branch;

/// <summary>
/// The inputs of the CreateBranch operation.
/// </summary>
public sealed record CreateBranchRequest
{
    public required XAmzTargetAwsCodeCommitBranchApi XAmzTarget { get; init; }
}
