using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource CodeCommit20150413ListTagsForResource = new(
        "CodeCommit_20150413.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413ListTagsForResource => onCodeCommit20150413ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListTagsForResource, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListTagsForResource) onCodeCommit20150413ListTagsForResource();
        else otherwise(Value);
    }
}
