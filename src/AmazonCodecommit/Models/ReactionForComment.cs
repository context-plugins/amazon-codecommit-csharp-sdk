using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ReactionForComment
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reaction")]
    public ReactionValueFormats? Reaction { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of users who have provided reactions to the comment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reactionUsers")]
    public IReadOnlyList<string>? ReactionUsers { get; init; }

    /// <summary>
    /// A numerical count of users who reacted with the specified emoji whose identities have been subsequently deleted from IAM. While these IAM users or roles no longer exist, the reactions might still appear in total reaction counts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reactionsFromDeletedUsersCount")]
    public int? ReactionsFromDeletedUsersCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReactionForComment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reaction.ValueEquals(other.Reaction)
            && ReactionUsers.ValueEquals(other.ReactionUsers)
            && ReactionsFromDeletedUsersCount.ValueEquals(other.ReactionsFromDeletedUsersCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reaction);
        hash.AddValue(ReactionUsers);
        hash.AddValue(ReactionsFromDeletedUsersCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
