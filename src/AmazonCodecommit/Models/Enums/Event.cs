using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event All = new("all");

    public static readonly Event UpdateReference = new("updateReference");

    public static readonly Event CreateReference = new("createReference");

    public static readonly Event DeleteReference = new("deleteReference");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onUpdateReference,
        Func<TResult> onCreateReference,
        Func<TResult> onDeleteReference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == UpdateReference => onUpdateReference(),
            _ when this == CreateReference => onCreateReference(),
            _ when this == DeleteReference => onDeleteReference(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onUpdateReference,
        Action onCreateReference,
        Action onDeleteReference,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == UpdateReference) onUpdateReference();
        else if (this == CreateReference) onCreateReference();
        else if (this == DeleteReference) onDeleteReference();
        else otherwise(Value);
    }
}
