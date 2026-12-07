using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record PostCommentForPullRequestInput
{
    /// <summary>
    /// The system-generated ID of the pull request. To get this ID, use ListPullRequests.
    /// </summary>
    [JsonPropertyName("pullRequestId")]
    public required string PullRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the repository where you want to post a comment on a pull request.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full commit ID of the commit in the destination branch that was the tip of the branch at the time the pull request was created.
    /// </summary>
    [JsonPropertyName("beforeCommitId")]
    public required string BeforeCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full commit ID of the commit in the source branch that is the current tip of the branch for the pull request when you post the comment.
    /// </summary>
    [JsonPropertyName("afterCommitId")]
    public required string AfterCommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public Location? Location { get; init; }

    /// <summary>
    /// The content of your comment on the change.
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, client-generated idempotency token that, when provided in a request, ensures the request cannot be repeated with a changed parameter. If a request is received with the same parameters and a token is included, the request returns information about the initial request that used that token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
