using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ListFileCommitHistoryRequest
{
    /// <summary>
    /// The name of the repository that contains the file.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully quaified reference that identifies the commit that contains the file. For example, you can specify a full commit ID, a tag, a branch name, or a reference such as refs/heads/main. If none is provided, the head commit is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitSpecifier")]
    public string? CommitSpecifier { get; init; }

    /// <summary>
    /// The full path of the file whose history you want to retrieve, including the name of the file.
    /// </summary>
    [JsonPropertyName("filePath")]
    public required string FilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A non-zero, non-negative integer used to limit the number of returned results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// An enumeration token that allows the operation to batch the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
