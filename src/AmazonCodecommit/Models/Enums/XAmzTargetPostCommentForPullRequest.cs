using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPostCommentForPullRequest>))]
public sealed class XAmzTargetPostCommentForPullRequest : OpenStringEnum<XAmzTargetPostCommentForPullRequest>
{
    private XAmzTargetPostCommentForPullRequest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPostCommentForPullRequest CodeCommit20150413PostCommentForPullRequest = new(
        "CodeCommit_20150413.PostCommentForPullRequest");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PostCommentForPullRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413PostCommentForPullRequest => onCodeCommit20150413PostCommentForPullRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PostCommentForPullRequest, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PostCommentForPullRequest) onCodeCommit20150413PostCommentForPullRequest();
        else otherwise(Value);
    }
}
