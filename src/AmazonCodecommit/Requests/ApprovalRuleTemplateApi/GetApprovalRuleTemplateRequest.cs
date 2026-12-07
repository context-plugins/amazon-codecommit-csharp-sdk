using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the GetApprovalRuleTemplate operation.
/// </summary>
public sealed record GetApprovalRuleTemplateRequest
{
    public required XAmzTargetGetApprovalRuleTemplate XAmzTarget { get; init; }
}
