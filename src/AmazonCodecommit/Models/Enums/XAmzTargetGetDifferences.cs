using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDifferences>))]
public sealed class XAmzTargetGetDifferences : OpenStringEnum<XAmzTargetGetDifferences>
{
    private XAmzTargetGetDifferences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDifferences CodeCommit20150413GetDifferences = new(
        "CodeCommit_20150413.GetDifferences");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetDifferences, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetDifferences => onCodeCommit20150413GetDifferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetDifferences, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetDifferences) onCodeCommit20150413GetDifferences();
        else otherwise(Value);
    }
}
