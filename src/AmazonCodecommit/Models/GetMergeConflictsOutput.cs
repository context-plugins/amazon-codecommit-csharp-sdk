using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetMergeConflictsOutput
{
    /// <summary>
    /// A Boolean value that indicates whether the code is mergeable by the specified merge option.
    /// </summary>
    [JsonPropertyName("mergeable")]
    public required bool Mergeable { get; init; }

    /// <summary>
    /// The commit ID of the destination commit specifier that was used in the merge evaluation.
    /// </summary>
    [JsonPropertyName("destinationCommitId")]
    public required string DestinationCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The commit ID of the source commit specifier that was used in the merge evaluation.
    /// </summary>
    [JsonPropertyName("sourceCommitId")]
    public required string SourceCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The commit ID of the merge base.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseCommitId")]
    public string? BaseCommitId { get; init; }

    /// <summary>
    /// A list of metadata for any conflicting files. If the specified merge strategy is FAST_FORWARD_MERGE, this list is always empty.
    /// </summary>
    [JsonPropertyName("conflictMetadataList")]
    public required IReadOnlyList<ConflictMetadata> ConflictMetadataList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An enumeration token that can be used in a request to return the next batch of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMergeConflictsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mergeable.ValueEquals(other.Mergeable)
            && DestinationCommitId.ValueEquals(other.DestinationCommitId)
            && SourceCommitId.ValueEquals(other.SourceCommitId)
            && BaseCommitId.ValueEquals(other.BaseCommitId)
            && ConflictMetadataList.ValueEquals(other.ConflictMetadataList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mergeable);
        hash.AddValue(DestinationCommitId);
        hash.AddValue(SourceCommitId);
        hash.AddValue(BaseCommitId);
        hash.AddValue(ConflictMetadataList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
