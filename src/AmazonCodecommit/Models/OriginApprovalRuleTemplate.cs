using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record OriginApprovalRuleTemplate
{
    /// <summary>
    /// The ID of the template that created the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateId")]
    public string? ApprovalRuleTemplateId { get; init; }

    /// <summary>
    /// The name of the template that created the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateName")]
    public string? ApprovalRuleTemplateName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
