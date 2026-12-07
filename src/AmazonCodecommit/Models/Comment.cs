using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record Comment
{
    /// <summary>
    /// The system-generated comment ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commentId")]
    public string? CommentId { get; init; }

    /// <summary>
    /// The content of the comment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>
    /// The ID of the comment for which this comment is a reply, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inReplyTo")]
    public string? InReplyTo { get; init; }

    /// <summary>
    /// The date and time the comment was created, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date and time the comment was most recently modified, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the person who posted the comment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorArn")]
    public string? AuthorArn { get; init; }

    /// <summary>
    /// A Boolean value indicating whether the comment has been deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// A unique, client-generated idempotency token that, when provided in a request, ensures the request cannot be repeated with a changed parameter. If a request is received with the same parameters and a token is included, the request returns information about the initial request that used that token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The emoji reactions to a comment, if any, submitted by the user whose credentials are associated with the call to the API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callerReactions")]
    public IReadOnlyList<string>? CallerReactions { get; init; }

    /// <summary>
    /// A string to integer map that represents the number of individual users who have responded to a comment with the specified reactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reactionCounts")]
    public IReadOnlyDictionary<string, int>? ReactionCounts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Comment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommentId.ValueEquals(other.CommentId)
            && Content.ValueEquals(other.Content)
            && InReplyTo.ValueEquals(other.InReplyTo)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AuthorArn.ValueEquals(other.AuthorArn)
            && Deleted.ValueEquals(other.Deleted)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && CallerReactions.ValueEquals(other.CallerReactions)
            && ReactionCounts.ValueEquals(other.ReactionCounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommentId);
        hash.AddValue(Content);
        hash.AddValue(InReplyTo);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AuthorArn);
        hash.AddValue(Deleted);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(CallerReactions);
        hash.AddValue(ReactionCounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
