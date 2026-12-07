using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ApprovalRuleTemplate
{
    /// <summary>
    /// The system-generated ID of the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateId")]
    public string? ApprovalRuleTemplateId { get; init; }

    /// <summary>
    /// The name of the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateName")]
    public string? ApprovalRuleTemplateName { get; init; }

    /// <summary>
    /// The description of the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateDescription")]
    public string? ApprovalRuleTemplateDescription { get; init; }

    /// <summary>
    /// The content of the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleTemplateContent")]
    public string? ApprovalRuleTemplateContent { get; init; }

    /// <summary>
    /// The SHA-256 hash signature for the content of the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleContentSha256")]
    public string? RuleContentSha256 { get; init; }

    /// <summary>
    /// The date the approval rule template was most recently changed, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The date the approval rule template was created, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who made the most recent changes to the approval rule template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedUser")]
    public string? LastModifiedUser { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
