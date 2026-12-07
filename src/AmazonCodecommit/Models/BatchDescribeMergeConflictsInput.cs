using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record BatchDescribeMergeConflictsInput
{
    /// <summary>
    /// The name of the repository that contains the merge conflicts you want to review.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The branch, tag, HEAD, or other fully qualified reference used to identify a commit (for example, a branch name or a full commit ID).
    /// </summary>
    [JsonPropertyName("destinationCommitSpecifier")]
    public required string DestinationCommitSpecifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The branch, tag, HEAD, or other fully qualified reference used to identify a commit (for example, a branch name or a full commit ID).
    /// </summary>
    [JsonPropertyName("sourceCommitSpecifier")]
    public required string SourceCommitSpecifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merge option or strategy you want to use to merge the code.
    /// </summary>
    [JsonPropertyName("mergeOption")]
    public required MergeOption MergeOption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of merge hunks to include in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxMergeHunks")]
    public int? MaxMergeHunks { get; init; }

    /// <summary>
    /// The maximum number of files to include in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxConflictFiles")]
    public int? MaxConflictFiles { get; init; }

    /// <summary>
    /// The path of the target files used to describe the conflicts. If not specified, the default is all conflict files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filePaths")]
    public IReadOnlyList<string>? FilePaths { get; init; }

    /// <summary>
    /// The level of conflict detail to use. If unspecified, the default FILE_LEVEL is used, which returns a not-mergeable result if the same file has differences in both branches. If LINE_LEVEL is specified, a conflict is considered not mergeable if the same file in both branches has differences on the same line.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conflictDetailLevel")]
    public ConflictDetailLevel? ConflictDetailLevel { get; init; }

    /// <summary>
    /// Specifies which branch to use when resolving conflicts, or whether to attempt automatically merging two versions of a file. The default is NONE, which requires any conflicts to be resolved manually before the merge operation is successful.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conflictResolutionStrategy")]
    public ConflictResolutionStrategy? ConflictResolutionStrategy { get; init; }

    /// <summary>
    /// An enumeration token that, when provided in a request, returns the next batch of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDescribeMergeConflictsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RepositoryName.ValueEquals(other.RepositoryName)
            && DestinationCommitSpecifier.ValueEquals(other.DestinationCommitSpecifier)
            && SourceCommitSpecifier.ValueEquals(other.SourceCommitSpecifier)
            && MergeOption.ValueEquals(other.MergeOption)
            && MaxMergeHunks.ValueEquals(other.MaxMergeHunks)
            && MaxConflictFiles.ValueEquals(other.MaxConflictFiles)
            && FilePaths.ValueEquals(other.FilePaths)
            && ConflictDetailLevel.ValueEquals(other.ConflictDetailLevel)
            && ConflictResolutionStrategy.ValueEquals(other.ConflictResolutionStrategy)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RepositoryName);
        hash.AddValue(DestinationCommitSpecifier);
        hash.AddValue(SourceCommitSpecifier);
        hash.AddValue(MergeOption);
        hash.AddValue(MaxMergeHunks);
        hash.AddValue(MaxConflictFiles);
        hash.AddValue(FilePaths);
        hash.AddValue(ConflictDetailLevel);
        hash.AddValue(ConflictResolutionStrategy);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
