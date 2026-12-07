using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPullRequest>))]
public sealed class XAmzTargetGetPullRequest : OpenStringEnum<XAmzTargetGetPullRequest>
{
    private XAmzTargetGetPullRequest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPullRequest CodeCommit20150413GetPullRequest = new(
        "CodeCommit_20150413.GetPullRequest");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetPullRequest, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetPullRequest => onCodeCommit20150413GetPullRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetPullRequest, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetPullRequest) onCodeCommit20150413GetPullRequest();
        else otherwise(Value);
    }
}
