using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The status of the pull request. The only valid operations are to update the status from OPEN to OPEN, OPEN to CLOSED or from CLOSED to CLOSED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PullRequestStatusUpdatePullRequestStatusInput>))]
public sealed class PullRequestStatusUpdatePullRequestStatusInput : OpenStringEnum<PullRequestStatusUpdatePullRequestStatusInput>
{
    private PullRequestStatusUpdatePullRequestStatusInput(string value) : base(value)
    {
    }

    public static readonly PullRequestStatusUpdatePullRequestStatusInput Open = new("OPEN");

    public static readonly PullRequestStatusUpdatePullRequestStatusInput Closed = new("CLOSED");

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
