using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPostCommentForComparedCommit>))]
public sealed class XAmzTargetPostCommentForComparedCommit : OpenStringEnum<XAmzTargetPostCommentForComparedCommit>
{
    private XAmzTargetPostCommentForComparedCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPostCommentForComparedCommit CodeCommit20150413PostCommentForComparedCommit = new(
        "CodeCommit_20150413.PostCommentForComparedCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PostCommentForComparedCommit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413PostCommentForComparedCommit => onCodeCommit20150413PostCommentForComparedCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PostCommentForComparedCommit, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PostCommentForComparedCommit) onCodeCommit20150413PostCommentForComparedCommit();
        else otherwise(Value);
    }
}
