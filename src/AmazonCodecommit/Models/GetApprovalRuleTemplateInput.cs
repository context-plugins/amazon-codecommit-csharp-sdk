using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetApprovalRuleTemplateInput
{
    /// <summary>
    /// The name of the approval rule template for which you want to get information.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
