using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitMergeConflictApi>))]
public sealed class XAmzTargetAwsCodeCommitMergeConflictApi : OpenStringEnum<XAmzTargetAwsCodeCommitMergeConflictApi>
{
    private XAmzTargetAwsCodeCommitMergeConflictApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitMergeConflictApi CodeCommit20150413BatchDescribeMergeConflicts = new(
        "CodeCommit_20150413.BatchDescribeMergeConflicts");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413BatchDescribeMergeConflicts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413BatchDescribeMergeConflicts => onCodeCommit20150413BatchDescribeMergeConflicts(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413BatchDescribeMergeConflicts, Action<string> otherwise)
    {
        if (this == CodeCommit20150413BatchDescribeMergeConflicts) onCodeCommit20150413BatchDescribeMergeConflicts();
        else otherwise(Value);
    }
}
