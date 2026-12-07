using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitCommentApi>))]
public sealed class XAmzTargetAwsCodeCommitCommentApi : OpenStringEnum<XAmzTargetAwsCodeCommitCommentApi>
{
    private XAmzTargetAwsCodeCommitCommentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitCommentApi CodeCommit20150413GetComment = new(
        "CodeCommit_20150413.GetComment");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetComment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetComment => onCodeCommit20150413GetComment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetComment, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetComment) onCodeCommit20150413GetComment();
        else otherwise(Value);
    }
}
