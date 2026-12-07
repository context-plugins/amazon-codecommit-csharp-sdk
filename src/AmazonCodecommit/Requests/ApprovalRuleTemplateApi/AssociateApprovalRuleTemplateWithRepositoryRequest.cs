using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the AssociateApprovalRuleTemplateWithRepository operation.
/// </summary>
public sealed record AssociateApprovalRuleTemplateWithRepositoryRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
