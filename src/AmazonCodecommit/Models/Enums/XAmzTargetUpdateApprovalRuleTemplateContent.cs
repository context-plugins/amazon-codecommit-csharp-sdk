using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApprovalRuleTemplateContent>))]
public sealed class XAmzTargetUpdateApprovalRuleTemplateContent : OpenStringEnum<XAmzTargetUpdateApprovalRuleTemplateContent>
{
    private XAmzTargetUpdateApprovalRuleTemplateContent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApprovalRuleTemplateContent CodeCommit20150413UpdateApprovalRuleTemplateContent = new(
        "CodeCommit_20150413.UpdateApprovalRuleTemplateContent");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateApprovalRuleTemplateContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdateApprovalRuleTemplateContent => onCodeCommit20150413UpdateApprovalRuleTemplateContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateApprovalRuleTemplateContent, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdateApprovalRuleTemplateContent) onCodeCommit20150413UpdateApprovalRuleTemplateContent();
        else otherwise(Value);
    }
}
