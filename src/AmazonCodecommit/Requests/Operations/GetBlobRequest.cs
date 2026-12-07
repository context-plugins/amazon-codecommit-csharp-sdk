using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetBlob operation.
/// </summary>
public sealed record GetBlobRequest
{
    public required XAmzTargetGetBlob XAmzTarget { get; init; }
}
