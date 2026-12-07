using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record UpdateApprovalRuleTemplateDescriptionInput
{
    /// <summary>
    /// The name of the template for which you want to update the description.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated description of the approval rule template.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateDescription")]
    public required string ApprovalRuleTemplateDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
