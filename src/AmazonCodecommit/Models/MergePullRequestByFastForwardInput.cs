using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record MergePullRequestByFastForwardInput
{
    /// <summary>
    /// The system-generated ID of the pull request. To get this ID, use ListPullRequests.
    /// </summary>
    [JsonPropertyName("pullRequestId")]
    public required string PullRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the repository where the pull request was created.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full commit ID of the original or updated commit in the pull request source branch. Pass this value if you want an exception thrown if the current commit ID of the tip of the source branch does not match this commit ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceCommitId")]
    public string? SourceCommitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
