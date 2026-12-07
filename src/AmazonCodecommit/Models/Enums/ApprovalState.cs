using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The state of the approval, APPROVE or REVOKE. REVOKE states are not stored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalState>))]
public sealed class ApprovalState : OpenStringEnum<ApprovalState>
{
    private ApprovalState(string value) : base(value)
    {
    }

    public static readonly ApprovalState Approve = new("APPROVE");

    public static readonly ApprovalState Revoke = new("REVOKE");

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
