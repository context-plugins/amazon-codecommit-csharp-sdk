using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DescribeMergeConflictsOutput
{
    [JsonPropertyName("conflictMetadata")]
    public required ConflictMetadata ConflictMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of merge hunks of the differences between the files or lines.
    /// </summary>
    [JsonPropertyName("mergeHunks")]
    public required IReadOnlyList<MergeHunk> MergeHunks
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeMergeConflictsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConflictMetadata.ValueEquals(other.ConflictMetadata)
            && MergeHunks.ValueEquals(other.MergeHunks)
            && NextToken.ValueEquals(other.NextToken)
            && DestinationCommitId.ValueEquals(other.DestinationCommitId)
            && SourceCommitId.ValueEquals(other.SourceCommitId)
            && BaseCommitId.ValueEquals(other.BaseCommitId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConflictMetadata);
        hash.AddValue(MergeHunks);
        hash.AddValue(NextToken);
        hash.AddValue(DestinationCommitId);
        hash.AddValue(SourceCommitId);
        hash.AddValue(BaseCommitId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
