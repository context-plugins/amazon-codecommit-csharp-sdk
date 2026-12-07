using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record CreateUnreferencedMergeCommitOutput
{
    /// <summary>
    /// The full commit ID of the commit that contains your merge results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitId")]
    public string? CommitId { get; init; }

    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains the merge results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("treeId")]
    public string? TreeId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
