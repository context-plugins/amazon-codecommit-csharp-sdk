using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateApprovalRuleTemplate>))]
public sealed class XAmzTargetCreateApprovalRuleTemplate : OpenStringEnum<XAmzTargetCreateApprovalRuleTemplate>
{
    private XAmzTargetCreateApprovalRuleTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateApprovalRuleTemplate CodeCommit20150413CreateApprovalRuleTemplate = new(
        "CodeCommit_20150413.CreateApprovalRuleTemplate");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413CreateApprovalRuleTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413CreateApprovalRuleTemplate => onCodeCommit20150413CreateApprovalRuleTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413CreateApprovalRuleTemplate, Action<string> otherwise)
    {
        if (this == CodeCommit20150413CreateApprovalRuleTemplate) onCodeCommit20150413CreateApprovalRuleTemplate();
        else otherwise(Value);
    }
}
