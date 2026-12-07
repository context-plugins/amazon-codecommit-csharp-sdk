using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the OverridePullRequestApprovalRules operation.
/// </summary>
public sealed record OverridePullRequestApprovalRulesRequest
{
    public required XAmzTargetOverridePullRequestApprovalRules XAmzTarget { get; init; }
}
