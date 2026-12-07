using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// Specifies which branch to use when resolving conflicts, or whether to attempt automatically merging two versions of a file. The default is NONE, which requires any conflicts to be resolved manually before the merge operation is successful.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConflictResolutionStrategy>))]
public sealed class ConflictResolutionStrategy : OpenStringEnum<ConflictResolutionStrategy>
{
    private ConflictResolutionStrategy(string value) : base(value)
    {
    }

    public static readonly ConflictResolutionStrategy None = new("NONE");

    public static readonly ConflictResolutionStrategy AcceptSource = new("ACCEPT_SOURCE");

    public static readonly ConflictResolutionStrategy AcceptDestination = new("ACCEPT_DESTINATION");

    public static readonly ConflictResolutionStrategy Automerge = new("AUTOMERGE");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAcceptSource,
        Func<TResult> onAcceptDestination,
        Func<TResult> onAutomerge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == AcceptSource => onAcceptSource(),
            _ when this == AcceptDestination => onAcceptDestination(),
            _ when this == Automerge => onAutomerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onAcceptSource,
        Action onAcceptDestination,
        Action onAutomerge,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == AcceptSource) onAcceptSource();
        else if (this == AcceptDestination) onAcceptDestination();
        else if (this == Automerge) onAutomerge();
        else otherwise(Value);
    }
}
