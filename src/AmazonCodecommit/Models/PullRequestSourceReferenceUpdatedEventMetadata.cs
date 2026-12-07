using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record PullRequestSourceReferenceUpdatedEventMetadata
{
    /// <summary>
    /// The name of the repository where the pull request was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The full commit ID of the commit in the destination branch that was the tip of the branch at the time the pull request was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeCommitId")]
    public string? BeforeCommitId { get; init; }

    /// <summary>
    /// The full commit ID of the commit in the source branch that was the tip of the branch at the time the pull request was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterCommitId")]
    public string? AfterCommitId { get; init; }

    /// <summary>
    /// The commit ID of the most recent commit that the source branch and the destination branch have in common.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeBase")]
    public string? MergeBase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
