using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record PullRequestTarget
{
    /// <summary>
    /// The name of the repository that contains the pull request source and destination branches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The branch of the repository that contains the changes for the pull request. Also known as the source branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceReference")]
    public string? SourceReference { get; init; }

    /// <summary>
    /// The branch of the repository where the pull request changes are merged. Also known as the destination branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationReference")]
    public string? DestinationReference { get; init; }

    /// <summary>
    /// The full commit ID that is the tip of the destination branch. This is the commit where the pull request was or will be merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationCommit")]
    public string? DestinationCommit { get; init; }

    /// <summary>
    /// The full commit ID of the tip of the source branch used to create the pull request. If the pull request branch is updated by a push while the pull request is open, the commit ID changes to reflect the new tip of the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceCommit")]
    public string? SourceCommit { get; init; }

    /// <summary>
    /// The commit ID of the most recent commit that the source branch and the destination branch have in common.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeBase")]
    public string? MergeBase { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeMetadata")]
    public MergeMetadata? MergeMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
