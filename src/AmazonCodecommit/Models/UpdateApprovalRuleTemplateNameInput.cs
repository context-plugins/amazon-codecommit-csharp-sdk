using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record UpdateApprovalRuleTemplateNameInput
{
    /// <summary>
    /// The current name of the approval rule template.
    /// </summary>
    [JsonPropertyName("oldApprovalRuleTemplateName")]
    public required string OldApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name you want to apply to the approval rule template.
    /// </summary>
    [JsonPropertyName("newApprovalRuleTemplateName")]
    public required string NewApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
