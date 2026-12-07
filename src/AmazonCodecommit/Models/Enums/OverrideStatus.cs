using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The status of the override event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverrideStatus>))]
public sealed class OverrideStatus : OpenStringEnum<OverrideStatus>
{
    private OverrideStatus(string value) : base(value)
    {
    }

    public static readonly OverrideStatus Override = new("OVERRIDE");

    public static readonly OverrideStatus Revoke = new("REVOKE");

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
