using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
