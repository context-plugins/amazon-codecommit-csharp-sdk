using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.ApprovalRuleTemplateApi;

/// <summary>
/// The inputs of the BatchAssociateApprovalRuleTemplateWithRepositories operation.
/// </summary>
public sealed record BatchAssociateApprovalRuleTemplateWithRepositoriesRequest
{
    public required XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories XAmzTarget { get; init; }
}
