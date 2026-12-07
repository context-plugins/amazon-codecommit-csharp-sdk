using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApprovalRuleTemplate>))]
public sealed class XAmzTargetGetApprovalRuleTemplate : OpenStringEnum<XAmzTargetGetApprovalRuleTemplate>
{
    private XAmzTargetGetApprovalRuleTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApprovalRuleTemplate CodeCommit20150413GetApprovalRuleTemplate = new(
        "CodeCommit_20150413.GetApprovalRuleTemplate");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413GetApprovalRuleTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeCommit20150413GetApprovalRuleTemplate => onCodeCommit20150413GetApprovalRuleTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413GetApprovalRuleTemplate, Action<string> otherwise)
    {
        if (this == CodeCommit20150413GetApprovalRuleTemplate) onCodeCommit20150413GetApprovalRuleTemplate();
        else otherwise(Value);
    }
}
