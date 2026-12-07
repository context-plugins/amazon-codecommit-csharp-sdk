using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPullRequestOverrideState>))]
public sealed class XAmzTargetGetPullRequestOverrideState : OpenStringEnum<XAmzTargetGetPullRequestOverrideState>
{
    private XAmzTargetGetPullRequestOverrideState(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPullRequestOverrideState CodeCommit20150413GetPullRequestOverrideState = new(
        "CodeCommit_20150413.GetPullRequestOverrideState");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetPullRequestOverrideState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413GetPullRequestOverrideState => onCodeCommit20150413GetPullRequestOverrideState(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetPullRequestOverrideState, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetPullRequestOverrideState) onCodeCommit20150413GetPullRequestOverrideState();
        else otherwise(Value);
    }
}
