using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.PullRequestApi;

/// <summary>
/// The inputs of the ListPullRequests operation.
/// </summary>
public sealed record ListPullRequestsRequest
{
    public required XAmzTargetListPullRequests XAmzTarget { get; init; }
}
