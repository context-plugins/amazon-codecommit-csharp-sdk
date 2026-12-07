using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRepositoryDescription operation.
/// </summary>
public sealed record UpdateRepositoryDescriptionRequest
{
    public required XAmzTargetUpdateRepositoryDescription XAmzTarget { get; init; }
}
