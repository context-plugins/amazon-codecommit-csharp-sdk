using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DisassociateApprovalRuleTemplateFromRepositoryInput
{
    /// <summary>
    /// The name of the approval rule template to disassociate from a specified repository.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the repository you want to disassociate from the template.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
