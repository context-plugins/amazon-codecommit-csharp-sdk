using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record PullRequestEvent
{
    /// <summary>
    /// The system-generated ID of the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestId")]
    public string? PullRequestId { get; init; }

    /// <summary>
    /// The day and time of the pull request event, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventDate")]
    public DateTimeOffset? EventDate { get; init; }

    /// <summary>
    /// The type of the pull request event (for example, a status change event (PULL_REQUEST_STATUS_CHANGED) or update event (PULL_REQUEST_SOURCE_REFERENCE_UPDATED)).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestEventType")]
    public PullRequestEventTypePullRequestEvent? PullRequestEventType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user whose actions resulted in the event. Examples include updating the pull request with more commits or changing the status of a pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorArn")]
    public string? ActorArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestCreatedEventMetadata")]
    public PullRequestCreatedEventMetadata? PullRequestCreatedEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestStatusChangedEventMetadata")]
    public PullRequestStatusChangedEventMetadata? PullRequestStatusChangedEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestSourceReferenceUpdatedEventMetadata")]
    public PullRequestSourceReferenceUpdatedEventMetadata? PullRequestSourceReferenceUpdatedEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestMergedStateChangedEventMetadata")]
    public PullRequestMergedStateChangedEventMetadata? PullRequestMergedStateChangedEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleEventMetadata")]
    public ApprovalRuleEventMetadata? ApprovalRuleEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalStateChangedEventMetadata")]
    public ApprovalStateChangedEventMetadata? ApprovalStateChangedEventMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRuleOverriddenEventMetadata")]
    public ApprovalRuleOverriddenEventMetadata? ApprovalRuleOverriddenEventMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
