using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRepositories>))]
public sealed class XAmzTargetListRepositories : OpenStringEnum<XAmzTargetListRepositories>
{
    private XAmzTargetListRepositories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRepositories CodeCommit20150413ListRepositories = new(
        "CodeCommit_20150413.ListRepositories");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListRepositories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413ListRepositories => onCodeCommit20150413ListRepositories(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListRepositories, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListRepositories) onCodeCommit20150413ListRepositories();
        else otherwise(Value);
    }
}
