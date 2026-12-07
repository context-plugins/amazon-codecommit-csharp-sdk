using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRepository>))]
public sealed class XAmzTargetGetRepository : OpenStringEnum<XAmzTargetGetRepository>
{
    private XAmzTargetGetRepository(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRepository CodeCommit20150413GetRepository = new(
        "CodeCommit_20150413.GetRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetRepository, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetRepository => onCodeCommit20150413GetRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetRepository, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetRepository) onCodeCommit20150413GetRepository();
        else otherwise(Value);
    }
}
