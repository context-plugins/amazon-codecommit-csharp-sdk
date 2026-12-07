using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApprovalRuleTemplateDescription>))]
public sealed class XAmzTargetUpdateApprovalRuleTemplateDescription : OpenStringEnum<XAmzTargetUpdateApprovalRuleTemplateDescription>
{
    private XAmzTargetUpdateApprovalRuleTemplateDescription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApprovalRuleTemplateDescription CodeCommit20150413UpdateApprovalRuleTemplateDescription = new(
        "CodeCommit_20150413.UpdateApprovalRuleTemplateDescription");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateApprovalRuleTemplateDescription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdateApprovalRuleTemplateDescription => onCodeCommit20150413UpdateApprovalRuleTemplateDescription(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateApprovalRuleTemplateDescription, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdateApprovalRuleTemplateDescription) onCodeCommit20150413UpdateApprovalRuleTemplateDescription();
        else otherwise(Value);
    }
}
