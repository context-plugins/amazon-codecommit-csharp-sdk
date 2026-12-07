using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// Optional. The pull request event type about which you want to return information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PullRequestEventType>))]
public sealed class PullRequestEventType : OpenStringEnum<PullRequestEventType>
{
    private PullRequestEventType(string value) : base(value)
    {
    }

    public static readonly PullRequestEventType PullRequestCreated = new("PULL_REQUEST_CREATED");

    public static readonly PullRequestEventType PullRequestStatusChanged = new("PULL_REQUEST_STATUS_CHANGED");

    public static readonly PullRequestEventType PullRequestSourceReferenceUpdated = new(
        "PULL_REQUEST_SOURCE_REFERENCE_UPDATED");

    public static readonly PullRequestEventType PullRequestMergeStateChanged = new("PULL_REQUEST_MERGE_STATE_CHANGED");

    public static readonly PullRequestEventType PullRequestApprovalRuleCreated = new(
        "PULL_REQUEST_APPROVAL_RULE_CREATED");

    public static readonly PullRequestEventType PullRequestApprovalRuleUpdated = new(
        "PULL_REQUEST_APPROVAL_RULE_UPDATED");

    public static readonly PullRequestEventType PullRequestApprovalRuleDeleted = new(
        "PULL_REQUEST_APPROVAL_RULE_DELETED");

    public static readonly PullRequestEventType PullRequestApprovalRuleOverridden = new(
        "PULL_REQUEST_APPROVAL_RULE_OVERRIDDEN");

    public static readonly PullRequestEventType PullRequestApprovalStateChanged = new(
        "PULL_REQUEST_APPROVAL_STATE_CHANGED");

    public TResult Match<TResult>(Func<TResult> onPullRequestCreated,
        Func<TResult> onPullRequestStatusChanged,
        Func<TResult> onPullRequestSourceReferenceUpdated,
        Func<TResult> onPullRequestMergeStateChanged,
        Func<TResult> onPullRequestApprovalRuleCreated,
        Func<TResult> onPullRequestApprovalRuleUpdated,
        Func<TResult> onPullRequestApprovalRuleDeleted,
        Func<TResult> onPullRequestApprovalRuleOverridden,
        Func<TResult> onPullRequestApprovalStateChanged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PullRequestCreated => onPullRequestCreated(),
            _ when this == PullRequestStatusChanged => onPullRequestStatusChanged(),
            _ when this == PullRequestSourceReferenceUpdated => onPullRequestSourceReferenceUpdated(),
            _ when this == PullRequestMergeStateChanged => onPullRequestMergeStateChanged(),
            _ when this == PullRequestApprovalRuleCreated => onPullRequestApprovalRuleCreated(),
            _ when this == PullRequestApprovalRuleUpdated => onPullRequestApprovalRuleUpdated(),
            _ when this == PullRequestApprovalRuleDeleted => onPullRequestApprovalRuleDeleted(),
            _ when this == PullRequestApprovalRuleOverridden => onPullRequestApprovalRuleOverridden(),
            _ when this == PullRequestApprovalStateChanged => onPullRequestApprovalStateChanged(),
            _ => otherwise(Value)
        };

    public void Match(Action onPullRequestCreated,
        Action onPullRequestStatusChanged,
        Action onPullRequestSourceReferenceUpdated,
        Action onPullRequestMergeStateChanged,
        Action onPullRequestApprovalRuleCreated,
        Action onPullRequestApprovalRuleUpdated,
        Action onPullRequestApprovalRuleDeleted,
        Action onPullRequestApprovalRuleOverridden,
        Action onPullRequestApprovalStateChanged,
        Action<string> otherwise)
    {
        if (this == PullRequestCreated) onPullRequestCreated();
        else if (this == PullRequestStatusChanged) onPullRequestStatusChanged();
        else if (this == PullRequestSourceReferenceUpdated) onPullRequestSourceReferenceUpdated();
        else if (this == PullRequestMergeStateChanged) onPullRequestMergeStateChanged();
        else if (this == PullRequestApprovalRuleCreated) onPullRequestApprovalRuleCreated();
        else if (this == PullRequestApprovalRuleUpdated) onPullRequestApprovalRuleUpdated();
        else if (this == PullRequestApprovalRuleDeleted) onPullRequestApprovalRuleDeleted();
        else if (this == PullRequestApprovalRuleOverridden) onPullRequestApprovalRuleOverridden();
        else if (this == PullRequestApprovalStateChanged) onPullRequestApprovalStateChanged();
        else otherwise(Value);
    }
}
