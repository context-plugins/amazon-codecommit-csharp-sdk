using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record PullRequest
{
    /// <summary>
    /// The system-generated ID of the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestId")]
    public string? PullRequestId { get; init; }

    /// <summary>
    /// The user-defined title of the pull request. This title is displayed in the list of pull requests to other repository users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The user-defined description of the pull request. This description can be used to clarify what should be reviewed and other details of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The day and time of the last user or system activity on the pull request, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastActivityDate")]
    public DateTimeOffset? LastActivityDate { get; init; }

    /// <summary>
    /// The date and time the pull request was originally created, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The status of the pull request. Pull request status can only change from OPEN to CLOSED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestStatus")]
    public PullRequestStatusPullRequest? PullRequestStatus { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorArn")]
    public string? AuthorArn { get; init; }

    /// <summary>
    /// The targets of the pull request, including the source branch and destination branch for the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestTargets")]
    public IReadOnlyList<PullRequestTarget>? PullRequestTargets { get; init; }

    /// <summary>
    /// A unique, client-generated idempotency token that, when provided in a request, ensures the request cannot be repeated with a changed parameter. If a request is received with the same parameters and a token is included, the request returns information about the initial request that used that token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The system-generated revision ID for the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionId")]
    public string? RevisionId { get; init; }

    /// <summary>
    /// The approval rules applied to the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRules")]
    public IReadOnlyList<ApprovalRule>? ApprovalRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PullRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PullRequestId.ValueEquals(other.PullRequestId)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && LastActivityDate.ValueEquals(other.LastActivityDate)
            && CreationDate.ValueEquals(other.CreationDate)
            && PullRequestStatus.ValueEquals(other.PullRequestStatus)
            && AuthorArn.ValueEquals(other.AuthorArn)
            && PullRequestTargets.ValueEquals(other.PullRequestTargets)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && RevisionId.ValueEquals(other.RevisionId)
            && ApprovalRules.ValueEquals(other.ApprovalRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PullRequestId);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(LastActivityDate);
        hash.AddValue(CreationDate);
        hash.AddValue(PullRequestStatus);
        hash.AddValue(AuthorArn);
        hash.AddValue(PullRequestTargets);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(RevisionId);
        hash.AddValue(ApprovalRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
