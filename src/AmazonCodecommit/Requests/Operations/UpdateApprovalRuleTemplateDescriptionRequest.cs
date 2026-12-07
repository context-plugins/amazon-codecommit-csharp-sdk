using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the UpdateApprovalRuleTemplateDescription operation.
/// </summary>
public sealed record UpdateApprovalRuleTemplateDescriptionRequest
{
    public required XAmzTargetUpdateApprovalRuleTemplateDescription XAmzTarget { get; init; }
}
