using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMergeConflicts>))]
public sealed class XAmzTargetGetMergeConflicts : OpenStringEnum<XAmzTargetGetMergeConflicts>
{
    private XAmzTargetGetMergeConflicts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMergeConflicts CodeCommit20150413GetMergeConflicts = new(
        "CodeCommit_20150413.GetMergeConflicts");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetMergeConflicts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetMergeConflicts => onCodeCommit20150413GetMergeConflicts(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetMergeConflicts, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetMergeConflicts) onCodeCommit20150413GetMergeConflicts();
        else otherwise(Value);
    }
}
