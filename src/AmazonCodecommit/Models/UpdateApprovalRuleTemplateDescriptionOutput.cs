using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record UpdateApprovalRuleTemplateDescriptionOutput
{
    [JsonPropertyName("approvalRuleTemplate")]
    public required ApprovalRuleTemplate ApprovalRuleTemplate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
