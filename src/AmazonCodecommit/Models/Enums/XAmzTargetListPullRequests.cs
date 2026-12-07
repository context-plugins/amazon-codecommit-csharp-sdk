using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPullRequests>))]
public sealed class XAmzTargetListPullRequests : OpenStringEnum<XAmzTargetListPullRequests>
{
    private XAmzTargetListPullRequests(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPullRequests CodeCommit20150413ListPullRequests = new(
        "CodeCommit_20150413.ListPullRequests");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListPullRequests,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413ListPullRequests => onCodeCommit20150413ListPullRequests(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListPullRequests, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListPullRequests) onCodeCommit20150413ListPullRequests();
        else otherwise(Value);
    }
}
