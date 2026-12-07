using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetPullRequestApprovalStatesInput
{
    /// <summary>
    /// The system-generated ID for the pull request.
    /// </summary>
    [JsonPropertyName("pullRequestId")]
    public required string PullRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The system-generated ID for the pull request revision.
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
