using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergeBranchesBySquash operation.
/// </summary>
public sealed record MergeBranchesBySquashRequest
{
    public required XAmzTargetMergeBranchesBySquash XAmzTarget { get; init; }
}
