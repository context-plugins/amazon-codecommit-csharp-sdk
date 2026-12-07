using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCommentReactions>))]
public sealed class XAmzTargetGetCommentReactions : OpenStringEnum<XAmzTargetGetCommentReactions>
{
    private XAmzTargetGetCommentReactions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCommentReactions CodeCommit20150413GetCommentReactions = new(
        "CodeCommit_20150413.GetCommentReactions");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetCommentReactions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetCommentReactions => onCodeCommit20150413GetCommentReactions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetCommentReactions, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetCommentReactions) onCodeCommit20150413GetCommentReactions();
        else otherwise(Value);
    }
}
