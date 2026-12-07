using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergeBranchesByThreeWay>))]
public sealed class XAmzTargetMergeBranchesByThreeWay : OpenStringEnum<XAmzTargetMergeBranchesByThreeWay>
{
    private XAmzTargetMergeBranchesByThreeWay(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergeBranchesByThreeWay CodeCommit20150413MergeBranchesByThreeWay = new(
        "CodeCommit_20150413.MergeBranchesByThreeWay");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergeBranchesByThreeWay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413MergeBranchesByThreeWay => onCodeCommit20150413MergeBranchesByThreeWay(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergeBranchesByThreeWay, Action<string> otherwise)
    {
        if (this == CodeCommit20150413MergeBranchesByThreeWay) onCodeCommit20150413MergeBranchesByThreeWay();
        else otherwise(Value);
    }
}
