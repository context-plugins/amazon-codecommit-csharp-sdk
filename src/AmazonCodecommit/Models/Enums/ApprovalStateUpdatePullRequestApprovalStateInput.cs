using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The approval state to associate with the user on the pull request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalStateUpdatePullRequestApprovalStateInput>))]
public sealed class ApprovalStateUpdatePullRequestApprovalStateInput : OpenStringEnum<ApprovalStateUpdatePullRequestApprovalStateInput>
{
    private ApprovalStateUpdatePullRequestApprovalStateInput(string value) : base(value)
    {
    }

    public static readonly ApprovalStateUpdatePullRequestApprovalStateInput Approve = new("APPROVE");

    public static readonly ApprovalStateUpdatePullRequestApprovalStateInput Revoke = new("REVOKE");

    public TResult Match<TResult>(Func<TResult> onApprove, Func<TResult> onRevoke, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approve => onApprove(),
            _ when this == Revoke => onRevoke(),
            _ => otherwise(Value)
        };

    public void Match(Action onApprove, Action onRevoke, Action<string> otherwise)
    {
        if (this == Approve) onApprove();
        else if (this == Revoke) onRevoke();
        else otherwise(Value);
    }
}
