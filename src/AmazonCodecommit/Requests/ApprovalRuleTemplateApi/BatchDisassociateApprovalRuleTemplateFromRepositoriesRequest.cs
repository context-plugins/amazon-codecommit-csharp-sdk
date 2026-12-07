using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the BatchDisassociateApprovalRuleTemplateFromRepositories operation.
/// </summary>
public sealed record BatchDisassociateApprovalRuleTemplateFromRepositoriesRequest
{
    public required XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories XAmzTarget { get; init; }
}
