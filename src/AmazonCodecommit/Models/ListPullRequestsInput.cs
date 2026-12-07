using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record ListPullRequestsInput
{
    /// <summary>
    /// The name of the repository for which you want to list pull requests.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional. The Amazon Resource Name (ARN) of the user who created the pull request. If used, this filters the results to pull requests created by that user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorArn")]
    public string? AuthorArn { get; init; }

    /// <summary>
    /// Optional. The status of the pull request. If used, this refines the results to the pull requests that match the specified status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestStatus")]
    public PullRequestStatusListPullRequestsInput? PullRequestStatus { get; init; }

    /// <summary>
    /// An enumeration token that, when provided in a request, returns the next batch of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A non-zero, non-negative integer used to limit the number of returned results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
