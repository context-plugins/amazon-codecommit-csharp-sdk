using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The operation (add, modify, or delete) on a file in the source of a merge or pull request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceMergeOperations>))]
public sealed class SourceMergeOperations : OpenStringEnum<SourceMergeOperations>
{
    private SourceMergeOperations(string value) : base(value)
    {
    }

    public static readonly SourceMergeOperations A = new("A");

    public static readonly SourceMergeOperations M = new("M");

    public static readonly SourceMergeOperations D = new("D");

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
