using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCommit>))]
public sealed class XAmzTargetGetCommit : OpenStringEnum<XAmzTargetGetCommit>
{
    private XAmzTargetGetCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCommit CodeCommit20150413GetCommit = new("CodeCommit_20150413.GetCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetCommit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetCommit => onCodeCommit20150413GetCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetCommit, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetCommit) onCodeCommit20150413GetCommit();
        else otherwise(Value);
    }
}
