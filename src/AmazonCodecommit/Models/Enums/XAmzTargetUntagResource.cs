using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource CodeCommit20150413UntagResource = new(
        "CodeCommit_20150413.UntagResource");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UntagResource => onCodeCommit20150413UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UntagResource, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UntagResource) onCodeCommit20150413UntagResource();
        else otherwise(Value);
    }
}
