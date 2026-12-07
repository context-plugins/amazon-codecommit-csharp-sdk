using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBlob>))]
public sealed class XAmzTargetGetBlob : OpenStringEnum<XAmzTargetGetBlob>
{
    private XAmzTargetGetBlob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBlob CodeCommit20150413GetBlob = new("CodeCommit_20150413.GetBlob");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetBlob, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetBlob => onCodeCommit20150413GetBlob(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetBlob, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetBlob) onCodeCommit20150413GetBlob();
        else otherwise(Value);
    }
}
