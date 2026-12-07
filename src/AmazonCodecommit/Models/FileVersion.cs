using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record FileVersion
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commit")]
    public Commit? Commit { get; init; }

    /// <summary>
    /// The blob ID of the object that represents the content of the file in this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blobId")]
    public string? BlobId { get; init; }

    /// <summary>
    /// The name and path of the file at which this blob is indexed which contains the data for this version of the file. This value will vary between file versions if a file is renamed or if its path changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// An array of commit IDs that contain more recent versions of this file. If there are no additional versions of the file, this array will be empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionChildren")]
    public IReadOnlyList<string>? RevisionChildren { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FileVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Commit.ValueEquals(other.Commit)
            && BlobId.ValueEquals(other.BlobId)
            && Path.ValueEquals(other.Path)
            && RevisionChildren.ValueEquals(other.RevisionChildren)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Commit);
        hash.AddValue(BlobId);
        hash.AddValue(Path);
        hash.AddValue(RevisionChildren);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
