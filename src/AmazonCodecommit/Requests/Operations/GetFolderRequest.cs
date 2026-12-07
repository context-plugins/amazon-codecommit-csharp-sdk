using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetFolder operation.
/// </summary>
public sealed record GetFolderRequest
{
    public required XAmzTargetGetFolder XAmzTarget { get; init; }
}
