using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetFile>))]
public sealed class XAmzTargetGetFile : OpenStringEnum<XAmzTargetGetFile>
{
    private XAmzTargetGetFile(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetFile CodeCommit20150413GetFile = new("CodeCommit_20150413.GetFile");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetFile => onCodeCommit20150413GetFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetFile, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetFile) onCodeCommit20150413GetFile();
        else otherwise(Value);
    }
}
