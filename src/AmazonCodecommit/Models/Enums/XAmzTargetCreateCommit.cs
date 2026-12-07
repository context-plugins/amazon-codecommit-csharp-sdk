using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCommit>))]
public sealed class XAmzTargetCreateCommit : OpenStringEnum<XAmzTargetCreateCommit>
{
    private XAmzTargetCreateCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCommit CodeCommit20150413CreateCommit = new(
        "CodeCommit_20150413.CreateCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreateCommit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413CreateCommit => onCodeCommit20150413CreateCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreateCommit, Action<string> otherwise)
    {
        if (this == CodeCommit20150413CreateCommit) onCodeCommit20150413CreateCommit();
        else otherwise(Value);
    }
}
