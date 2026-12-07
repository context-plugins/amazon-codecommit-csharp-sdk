using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record Commit
{
    /// <summary>
    /// The full SHA ID of the specified commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitId")]
    public string? CommitId { get; init; }

    /// <summary>
    /// Tree information for the specified commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("treeId")]
    public string? TreeId { get; init; }

    /// <summary>
    /// A list of parent commits for the specified commit. Each parent commit ID is the full commit ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parents")]
    public IReadOnlyList<string>? Parents { get; init; }

    /// <summary>
    /// The commit message associated with the specified commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public UserInfo? Author { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("committer")]
    public UserInfo? Committer { get; init; }

    /// <summary>
    /// Any other data associated with the specified commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalData")]
    public string? AdditionalData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Commit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommitId.ValueEquals(other.CommitId)
            && TreeId.ValueEquals(other.TreeId)
            && Parents.ValueEquals(other.Parents)
            && Message.ValueEquals(other.Message)
            && Author.ValueEquals(other.Author)
            && Committer.ValueEquals(other.Committer)
            && AdditionalData.ValueEquals(other.AdditionalData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommitId);
        hash.AddValue(TreeId);
        hash.AddValue(Parents);
        hash.AddValue(Message);
        hash.AddValue(Author);
        hash.AddValue(Committer);
        hash.AddValue(AdditionalData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
