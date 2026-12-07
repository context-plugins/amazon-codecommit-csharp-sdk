using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// Whether the change type of the difference is an addition (A), deletion (D), or modification (M).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeType>))]
public sealed class ChangeType : OpenStringEnum<ChangeType>
{
    private ChangeType(string value) : base(value)
    {
    }

    public static readonly ChangeType A = new("A");

    public static readonly ChangeType M = new("M");

    public static readonly ChangeType D = new("D");

    public TResult Match<TResult>(Func<TResult> onA,
        Func<TResult> onM,
        Func<TResult> onD,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A => onA(),
            _ when this == M => onM(),
            _ when this == D => onD(),
            _ => otherwise(Value)
        };

    public void Match(Action onA, Action onM, Action onD, Action<string> otherwise)
    {
        if (this == A) onA();
        else if (this == M) onM();
        else if (this == D) onD();
        else otherwise(Value);
    }
}
