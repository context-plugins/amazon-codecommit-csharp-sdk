using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record Conflict
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conflictMetadata")]
    public ConflictMetadata? ConflictMetadata { get; init; }

    /// <summary>
    /// A list of hunks that contain the differences between files or lines causing the conflict.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeHunks")]
    public IReadOnlyList<MergeHunk>? MergeHunks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Conflict? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConflictMetadata.ValueEquals(other.ConflictMetadata)
            && MergeHunks.ValueEquals(other.MergeHunks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConflictMetadata);
        hash.AddValue(MergeHunks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
