using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetFolder>))]
public sealed class XAmzTargetGetFolder : OpenStringEnum<XAmzTargetGetFolder>
{
    private XAmzTargetGetFolder(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetFolder CodeCommit20150413GetFolder = new("CodeCommit_20150413.GetFolder");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetFolder, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetFolder => onCodeCommit20150413GetFolder(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetFolder, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetFolder) onCodeCommit20150413GetFolder();
        else otherwise(Value);
    }
}
