using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergeBranchesByThreeWay operation.
/// </summary>
public sealed record MergeBranchesByThreeWayRequest
{
    public required XAmzTargetMergeBranchesByThreeWay XAmzTarget { get; init; }
}
