using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetFolderOutput
{
    /// <summary>
    /// The full commit ID used as a reference for the returned version of the folder content.
    /// </summary>
    [JsonPropertyName("commitId")]
    public required string CommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified path of the folder whose contents are returned.
    /// </summary>
    [JsonPropertyName("folderPath")]
    public required string FolderPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains the folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("treeId")]
    public string? TreeId { get; init; }

    /// <summary>
    /// The list of folders that exist under the specified folder, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subFolders")]
    public IReadOnlyList<Folder>? SubFolders { get; init; }

    /// <summary>
    /// The list of files in the specified folder, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("files")]
    public IReadOnlyList<File>? Files { get; init; }

    /// <summary>
    /// The list of symbolic links to other files and folders in the specified folder, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbolicLinks")]
    public IReadOnlyList<SymbolicLink>? SymbolicLinks { get; init; }

    /// <summary>
    /// The list of submodules in the specified folder, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subModules")]
    public IReadOnlyList<SubModule>? SubModules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFolderOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommitId.ValueEquals(other.CommitId)
            && FolderPath.ValueEquals(other.FolderPath)
            && TreeId.ValueEquals(other.TreeId)
            && SubFolders.ValueEquals(other.SubFolders)
            && Files.ValueEquals(other.Files)
            && SymbolicLinks.ValueEquals(other.SymbolicLinks)
            && SubModules.ValueEquals(other.SubModules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommitId);
        hash.AddValue(FolderPath);
        hash.AddValue(TreeId);
        hash.AddValue(SubFolders);
        hash.AddValue(Files);
        hash.AddValue(SymbolicLinks);
        hash.AddValue(SubModules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
