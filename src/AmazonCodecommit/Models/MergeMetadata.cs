using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record MergeMetadata
{
    /// <summary>
    /// A Boolean value indicating whether the merge has been made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isMerged")]
    public bool? IsMerged { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who merged the branches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergedBy")]
    public string? MergedBy { get; init; }

    /// <summary>
    /// The commit ID for the merge commit, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeCommitId")]
    public string? MergeCommitId { get; init; }

    /// <summary>
    /// The merge strategy used in the merge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeOption")]
    public MergeOptionMergeMetadata? MergeOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
