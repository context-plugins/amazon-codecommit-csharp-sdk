using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitBranchApi>))]
public sealed class XAmzTargetAwsCodeCommitBranchApi : OpenStringEnum<XAmzTargetAwsCodeCommitBranchApi>
{
    private XAmzTargetAwsCodeCommitBranchApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitBranchApi CodeCommit20150413CreateBranch = new(
        "CodeCommit_20150413.CreateBranch");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreateBranch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413CreateBranch => onCodeCommit20150413CreateBranch(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreateBranch, Action<string> otherwise)
    {
        if (this == CodeCommit20150413CreateBranch) onCodeCommit20150413CreateBranch();
        else otherwise(Value);
    }
}
