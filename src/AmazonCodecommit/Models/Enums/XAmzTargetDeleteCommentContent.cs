using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCommentContent>))]
public sealed class XAmzTargetDeleteCommentContent : OpenStringEnum<XAmzTargetDeleteCommentContent>
{
    private XAmzTargetDeleteCommentContent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCommentContent CodeCommit20150413DeleteCommentContent = new(
        "CodeCommit_20150413.DeleteCommentContent");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeleteCommentContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413DeleteCommentContent => onCodeCommit20150413DeleteCommentContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeleteCommentContent, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DeleteCommentContent) onCodeCommit20150413DeleteCommentContent();
        else otherwise(Value);
    }
}
