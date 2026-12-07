using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutCommentReaction>))]
public sealed class XAmzTargetPutCommentReaction : OpenStringEnum<XAmzTargetPutCommentReaction>
{
    private XAmzTargetPutCommentReaction(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutCommentReaction CodeCommit20150413PutCommentReaction = new(
        "CodeCommit_20150413.PutCommentReaction");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PutCommentReaction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413PutCommentReaction => onCodeCommit20150413PutCommentReaction(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PutCommentReaction, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PutCommentReaction) onCodeCommit20150413PutCommentReaction();
        else otherwise(Value);
    }
}
