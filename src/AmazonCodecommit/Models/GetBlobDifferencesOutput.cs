using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetBlobDifferencesOutput
{
    /// <summary>
    /// An ordered list of diff hunks. Each hunk represents a contiguous run of changed and adjacent context lines. The list is empty when the blobs are identical or when the content is binary. The list is also empty when a paginated request has already returned all hunks in earlier pages, in which case NextToken is also null.
    /// </summary>
    [JsonPropertyName("hunks")]
    public required IReadOnlyList<DiffHunk> Hunks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the operation treated the diff content as binary. When true, the operation does not compute a line-level diff and hunks is empty.
    /// </summary>
    [JsonPropertyName("isBinary")]
    public required bool IsBinary { get; init; }

    /// <summary>
    /// The size, in bytes, of the blob identified by beforeBlobId. Returns 0 when you do not specify beforeBlobId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeBlobSize")]
    public int? BeforeBlobSize { get; init; }

    /// <summary>
    /// The size, in bytes, of the blob identified by afterBlobId.
    /// </summary>
    [JsonPropertyName("afterBlobSize")]
    public required int AfterBlobSize { get; init; }

    /// <summary>
    /// An enumeration token that can be used in a request to return the next batch of DiffHunk entries. null when the response contains the final page of the diff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBlobDifferencesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Hunks.ValueEquals(other.Hunks)
            && IsBinary.ValueEquals(other.IsBinary)
            && BeforeBlobSize.ValueEquals(other.BeforeBlobSize)
            && AfterBlobSize.ValueEquals(other.AfterBlobSize)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Hunks);
        hash.AddValue(IsBinary);
        hash.AddValue(BeforeBlobSize);
        hash.AddValue(AfterBlobSize);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
