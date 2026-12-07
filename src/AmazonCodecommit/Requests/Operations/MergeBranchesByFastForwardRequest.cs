using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the MergeBranchesByFastForward operation.
/// </summary>
public sealed record MergeBranchesByFastForwardRequest
{
    public required XAmzTargetMergeBranchesByFastForward XAmzTarget { get; init; }
}
