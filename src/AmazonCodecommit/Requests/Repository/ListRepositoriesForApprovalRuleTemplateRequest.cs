using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Repository;

/// <summary>
/// The inputs of the ListRepositoriesForApprovalRuleTemplate operation.
/// </summary>
public sealed record ListRepositoriesForApprovalRuleTemplateRequest
{
    public required XAmzTargetListRepositoriesForApprovalRuleTemplate XAmzTarget { get; init; }
}
