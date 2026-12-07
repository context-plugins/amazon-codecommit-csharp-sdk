using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateApprovalRuleTemplateName operation.
/// </summary>
public sealed record UpdateApprovalRuleTemplateNameRequest
{
    public required XAmzTargetUpdateApprovalRuleTemplateName XAmzTarget { get; init; }
}
