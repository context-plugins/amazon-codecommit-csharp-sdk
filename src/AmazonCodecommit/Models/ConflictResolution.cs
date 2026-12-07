using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ConflictResolution
{
    /// <summary>
    /// Files to have content replaced as part of the merge conflict resolution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replaceContents")]
    public IReadOnlyList<ReplaceContentEntry>? ReplaceContents { get; init; }

    /// <summary>
    /// Files to be deleted as part of the merge conflict resolution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteFiles")]
    public IReadOnlyList<DeleteFileEntry>? DeleteFiles { get; init; }

    /// <summary>
    /// File modes that are set as part of the merge conflict resolution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("setFileModes")]
    public IReadOnlyList<SetFileModeEntry>? SetFileModes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConflictResolution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplaceContents.ValueEquals(other.ReplaceContents)
            && DeleteFiles.ValueEquals(other.DeleteFiles)
            && SetFileModes.ValueEquals(other.SetFileModes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplaceContents);
        hash.AddValue(DeleteFiles);
        hash.AddValue(SetFileModes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
