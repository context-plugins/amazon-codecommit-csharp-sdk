using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record UpdateApprovalRuleTemplateContentInput
{
    /// <summary>
    /// The name of the approval rule template where you want to update the content of the rule.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content that replaces the existing content of the rule. Content statements must be complete. You cannot provide only the changes.
    /// </summary>
    [JsonPropertyName("newRuleContent")]
    public required string NewRuleContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SHA-256 hash signature for the content of the approval rule. You can retrieve this information by using GetPullRequest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("existingRuleContentSha256")]
    public string? ExistingRuleContentSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
