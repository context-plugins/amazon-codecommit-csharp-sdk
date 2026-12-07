using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The type of change for this line. Possible values: CONTEXT – Unchanged line included for surrounding context. ADD – Line added in the after blob. DELETE – Line removed from the before blob.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Context = new("CONTEXT");

    public static readonly TypeEnum Add = new("ADD");

    public static readonly TypeEnum Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onContext,
        Func<TResult> onAdd,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Context => onContext(),
            _ when this == Add => onAdd(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onContext, Action onAdd, Action onDelete, Action<string> otherwise)
    {
        if (this == Context) onContext();
        else if (this == Add) onAdd();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
