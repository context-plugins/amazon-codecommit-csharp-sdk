using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateApprovalRuleTemplateContent operation.
/// </summary>
public sealed record UpdateApprovalRuleTemplateContentRequest
{
    public required XAmzTargetUpdateApprovalRuleTemplateContent XAmzTarget { get; init; }
}
