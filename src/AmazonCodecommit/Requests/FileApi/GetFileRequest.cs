using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.FileApi;

/// <summary>
/// The inputs of the GetFile operation.
/// </summary>
public sealed record GetFileRequest
{
    public required XAmzTargetGetFile XAmzTarget { get; init; }
}
