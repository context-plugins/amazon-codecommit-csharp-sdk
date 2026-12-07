using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record CommentsForPullRequest
{
    /// <summary>
    /// The system-generated ID of the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestId")]
    public string? PullRequestId { get; init; }

    /// <summary>
    /// The name of the repository that contains the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The full commit ID of the commit that was the tip of the destination branch when the pull request was created. This commit is superceded by the after commit in the source branch when and if you merge the source branch into the destination branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeCommitId")]
    public string? BeforeCommitId { get; init; }

    /// <summary>
    /// The full commit ID of the commit that was the tip of the source branch at the time the comment was made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterCommitId")]
    public string? AfterCommitId { get; init; }

    /// <summary>
    /// The full blob ID of the file on which you want to comment on the destination commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeBlobId")]
    public string? BeforeBlobId { get; init; }

    /// <summary>
    /// The full blob ID of the file on which you want to comment on the source commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterBlobId")]
    public string? AfterBlobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public Location? Location { get; init; }

    /// <summary>
    /// An array of comment objects. Each comment object contains information about a comment on the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comments")]
    public IReadOnlyList<Comment>? Comments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CommentsForPullRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PullRequestId.ValueEquals(other.PullRequestId)
            && RepositoryName.ValueEquals(other.RepositoryName)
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
        hash.AddValue(PullRequestId);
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
