using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateRepository>))]
public sealed class XAmzTargetCreateRepository : OpenStringEnum<XAmzTargetCreateRepository>
{
    private XAmzTargetCreateRepository(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateRepository CodeCommit20150413CreateRepository = new(
        "CodeCommit_20150413.CreateRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreateRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413CreateRepository => onCodeCommit20150413CreateRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreateRepository, Action<string> otherwise)
    {
        if (this == CodeCommit20150413CreateRepository) onCodeCommit20150413CreateRepository();
        else otherwise(Value);
    }
}
