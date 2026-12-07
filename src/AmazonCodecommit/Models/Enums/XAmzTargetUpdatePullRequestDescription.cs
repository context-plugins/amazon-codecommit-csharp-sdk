using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePullRequestDescription>))]
public sealed class XAmzTargetUpdatePullRequestDescription : OpenStringEnum<XAmzTargetUpdatePullRequestDescription>
{
    private XAmzTargetUpdatePullRequestDescription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePullRequestDescription CodeCommit20150413UpdatePullRequestDescription = new(
        "CodeCommit_20150413.UpdatePullRequestDescription");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdatePullRequestDescription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdatePullRequestDescription => onCodeCommit20150413UpdatePullRequestDescription(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdatePullRequestDescription, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdatePullRequestDescription) onCodeCommit20150413UpdatePullRequestDescription();
        else otherwise(Value);
    }
}
