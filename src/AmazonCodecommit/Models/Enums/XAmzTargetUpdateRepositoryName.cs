using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRepositoryName>))]
public sealed class XAmzTargetUpdateRepositoryName : OpenStringEnum<XAmzTargetUpdateRepositoryName>
{
    private XAmzTargetUpdateRepositoryName(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRepositoryName CodeCommit20150413UpdateRepositoryName = new(
        "CodeCommit_20150413.UpdateRepositoryName");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateRepositoryName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UpdateRepositoryName => onCodeCommit20150413UpdateRepositoryName(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateRepositoryName, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdateRepositoryName) onCodeCommit20150413UpdateRepositoryName();
        else otherwise(Value);
    }
}
