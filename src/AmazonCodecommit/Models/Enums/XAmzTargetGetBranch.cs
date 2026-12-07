using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBranch>))]
public sealed class XAmzTargetGetBranch : OpenStringEnum<XAmzTargetGetBranch>
{
    private XAmzTargetGetBranch(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBranch CodeCommit20150413GetBranch = new("CodeCommit_20150413.GetBranch");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetBranch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetBranch => onCodeCommit20150413GetBranch(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetBranch, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetBranch) onCodeCommit20150413GetBranch();
        else otherwise(Value);
    }
}
