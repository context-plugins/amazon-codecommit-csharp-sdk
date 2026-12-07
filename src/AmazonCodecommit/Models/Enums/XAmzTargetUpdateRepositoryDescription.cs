using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRepositoryDescription>))]
public sealed class XAmzTargetUpdateRepositoryDescription : OpenStringEnum<XAmzTargetUpdateRepositoryDescription>
{
    private XAmzTargetUpdateRepositoryDescription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRepositoryDescription CodeCommit20150413UpdateRepositoryDescription = new(
        "CodeCommit_20150413.UpdateRepositoryDescription");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateRepositoryDescription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdateRepositoryDescription => onCodeCommit20150413UpdateRepositoryDescription(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateRepositoryDescription, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdateRepositoryDescription) onCodeCommit20150413UpdateRepositoryDescription();
        else otherwise(Value);
    }
}
