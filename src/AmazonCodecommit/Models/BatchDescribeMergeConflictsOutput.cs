using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BatchDescribeMergeConflictsOutput
{
    /// <summary>
    /// A list of conflicts for each file, including the conflict metadata and the hunks of the differences between the files.
    /// </summary>
    [JsonPropertyName("conflicts")]
    public required IReadOnlyList<Conflict> Conflicts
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
    /// A list of any errors returned while describing the merge conflicts for each file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<BatchDescribeMergeConflictsError>? Errors { get; init; }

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

    public virtual bool Equals(BatchDescribeMergeConflictsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Conflicts.ValueEquals(other.Conflicts)
            && NextToken.ValueEquals(other.NextToken)
            && Errors.ValueEquals(other.Errors)
            && DestinationCommitId.ValueEquals(other.DestinationCommitId)
            && SourceCommitId.ValueEquals(other.SourceCommitId)
            && BaseCommitId.ValueEquals(other.BaseCommitId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Conflicts);
        hash.AddValue(NextToken);
        hash.AddValue(Errors);
        hash.AddValue(DestinationCommitId);
        hash.AddValue(SourceCommitId);
        hash.AddValue(BaseCommitId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
