using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DeleteApprovalRuleTemplateOutput
{
    /// <summary>
    /// The system-generated ID of the deleted approval rule template. If the template has been previously deleted, the only response is a 200 OK.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateId")]
    public required string ApprovalRuleTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
