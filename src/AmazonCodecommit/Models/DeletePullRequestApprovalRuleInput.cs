using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DeletePullRequestApprovalRuleInput
{
    /// <summary>
    /// The system-generated ID of the pull request that contains the approval rule you want to delete.
    /// </summary>
    [JsonPropertyName("pullRequestId")]
    public required string PullRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the approval rule you want to delete.
    /// </summary>
    [JsonPropertyName("approvalRuleName")]
    public required string ApprovalRuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
