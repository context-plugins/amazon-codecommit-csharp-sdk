using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutFile>))]
public sealed class XAmzTargetPutFile : OpenStringEnum<XAmzTargetPutFile>
{
    private XAmzTargetPutFile(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutFile CodeCommit20150413PutFile = new("CodeCommit_20150413.PutFile");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413PutFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413PutFile => onCodeCommit20150413PutFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413PutFile, Action<string> otherwise)
    {
        if (this == CodeCommit20150413PutFile) onCodeCommit20150413PutFile();
        else otherwise(Value);
    }
}
