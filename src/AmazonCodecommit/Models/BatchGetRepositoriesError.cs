using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record BatchGetRepositoriesError
{
    /// <summary>
    /// The ID of a repository that either could not be found or was not in a valid state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryId")]
    public string? RepositoryId { get; init; }

    /// <summary>
    /// The name of a repository that either could not be found or was not in a valid state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// An error code that specifies the type of failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public ErrorCode? ErrorCode { get; init; }

    /// <summary>
    /// An error message that provides detail about why the repository either was not found or was not in a valid state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
