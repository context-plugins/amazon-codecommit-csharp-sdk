using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the DescribePullRequestEvents operation.
/// </summary>
public sealed record DescribePullRequestEventsRequest
{
    public required XAmzTargetDescribePullRequestEvents XAmzTarget { get; init; }
}
