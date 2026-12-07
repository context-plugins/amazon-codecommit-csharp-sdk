using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCommentsForPullRequest>))]
public sealed class XAmzTargetGetCommentsForPullRequest : OpenStringEnum<XAmzTargetGetCommentsForPullRequest>
{
    private XAmzTargetGetCommentsForPullRequest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCommentsForPullRequest CodeCommit20150413GetCommentsForPullRequest = new(
        "CodeCommit_20150413.GetCommentsForPullRequest");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetCommentsForPullRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413GetCommentsForPullRequest => onCodeCommit20150413GetCommentsForPullRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetCommentsForPullRequest, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetCommentsForPullRequest) onCodeCommit20150413GetCommentsForPullRequest();
        else otherwise(Value);
    }
}
