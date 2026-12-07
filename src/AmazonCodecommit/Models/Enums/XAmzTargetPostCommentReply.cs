using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPostCommentReply>))]
public sealed class XAmzTargetPostCommentReply : OpenStringEnum<XAmzTargetPostCommentReply>
{
    private XAmzTargetPostCommentReply(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPostCommentReply CodeCommit20150413PostCommentReply = new(
        "CodeCommit_20150413.PostCommentReply");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PostCommentReply,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413PostCommentReply => onCodeCommit20150413PostCommentReply(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PostCommentReply, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PostCommentReply) onCodeCommit20150413PostCommentReply();
        else otherwise(Value);
    }
}
