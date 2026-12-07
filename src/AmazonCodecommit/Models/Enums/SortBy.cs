using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The criteria used to sort the results of a list repositories operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy RepositoryName = new("repositoryName");

    public static readonly SortBy LastModifiedDate = new("lastModifiedDate");

    public TResult Match<TResult>(Func<TResult> onRepositoryName,
        Func<TResult> onLastModifiedDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RepositoryName => onRepositoryName(),
            _ when this == LastModifiedDate => onLastModifiedDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onRepositoryName, Action onLastModifiedDate, Action<string> otherwise)
    {
        if (this == RepositoryName) onRepositoryName();
        else if (this == LastModifiedDate) onLastModifiedDate();
        else otherwise(Value);
    }
}
