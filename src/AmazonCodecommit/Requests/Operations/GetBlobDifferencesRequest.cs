using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetBlobDifferences operation.
/// </summary>
public sealed record GetBlobDifferencesRequest
{
    public required XAmzTargetGetBlobDifferences XAmzTarget { get; init; }
}
