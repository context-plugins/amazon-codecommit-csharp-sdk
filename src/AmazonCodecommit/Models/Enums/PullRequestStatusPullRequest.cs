using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The status of the pull request. Pull request status can only change from OPEN to CLOSED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PullRequestStatusPullRequest>))]
public sealed class PullRequestStatusPullRequest : OpenStringEnum<PullRequestStatusPullRequest>
{
    private PullRequestStatusPullRequest(string value) : base(value)
    {
    }

    public static readonly PullRequestStatusPullRequest Open = new("OPEN");

    public static readonly PullRequestStatusPullRequest Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
