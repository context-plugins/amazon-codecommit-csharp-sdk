using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApprovalRuleTemplate>))]
public sealed class XAmzTargetDeleteApprovalRuleTemplate : OpenStringEnum<XAmzTargetDeleteApprovalRuleTemplate>
{
    private XAmzTargetDeleteApprovalRuleTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApprovalRuleTemplate CodeCommit20150413DeleteApprovalRuleTemplate = new(
        "CodeCommit_20150413.DeleteApprovalRuleTemplate");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DeleteApprovalRuleTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413DeleteApprovalRuleTemplate => onCodeCommit20150413DeleteApprovalRuleTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DeleteApprovalRuleTemplate, Action<string> otherwise)
    {
        if (this == CodeCommit20150413DeleteApprovalRuleTemplate) onCodeCommit20150413DeleteApprovalRuleTemplate();
        else otherwise(Value);
    }
}
