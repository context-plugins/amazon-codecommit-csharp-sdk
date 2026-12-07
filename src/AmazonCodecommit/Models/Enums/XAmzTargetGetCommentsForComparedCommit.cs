using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCommentsForComparedCommit>))]
public sealed class XAmzTargetGetCommentsForComparedCommit : OpenStringEnum<XAmzTargetGetCommentsForComparedCommit>
{
    private XAmzTargetGetCommentsForComparedCommit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCommentsForComparedCommit CodeCommit20150413GetCommentsForComparedCommit = new(
        "CodeCommit_20150413.GetCommentsForComparedCommit");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetCommentsForComparedCommit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413GetCommentsForComparedCommit => onCodeCommit20150413GetCommentsForComparedCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetCommentsForComparedCommit, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetCommentsForComparedCommit) onCodeCommit20150413GetCommentsForComparedCommit();
        else otherwise(Value);
    }
}
