using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record CommentsForComparedCommit
{
    /// <summary>
    /// The name of the repository that contains the compared commits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The full commit ID of the commit used to establish the before of the comparison.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeCommitId")]
    public string? BeforeCommitId { get; init; }

    /// <summary>
    /// The full commit ID of the commit used to establish the after of the comparison.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterCommitId")]
    public string? AfterCommitId { get; init; }

    /// <summary>
    /// The full blob ID of the commit used to establish the before of the comparison.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeBlobId")]
    public string? BeforeBlobId { get; init; }

    /// <summary>
    /// The full blob ID of the commit used to establish the after of the comparison.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterBlobId")]
    public string? AfterBlobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public Location? Location { get; init; }

    /// <summary>
    /// An array of comment objects. Each comment object contains information about a comment on the comparison between commits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comments")]
    public IReadOnlyList<Comment>? Comments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CommentsForComparedCommit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RepositoryName.ValueEquals(other.RepositoryName)
            && BeforeCommitId.ValueEquals(other.BeforeCommitId)
            && AfterCommitId.ValueEquals(other.AfterCommitId)
            && BeforeBlobId.ValueEquals(other.BeforeBlobId)
            && AfterBlobId.ValueEquals(other.AfterBlobId)
            && Location.ValueEquals(other.Location)
            && Comments.ValueEquals(other.Comments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RepositoryName);
        hash.AddValue(BeforeCommitId);
        hash.AddValue(AfterCommitId);
        hash.AddValue(BeforeBlobId);
        hash.AddValue(AfterBlobId);
        hash.AddValue(Location);
        hash.AddValue(Comments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
