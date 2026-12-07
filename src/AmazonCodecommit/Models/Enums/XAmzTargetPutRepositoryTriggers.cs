using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRepositoryTriggers>))]
public sealed class XAmzTargetPutRepositoryTriggers : OpenStringEnum<XAmzTargetPutRepositoryTriggers>
{
    private XAmzTargetPutRepositoryTriggers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRepositoryTriggers CodeCommit20150413PutRepositoryTriggers = new(
        "CodeCommit_20150413.PutRepositoryTriggers");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PutRepositoryTriggers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413PutRepositoryTriggers => onCodeCommit20150413PutRepositoryTriggers(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PutRepositoryTriggers, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PutRepositoryTriggers) onCodeCommit20150413PutRepositoryTriggers();
        else otherwise(Value);
    }
}
