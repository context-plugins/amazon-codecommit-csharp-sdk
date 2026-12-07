using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetDifferences operation.
/// </summary>
public sealed record GetDifferencesRequest
{
    public required XAmzTargetGetDifferences XAmzTarget { get; init; }
}
