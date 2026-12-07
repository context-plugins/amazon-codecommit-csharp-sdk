using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApprovalRuleTemplates>))]
public sealed class XAmzTargetListApprovalRuleTemplates : OpenStringEnum<XAmzTargetListApprovalRuleTemplates>
{
    private XAmzTargetListApprovalRuleTemplates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApprovalRuleTemplates CodeCommit20150413ListApprovalRuleTemplates = new(
        "CodeCommit_20150413.ListApprovalRuleTemplates");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListApprovalRuleTemplates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413ListApprovalRuleTemplates => onCodeCommit20150413ListApprovalRuleTemplates(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListApprovalRuleTemplates, Action<string> otherwise)
    {
        if (this == CodeCommit20150413ListApprovalRuleTemplates) onCodeCommit20150413ListApprovalRuleTemplates();
        else otherwise(Value);
    }
}
