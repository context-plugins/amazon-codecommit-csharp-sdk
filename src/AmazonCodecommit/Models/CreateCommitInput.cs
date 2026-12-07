using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record CreateCommitInput
{
    /// <summary>
    /// The name of the repository where you create the commit.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the branch where you create the commit.
    /// </summary>
    [JsonPropertyName("branchName")]
    public required string BranchName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the commit that is the parent of the commit you create. Not required if this is an empty repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentCommitId")]
    public string? ParentCommitId { get; init; }

    /// <summary>
    /// The name of the author who created the commit. This information is used as both the author and committer for the commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorName")]
    public string? AuthorName { get; init; }

    /// <summary>
    /// The email address of the person who created the commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// The commit message you want to include in the commit. Commit messages are limited to 256 KB. If no message is specified, a default message is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitMessage")]
    public string? CommitMessage { get; init; }

    /// <summary>
    /// If the commit contains deletions, whether to keep a folder or folder structure if the changes leave the folders empty. If true, a ..gitkeep file is created for empty folders. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keepEmptyFolders")]
    public bool? KeepEmptyFolders { get; init; }

    /// <summary>
    /// The files to add or update in this commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("putFiles")]
    public IReadOnlyList<PutFileEntry>? PutFiles { get; init; }

    /// <summary>
    /// The files to delete in this commit. These files still exist in earlier commits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteFiles")]
    public IReadOnlyList<DeleteFileEntry>? DeleteFiles { get; init; }

    /// <summary>
    /// The file modes to update for files in this commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("setFileModes")]
    public IReadOnlyList<SetFileModeEntry>? SetFileModes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCommitInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RepositoryName.ValueEquals(other.RepositoryName)
            && BranchName.ValueEquals(other.BranchName)
            && ParentCommitId.ValueEquals(other.ParentCommitId)
            && AuthorName.ValueEquals(other.AuthorName)
            && Email.ValueEquals(other.Email)
            && CommitMessage.ValueEquals(other.CommitMessage)
            && KeepEmptyFolders.ValueEquals(other.KeepEmptyFolders)
            && PutFiles.ValueEquals(other.PutFiles)
            && DeleteFiles.ValueEquals(other.DeleteFiles)
            && SetFileModes.ValueEquals(other.SetFileModes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RepositoryName);
        hash.AddValue(BranchName);
        hash.AddValue(ParentCommitId);
        hash.AddValue(AuthorName);
        hash.AddValue(Email);
        hash.AddValue(CommitMessage);
        hash.AddValue(KeepEmptyFolders);
        hash.AddValue(PutFiles);
        hash.AddValue(DeleteFiles);
        hash.AddValue(SetFileModes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
