using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePullRequestEvents>))]
public sealed class XAmzTargetDescribePullRequestEvents : OpenStringEnum<XAmzTargetDescribePullRequestEvents>
{
    private XAmzTargetDescribePullRequestEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePullRequestEvents CodeCommit20150413DescribePullRequestEvents = new(
        "CodeCommit_20150413.DescribePullRequestEvents");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DescribePullRequestEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413DescribePullRequestEvents => onCodeCommit20150413DescribePullRequestEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DescribePullRequestEvents, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DescribePullRequestEvents) onCodeCommit20150413DescribePullRequestEvents();
        else otherwise(Value);
    }
}
