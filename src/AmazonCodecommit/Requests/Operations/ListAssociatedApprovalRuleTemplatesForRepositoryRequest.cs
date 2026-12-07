using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the ListAssociatedApprovalRuleTemplatesForRepository operation.
/// </summary>
public sealed record ListAssociatedApprovalRuleTemplatesForRepositoryRequest
{
    public required XAmzTargetListAssociatedApprovalRuleTemplatesForRepository XAmzTarget { get; init; }
}
