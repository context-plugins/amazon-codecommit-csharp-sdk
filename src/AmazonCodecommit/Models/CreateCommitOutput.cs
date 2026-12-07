using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record CreateCommitOutput
{
    /// <summary>
    /// The full commit ID of the commit that contains your committed file changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitId")]
    public string? CommitId { get; init; }

    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains the commited file changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("treeId")]
    public string? TreeId { get; init; }

    /// <summary>
    /// The files added as part of the committed file changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesAdded")]
    public IReadOnlyList<FileMetadata>? FilesAdded { get; init; }

    /// <summary>
    /// The files updated as part of the commited file changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesUpdated")]
    public IReadOnlyList<FileMetadata>? FilesUpdated { get; init; }

    /// <summary>
    /// The files deleted as part of the committed file changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesDeleted")]
    public IReadOnlyList<FileMetadata>? FilesDeleted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCommitOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommitId.ValueEquals(other.CommitId)
            && TreeId.ValueEquals(other.TreeId)
            && FilesAdded.ValueEquals(other.FilesAdded)
            && FilesUpdated.ValueEquals(other.FilesUpdated)
            && FilesDeleted.ValueEquals(other.FilesDeleted)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommitId);
        hash.AddValue(TreeId);
        hash.AddValue(FilesAdded);
        hash.AddValue(FilesUpdated);
        hash.AddValue(FilesDeleted);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
