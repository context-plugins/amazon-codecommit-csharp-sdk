using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// Optional. The status of the pull request. If used, this refines the results to the pull requests that match the specified status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PullRequestStatusListPullRequestsInput>))]
public sealed class PullRequestStatusListPullRequestsInput : OpenStringEnum<PullRequestStatusListPullRequestsInput>
{
    private PullRequestStatusListPullRequestsInput(string value) : base(value)
    {
    }

    public static readonly PullRequestStatusListPullRequestsInput Open = new("OPEN");

    public static readonly PullRequestStatusListPullRequestsInput Closed = new("CLOSED");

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
