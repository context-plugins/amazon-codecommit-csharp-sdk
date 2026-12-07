using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetMergeCommitOutput
{
    /// <summary>
    /// The commit ID of the source commit specifier that was used in the merge evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceCommitId")]
    public string? SourceCommitId { get; init; }

    /// <summary>
    /// The commit ID of the destination commit specifier that was used in the merge evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationCommitId")]
    public string? DestinationCommitId { get; init; }

    /// <summary>
    /// The commit ID of the merge base.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseCommitId")]
    public string? BaseCommitId { get; init; }

    /// <summary>
    /// The commit ID for the merge commit created when the source branch was merged into the destination branch. If the fast-forward merge strategy was used, there is no merge commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergedCommitId")]
    public string? MergedCommitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
