using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRepositoryEncryptionKey>))]
public sealed class XAmzTargetUpdateRepositoryEncryptionKey : OpenStringEnum<XAmzTargetUpdateRepositoryEncryptionKey>
{
    private XAmzTargetUpdateRepositoryEncryptionKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRepositoryEncryptionKey CodeCommit20150413UpdateRepositoryEncryptionKey = new(
        "CodeCommit_20150413.UpdateRepositoryEncryptionKey");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateRepositoryEncryptionKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdateRepositoryEncryptionKey => onCodeCommit20150413UpdateRepositoryEncryptionKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateRepositoryEncryptionKey, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdateRepositoryEncryptionKey) onCodeCommit20150413UpdateRepositoryEncryptionKey();
        else otherwise(Value);
    }
}
