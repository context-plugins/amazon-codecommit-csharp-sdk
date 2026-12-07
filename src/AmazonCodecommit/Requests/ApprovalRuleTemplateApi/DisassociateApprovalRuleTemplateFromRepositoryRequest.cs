using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the DisassociateApprovalRuleTemplateFromRepository operation.
/// </summary>
public sealed record DisassociateApprovalRuleTemplateFromRepositoryRequest
{
    public required XAmzTargetDisassociateApprovalRuleTemplateFromRepository XAmzTarget { get; init; }
}
