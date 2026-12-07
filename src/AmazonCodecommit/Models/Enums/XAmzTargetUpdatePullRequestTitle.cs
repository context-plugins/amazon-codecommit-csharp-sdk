using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePullRequestTitle>))]
public sealed class XAmzTargetUpdatePullRequestTitle : OpenStringEnum<XAmzTargetUpdatePullRequestTitle>
{
    private XAmzTargetUpdatePullRequestTitle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePullRequestTitle CodeCommit20150413UpdatePullRequestTitle = new(
        "CodeCommit_20150413.UpdatePullRequestTitle");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdatePullRequestTitle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UpdatePullRequestTitle => onCodeCommit20150413UpdatePullRequestTitle(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdatePullRequestTitle, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdatePullRequestTitle) onCodeCommit20150413UpdatePullRequestTitle();
        else otherwise(Value);
    }
}
