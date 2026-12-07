using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record EvaluatePullRequestApprovalRulesInput
{
    /// <summary>
    /// The system-generated ID of the pull request you want to evaluate.
    /// </summary>
    [JsonPropertyName("pullRequestId")]
    public required string PullRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The system-generated ID for the pull request revision. To retrieve the most recent revision ID for a pull request, use GetPullRequest.
    /// </summary>
    [JsonPropertyName("revisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
