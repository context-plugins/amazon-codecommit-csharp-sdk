using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the DeleteApprovalRuleTemplate operation.
/// </summary>
public sealed record DeleteApprovalRuleTemplateRequest
{
    public required XAmzTargetDeleteApprovalRuleTemplate XAmzTarget { get; init; }
}
