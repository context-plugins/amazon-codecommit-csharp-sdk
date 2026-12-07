using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeCommitFileApi>))]
public sealed class XAmzTargetAwsCodeCommitFileApi : OpenStringEnum<XAmzTargetAwsCodeCommitFileApi>
{
    private XAmzTargetAwsCodeCommitFileApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeCommitFileApi CodeCommit20150413DeleteFile = new(
        "CodeCommit_20150413.DeleteFile");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeleteFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413DeleteFile => onCodeCommit20150413DeleteFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeleteFile, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DeleteFile) onCodeCommit20150413DeleteFile();
        else otherwise(Value);
    }
}
