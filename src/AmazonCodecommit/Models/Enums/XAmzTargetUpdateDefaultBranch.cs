using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDefaultBranch>))]
public sealed class XAmzTargetUpdateDefaultBranch : OpenStringEnum<XAmzTargetUpdateDefaultBranch>
{
    private XAmzTargetUpdateDefaultBranch(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDefaultBranch CodeCommit20150413UpdateDefaultBranch = new(
        "CodeCommit_20150413.UpdateDefaultBranch");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateDefaultBranch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413UpdateDefaultBranch => onCodeCommit20150413UpdateDefaultBranch(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateDefaultBranch, Action<string> otherwise)
    {
        if (this == CodeCommit20150413UpdateDefaultBranch) onCodeCommit20150413UpdateDefaultBranch();
        else otherwise(Value);
    }
}
