using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// Whether you want to set aside approval rule requirements for the pull request (OVERRIDE) or revoke a previous override and apply approval rule requirements (REVOKE). REVOKE status is not stored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverrideStatusOverridePullRequestApprovalRulesInput>))]
public sealed class OverrideStatusOverridePullRequestApprovalRulesInput : OpenStringEnum<OverrideStatusOverridePullRequestApprovalRulesInput>
{
    private OverrideStatusOverridePullRequestApprovalRulesInput(string value) : base(value)
    {
    }

    public static readonly OverrideStatusOverridePullRequestApprovalRulesInput Override = new("OVERRIDE");

    public static readonly OverrideStatusOverridePullRequestApprovalRulesInput Revoke = new("REVOKE");

    public TResult Match<TResult>(Func<TResult> onOverride, Func<TResult> onRevoke, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Override => onOverride(),
            _ when this == Revoke => onRevoke(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverride, Action onRevoke, Action<string> otherwise)
    {
        if (this == Override) onOverride();
        else if (this == Revoke) onRevoke();
        else otherwise(Value);
    }
}
