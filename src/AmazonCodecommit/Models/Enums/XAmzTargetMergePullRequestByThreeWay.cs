using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergePullRequestByThreeWay>))]
public sealed class XAmzTargetMergePullRequestByThreeWay : OpenStringEnum<XAmzTargetMergePullRequestByThreeWay>
{
    private XAmzTargetMergePullRequestByThreeWay(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergePullRequestByThreeWay CodeCommit20150413MergePullRequestByThreeWay = new(
        "CodeCommit_20150413.MergePullRequestByThreeWay");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergePullRequestByThreeWay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413MergePullRequestByThreeWay => onCodeCommit20150413MergePullRequestByThreeWay(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergePullRequestByThreeWay, Action<string> otherwise)
    {
        if (this == CodeCommit20150413MergePullRequestByThreeWay) onCodeCommit20150413MergePullRequestByThreeWay();
        else otherwise(Value);
    }
}
