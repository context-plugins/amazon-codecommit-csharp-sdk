using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.FileApi;

/// <summary>
/// The inputs of the PutFile operation.
/// </summary>
public sealed record PutFileRequest
{
    public required XAmzTargetPutFile XAmzTarget { get; init; }
}
