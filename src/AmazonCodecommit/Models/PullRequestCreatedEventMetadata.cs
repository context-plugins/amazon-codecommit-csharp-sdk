using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record PullRequestCreatedEventMetadata
{
    /// <summary>
    /// The name of the repository where the pull request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The commit ID on the source branch used when the pull request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceCommitId")]
    public string? SourceCommitId { get; init; }

    /// <summary>
    /// The commit ID of the tip of the branch specified as the destination branch when the pull request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationCommitId")]
    public string? DestinationCommitId { get; init; }

    /// <summary>
    /// The commit ID of the most recent commit that the source branch and the destination branch have in common.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeBase")]
    public string? MergeBase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
