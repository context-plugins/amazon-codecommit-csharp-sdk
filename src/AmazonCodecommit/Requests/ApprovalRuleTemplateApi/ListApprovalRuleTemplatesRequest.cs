using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the ListApprovalRuleTemplates operation.
/// </summary>
public sealed record ListApprovalRuleTemplatesRequest
{
    public required XAmzTargetListApprovalRuleTemplates XAmzTarget { get; init; }
}
