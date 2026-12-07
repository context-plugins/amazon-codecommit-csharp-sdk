using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ApprovalRule
{
    /// <summary>
    /// The system-generated ID of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleId")]
    public string? ApprovalRuleId { get; init; }

    /// <summary>
    /// The name of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleName")]
    public string? ApprovalRuleName { get; init; }

    /// <summary>
    /// The content of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleContent")]
    public string? ApprovalRuleContent { get; init; }

    /// <summary>
    /// The SHA-256 hash signature for the content of the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleContentSha256")]
    public string? RuleContentSha256 { get; init; }

    /// <summary>
    /// The date the approval rule was most recently changed, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The date the approval rule was created, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who made the most recent changes to the approval rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedUser")]
    public string? LastModifiedUser { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originApprovalRuleTemplate")]
    public OriginApprovalRuleTemplate? OriginApprovalRuleTemplate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
