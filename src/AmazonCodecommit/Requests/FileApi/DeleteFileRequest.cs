using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.FileApi;

/// <summary>
/// The inputs of the DeleteFile operation.
/// </summary>
public sealed record DeleteFileRequest
{
    public required XAmzTargetAwsCodeCommitFileApi XAmzTarget { get; init; }
}
