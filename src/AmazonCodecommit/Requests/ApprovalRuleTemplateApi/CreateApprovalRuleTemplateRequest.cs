using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the CreateApprovalRuleTemplate operation.
/// </summary>
public sealed record CreateApprovalRuleTemplateRequest
{
    public required XAmzTargetCreateApprovalRuleTemplate XAmzTarget { get; init; }
}
