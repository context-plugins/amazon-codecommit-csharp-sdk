using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetMergeOptions operation.
/// </summary>
public sealed record GetMergeOptionsRequest
{
    public required XAmzTargetGetMergeOptions XAmzTarget { get; init; }
}
