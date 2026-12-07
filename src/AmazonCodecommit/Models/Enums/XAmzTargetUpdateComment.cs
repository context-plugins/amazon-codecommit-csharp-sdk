using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateComment>))]
public sealed class XAmzTargetUpdateComment : OpenStringEnum<XAmzTargetUpdateComment>
{
    private XAmzTargetUpdateComment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateComment CodeCommit20150413UpdateComment = new(
        "CodeCommit_20150413.UpdateComment");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateComment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UpdateComment => onCodeCommit20150413UpdateComment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateComment, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdateComment) onCodeCommit20150413UpdateComment();
        else otherwise(Value);
    }
}
