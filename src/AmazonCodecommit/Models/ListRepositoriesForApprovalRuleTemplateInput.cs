using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ListRepositoriesForApprovalRuleTemplateInput
{
    /// <summary>
    /// The name of the approval rule template for which you want to list repositories that are associated with that template.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An enumeration token that, when provided in a request, returns the next batch of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A non-zero, non-negative integer used to limit the number of returned results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
