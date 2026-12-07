using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record GetMergeOptionsOutput
{
    /// <summary>
    /// The merge option or strategy used to merge the code.
    /// </summary>
    [JsonPropertyName("mergeOptions")]
    public required IReadOnlyList<MergeOptionGetMergeOptionsOutput> MergeOptions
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
    /// The commit ID of the destination commit specifier that was used in the merge evaluation.
    /// </summary>
    [JsonPropertyName("destinationCommitId")]
    public required string DestinationCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The commit ID of the merge base.
    /// </summary>
    [JsonPropertyName("baseCommitId")]
    public required string BaseCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMergeOptionsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MergeOptions.ValueEquals(other.MergeOptions)
            && SourceCommitId.ValueEquals(other.SourceCommitId)
            && DestinationCommitId.ValueEquals(other.DestinationCommitId)
            && BaseCommitId.ValueEquals(other.BaseCommitId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MergeOptions);
        hash.AddValue(SourceCommitId);
        hash.AddValue(DestinationCommitId);
        hash.AddValue(BaseCommitId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
