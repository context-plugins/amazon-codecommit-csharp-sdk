using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListBranches>))]
public sealed class XAmzTargetListBranches : OpenStringEnum<XAmzTargetListBranches>
{
    private XAmzTargetListBranches(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListBranches CodeCommit20150413ListBranches = new(
        "CodeCommit_20150413.ListBranches");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListBranches, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413ListBranches => onCodeCommit20150413ListBranches(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListBranches, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListBranches) onCodeCommit20150413ListBranches();
        else otherwise(Value);
    }
}
