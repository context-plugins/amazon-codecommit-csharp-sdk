using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource CodeCommit20150413TagResource = new("CodeCommit_20150413.TagResource");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413TagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413TagResource => onCodeCommit20150413TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413TagResource, Action<string> otherwise)
    {
        if (this == CodeCommit20150413TagResource) onCodeCommit20150413TagResource();
        else otherwise(Value);
    }
}
