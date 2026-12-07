using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRepository>))]
public sealed class XAmzTargetDeleteRepository : OpenStringEnum<XAmzTargetDeleteRepository>
{
    private XAmzTargetDeleteRepository(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRepository CodeCommit20150413DeleteRepository = new(
        "CodeCommit_20150413.DeleteRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeleteRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413DeleteRepository => onCodeCommit20150413DeleteRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeleteRepository, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DeleteRepository) onCodeCommit20150413DeleteRepository();
        else otherwise(Value);
    }
}
