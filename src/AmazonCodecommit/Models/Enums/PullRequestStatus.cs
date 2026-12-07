using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The changed status of the pull request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PullRequestStatus>))]
public sealed class PullRequestStatus : OpenStringEnum<PullRequestStatus>
{
    private PullRequestStatus(string value) : base(value)
    {
    }

    public static readonly PullRequestStatus Open = new("OPEN");

    public static readonly PullRequestStatus Closed = new("CLOSED");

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
