using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRepositoryEncryptionKey operation.
/// </summary>
public sealed record UpdateRepositoryEncryptionKeyRequest
{
    public required XAmzTargetUpdateRepositoryEncryptionKey XAmzTarget { get; init; }
}
