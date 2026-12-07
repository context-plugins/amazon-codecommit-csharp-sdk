using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBlobDifferences>))]
public sealed class XAmzTargetGetBlobDifferences : OpenStringEnum<XAmzTargetGetBlobDifferences>
{
    private XAmzTargetGetBlobDifferences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBlobDifferences CodeCommit20150413GetBlobDifferences = new(
        "CodeCommit_20150413.GetBlobDifferences");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetBlobDifferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetBlobDifferences => onCodeCommit20150413GetBlobDifferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetBlobDifferences, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetBlobDifferences) onCodeCommit20150413GetBlobDifferences();
        else otherwise(Value);
    }
}
