using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergeBranchesByFastForward>))]
public sealed class XAmzTargetMergeBranchesByFastForward : OpenStringEnum<XAmzTargetMergeBranchesByFastForward>
{
    private XAmzTargetMergeBranchesByFastForward(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergeBranchesByFastForward CodeCommit20150413MergeBranchesByFastForward = new(
        "CodeCommit_20150413.MergeBranchesByFastForward");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergeBranchesByFastForward,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413MergeBranchesByFastForward => onCodeCommit20150413MergeBranchesByFastForward(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergeBranchesByFastForward, Action<string> otherwise)
    {
        if (this == CodeCommit20150413MergeBranchesByFastForward) onCodeCommit20150413MergeBranchesByFastForward();
        else otherwise(Value);
    }
}
