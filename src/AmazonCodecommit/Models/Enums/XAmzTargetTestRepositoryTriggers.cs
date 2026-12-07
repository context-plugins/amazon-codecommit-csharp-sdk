using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTestRepositoryTriggers>))]
public sealed class XAmzTargetTestRepositoryTriggers : OpenStringEnum<XAmzTargetTestRepositoryTriggers>
{
    private XAmzTargetTestRepositoryTriggers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTestRepositoryTriggers CodeCommit20150413TestRepositoryTriggers = new(
        "CodeCommit_20150413.TestRepositoryTriggers");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413TestRepositoryTriggers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413TestRepositoryTriggers => onCodeCommit20150413TestRepositoryTriggers(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413TestRepositoryTriggers, Action<string> otherwise)
    {
        if (this == CodeCommit20150413TestRepositoryTriggers) onCodeCommit20150413TestRepositoryTriggers();
        else otherwise(Value);
    }
}
