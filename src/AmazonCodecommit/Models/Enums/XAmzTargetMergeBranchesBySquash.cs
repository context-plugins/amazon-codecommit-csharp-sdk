using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergeBranchesBySquash>))]
public sealed class XAmzTargetMergeBranchesBySquash : OpenStringEnum<XAmzTargetMergeBranchesBySquash>
{
    private XAmzTargetMergeBranchesBySquash(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergeBranchesBySquash CodeCommit20150413MergeBranchesBySquash = new(
        "CodeCommit_20150413.MergeBranchesBySquash");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413MergeBranchesBySquash,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413MergeBranchesBySquash => onCodeCommit20150413MergeBranchesBySquash(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413MergeBranchesBySquash, Action<string> otherwise)
    {
        if (this == CodeCommit20150413MergeBranchesBySquash) onCodeCommit20150413MergeBranchesBySquash();
        else otherwise(Value);
    }
}
