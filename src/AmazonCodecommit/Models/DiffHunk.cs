using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DiffHunk
{
    /// <summary>
    /// The 1-based line number in the before blob where this hunk begins. When the hunk consists entirely of additions, beforeLineCount is 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeStartLine")]
    public int? BeforeStartLine { get; init; }

    /// <summary>
    /// The number of lines from the before blob covered by this hunk, including any context lines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeLineCount")]
    public int? BeforeLineCount { get; init; }

    /// <summary>
    /// The 1-based line number in the after blob where this hunk begins. When the hunk consists entirely of deletions, afterLineCount is 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterStartLine")]
    public int? AfterStartLine { get; init; }

    /// <summary>
    /// The number of lines from the after blob covered by this hunk, including any context lines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterLineCount")]
    public int? AfterLineCount { get; init; }

    /// <summary>
    /// An ordered list of line-level changes that make up this hunk. Each entry indicates whether the line is unchanged context, an addition, or a deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changes")]
    public IReadOnlyList<DiffChange>? Changes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiffHunk? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BeforeStartLine.ValueEquals(other.BeforeStartLine)
            && BeforeLineCount.ValueEquals(other.BeforeLineCount)
            && AfterStartLine.ValueEquals(other.AfterStartLine)
            && AfterLineCount.ValueEquals(other.AfterLineCount)
            && Changes.ValueEquals(other.Changes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BeforeStartLine);
        hash.AddValue(BeforeLineCount);
        hash.AddValue(AfterStartLine);
        hash.AddValue(AfterLineCount);
        hash.AddValue(Changes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
