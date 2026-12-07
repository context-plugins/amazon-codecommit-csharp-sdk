using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBranch>))]
public sealed class XAmzTargetDeleteBranch : OpenStringEnum<XAmzTargetDeleteBranch>
{
    private XAmzTargetDeleteBranch(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBranch CodeCommit20150413DeleteBranch = new(
        "CodeCommit_20150413.DeleteBranch");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeleteBranch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413DeleteBranch => onCodeCommit20150413DeleteBranch(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeleteBranch, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DeleteBranch) onCodeCommit20150413DeleteBranch();
        else otherwise(Value);
    }
}
