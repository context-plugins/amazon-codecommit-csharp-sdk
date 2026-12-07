using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMergeConflicts>))]
public sealed class XAmzTargetDescribeMergeConflicts : OpenStringEnum<XAmzTargetDescribeMergeConflicts>
{
    private XAmzTargetDescribeMergeConflicts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMergeConflicts CodeCommit20150413DescribeMergeConflicts = new(
        "CodeCommit_20150413.DescribeMergeConflicts");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DescribeMergeConflicts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413DescribeMergeConflicts => onCodeCommit20150413DescribeMergeConflicts(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DescribeMergeConflicts, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DescribeMergeConflicts) onCodeCommit20150413DescribeMergeConflicts();
        else otherwise(Value);
    }
}
