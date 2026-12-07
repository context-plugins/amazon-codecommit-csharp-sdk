using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record MergeHunkDetail
{
    /// <summary>
    /// The start position of the hunk in the merge result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startLine")]
    public int? StartLine { get; init; }

    /// <summary>
    /// The end position of the hunk in the merge result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endLine")]
    public int? EndLine { get; init; }

    /// <summary>
    /// The base-64 encoded content of the hunk merged region that might contain a conflict.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hunkContent")]
    public string? HunkContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
