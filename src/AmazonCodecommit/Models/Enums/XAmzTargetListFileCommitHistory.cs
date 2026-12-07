using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFileCommitHistory>))]
public sealed class XAmzTargetListFileCommitHistory : OpenStringEnum<XAmzTargetListFileCommitHistory>
{
    private XAmzTargetListFileCommitHistory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFileCommitHistory CodeCommit20150413ListFileCommitHistory = new(
        "CodeCommit_20150413.ListFileCommitHistory");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListFileCommitHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413ListFileCommitHistory => onCodeCommit20150413ListFileCommitHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListFileCommitHistory, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListFileCommitHistory) onCodeCommit20150413ListFileCommitHistory();
        else otherwise(Value);
    }
}
