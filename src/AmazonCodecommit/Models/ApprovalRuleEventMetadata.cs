using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ApprovalRuleEventMetadata
{
    /// <summary>
    /// The name of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleName")]
    public string? ApprovalRuleName { get; init; }

    /// <summary>
    /// The system-generated ID of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleId")]
    public string? ApprovalRuleId { get; init; }

    /// <summary>
    /// The content of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleContent")]
    public string? ApprovalRuleContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
